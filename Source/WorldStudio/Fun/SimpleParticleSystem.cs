using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public class SimpleParticleSystem
{
    public System.Action<Particle> OnParticleSpawned;

    public int poolSize = 100;
    public int initialSpawningCount = 20;
    public float spawnRadius = 5.0f;
    public float spawnRadiusDiff = 0.1f;
    public float lifeDuration = 5.0f;
    public float growDuration = 1.0f;
    public float shrinkDuration = 1.0f;
    public float maxScale = 1.0f;
    public float velocity = 0.01f;
    public float rotationVelocity = 0.01f;
    public Material material;

    private Queue<Particle> particlePool = new Queue<Particle>();
    private List<Particle> activeParticles = new List<Particle>();

    Transform parent;

    public SimpleParticleSystem(Transform parent)
    {
        this.parent = parent;
    }

    internal void Start()
    {
        InitializeParticles();
        SpawnInitialParticles();
    }

    internal void Update()
    {
        UpdateParticles();
    }

    private void InitializeParticles()
    {
        var quadPrefab = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quadPrefab.transform.SetParent(parent);
        quadPrefab.transform.ResetTRS();
        quadPrefab.layer = parent.gameObject.layer;
        GameObject.Destroy(quadPrefab.GetComponent<Collider>());
        quadPrefab.GetComponent<Renderer>().sharedMaterial = material;

        for (int i = 0; i < poolSize; i++)
        {
            var particle = new Particle();
            particle.gameObject = GameObject.Instantiate(quadPrefab, Vector3.zero, Quaternion.identity, parent);
            particle.transform.ResetTRS();
            particle.gameObject.SetActive(false);
            particle.data = new ParticleSystemData();
            particlePool.Enqueue(particle);
        }

        quadPrefab.SetActive(false);
    }

    private void SpawnInitialParticles()
    {
        for (int i = 0; i < initialSpawningCount; i++)
        {
            var p = SpawnParticle();
        }
    }

    private Particle SpawnParticle()
    {
        if (particlePool.Count == 0) return null;

        var particle = particlePool.Dequeue();
        float angle = Random.value * 360 * Mathf.Deg2Rad;
        Vector2 spawnPosition = (spawnRadius + Random.Range(-1,1) * spawnRadiusDiff) * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) ;
        particle.rand = Random.Range(-1,1);
        var p = new Vector3(spawnPosition.x, spawnPosition.y, particle.rand * 0.4f);
        particle.transform.localPosition = p;
        particle.transform.localScale = Vector3.zero;
        particle.gameObject.SetActive(true);
        particle.data.startTime = Time.time;
        activeParticles.Add(particle);
        
        OnParticleSpawned?.Invoke(particle);

        return particle;
    }

    private void UpdateParticles()
    {
        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            var particle = activeParticles[i];

            if (particle == null)
            {
                activeParticles.RemoveAt(i);
                continue;
            }

            float elapsed = Time.time - particle.data.startTime;

            if (elapsed > lifeDuration)
            {
                DeactivateParticle(particle);
                activeParticles.RemoveAt(i);
                SpawnParticle();
            }
            else if (elapsed <= growDuration)
            {
                particle.transform.localScale = (elapsed / growDuration) * Vector3.one * maxScale;
            }
            else if (elapsed >= lifeDuration - shrinkDuration)
            {
                particle.transform.localScale = ((lifeDuration - elapsed) / shrinkDuration) * Vector3.one * maxScale;
            }
            else
            {
                particle.transform.localScale = Vector3.one * maxScale;
            }
            if (velocity > 0)
                particle.transform.Translate((Vector2)particle.transform.localPosition.normalized * velocity * Time.deltaTime, Space.Self);
            if (rotationVelocity > 0)
                particle.transform.Rotate(0, 0, rotationVelocity * Time.deltaTime * (particle.rand > 0 ? 1 : -1), Space.Self);
        }
    }

    private void DeactivateParticle(Particle particle)
    {
        particle.gameObject.SetActive(false);
        particle.data.ResetData();
        particle.transform.localScale = Vector3.zero;
        particlePool.Enqueue(particle);
    }
}

public class Particle
{
    public GameObject gameObject;
    public ParticleSystemData data;
    public Transform transform { get { return gameObject.transform; } }
    public float rand;
}

public class ParticleSystemData
{
    public float startTime;

    internal void OnEnable()
    {
        startTime = Time.time;
    }

    public void ResetData()
    {
        startTime = Time.time;
    }
}
}