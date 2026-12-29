using UnityEngine;
using System.IO;
using System.Runtime.InteropServices;
using System.IO.Compression;//

namespace DoodleStudioWorld
{

internal static class CompressionTools
{
	// bytes -> gzipped bytes
	internal static byte[] Compress(byte[] bSource) {
		if (bSource == null)
			return null;

		if (bSource.Length == 0)
			return new byte[0];

		using (var ms = new MemoryStream()) {
			using (var gzip = new GZipStream(ms, CompressionMode.Compress, true)) {
				gzip.Write(bSource, 0, bSource.Length);
				gzip.Close();
			}
			return ms.ToArray();
		}
	}
    
    internal static byte[] CompressFolder(string folderPath) {
        if (!Directory.Exists(folderPath))
            throw new System.ArgumentException("Folder does not exist");

        using (var ms = new MemoryStream()) {
            using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, true)) {
                CompressFolderRecursive(folderPath, archive, "");
            }
            return ms.ToArray();
        }
    }

    private static void CompressFolderRecursive(string folderPath, ZipArchive archive, string parentPath) {
        foreach (var file in Directory.GetFiles(folderPath)) {
            var entryName = Path.Combine(parentPath, Path.GetFileName(file));
            var entry = archive.CreateEntry(entryName, System.IO.Compression.CompressionLevel.Optimal);
            using (var entryStream = entry.Open()) {
                var fileBytes = File.ReadAllBytes(file);
                entryStream.Write(fileBytes, 0, fileBytes.Length);
            }
        }

        foreach (var subfolder in Directory.GetDirectories(folderPath)) {
            var entryName = Path.Combine(parentPath, Path.GetFileName(subfolder) + "/");
            var entry = archive.CreateEntry(entryName);
            CompressFolderRecursive(subfolder, archive, entryName);
        }
    }

    private static System.Text.Encoding GetFileEncoding(string filePath) {
        using (var streamReader = new StreamReader(filePath, System.Text.Encoding.UTF8, true)) {
            streamReader.Peek();
            return streamReader.CurrentEncoding;
        }
    }


	// gzipped bytes -> bytes
	const int BUF_SIZE = 4096 * 2;
	static byte[] buffer = new byte[BUF_SIZE];
    internal static byte[] Decompress(byte[] bSource) {
		using (var instream = new MemoryStream(bSource)) {
			using (var gzip = new GZipStream(instream, CompressionMode.Decompress)) {
				using (var outstream = new MemoryStream()) {
					while (true) {
						int delta = gzip.Read(buffer, 0, buffer.Length);

						if (delta > 0)
							outstream.Write(buffer, 0, delta);

						if (delta < BUF_SIZE)
							break;
					}
					return outstream.ToArray();
				}
			}
		}
    }

    internal static void DecompressZip(byte[] bSource, string folderPath) {
		using (var instream = new MemoryStream(bSource)) {
			using (var archive = new ZipArchive(instream, ZipArchiveMode.Read)) {

                FileIO.EnsureDirectory(folderPath);

                foreach (var entry in archive.Entries)
                {
                    string filePath = Path.Combine(folderPath, entry.FullName);
                    FileIO.EnsureDirectory(Path.GetDirectoryName(filePath));

                    if (entry.Length == 0) continue;

                    using (var entryStream = entry.Open())
                    {
                        using (var fileStream = File.OpenWrite(filePath))
                        {
                            entryStream.CopyTo(fileStream);
                        }
                    }
                }
			}
		}
    }

	internal static void ByteArrayToColor32Array(byte[] bytes, ref Color32[] colors)
	{
		System.Array.Resize(ref colors, bytes.Length / 4);
		var j = 0;
		for (int i = 0; i < bytes.Length; i += 4) {
			colors[j++] = new Color32(bytes[i], bytes[i + 1], bytes[i + 2], bytes[i + 3]);
		}
	}

	internal static byte[] Color32ArrayToByteArray(Color32[] colors)
	{
		if (colors == null || colors.Length == 0)
			return null;

		int length = Marshal.SizeOf(typeof(Color32)) * colors.Length;
		var bytes = new byte[length];
		var handle = default(GCHandle);
		try {
			handle = GCHandle.Alloc(colors, GCHandleType.Pinned);
			Marshal.Copy(handle.AddrOfPinnedObject(), bytes, 0, length);
		} finally {
			if (handle != default(GCHandle))
			handle.Free();
		}

		return bytes;
	}
}

}