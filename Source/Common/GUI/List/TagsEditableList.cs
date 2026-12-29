using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Linq;

namespace DoodleStudioWorld
{
// A list of editable tags
public class TagsEditableList : MonoBehaviour
{
    public UnityAction<string> OnPressTagRemove;

    public Transform buttonsHolder;
    public GameObject buttonPrefab;

    ScrollRect _scrollRect;

    void OnEnable()
    {
        buttonPrefab.SetActive(false);
        _scrollRect = GetComponentInChildren<ScrollRect>();
    }

    void Start()
    {
        
    }

    internal void OnShow()
    {
        buttonsHolder.transform.DestroyAllChildren();
    }
    internal void OnHide()
    {
        
    }

    IEnumerator PopulateButtons(DoodleStudio.Animation.AnimationSettings settings)
    {
        buttonsHolder.transform.DestroyAllChildren();

        foreach(var t in settings.Tags)
        {
            var but = Instantiate(buttonPrefab, buttonsHolder);
            but.SetActive(true);

            but.GetComponentInChildren<TextMeshProUGUI>().text = t;

            but.GetComponentInChildren<Button>().onClick.AddListener(
                () => OnPressTagRemove?.Invoke(t)
            );
            yield return null;
        }
        _scrollRect.horizontalNormalizedPosition = 1;
    }

    internal void Populate(DoodleStudio.Animation.AnimationSettings settings)
    {
        StopAllCoroutines();
        StartCoroutine(PopulateButtons(settings));
    }

}
}