using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public class ShowTouches : MonoBehaviour
{

    // Workaround for stylus detection: this is modified externally by DrawView
    public static bool Drawing = false;

    public GameObject touchIndicatorPrefab;
    public int maxTouchIndicators = 5;

    private List<GameObject> touchIndicators = new List<GameObject>();
    private void Start()
    {
        for (int i = 0; i < maxTouchIndicators; i++)
        {
            GameObject indicator = Instantiate(touchIndicatorPrefab, transform);
            indicator.SetActive(false);
            touchIndicators.Add(indicator);
        }
        touchIndicatorPrefab.SetActive(false);

        if (WorldStudioMain.IS_WORKSHOP)
            gameObject.SetActive(false);
    }
    
    private void Update()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                if (i < maxTouchIndicators)
                {
                    GameObject indicator = touchIndicators[i];
                    Vector3 screenPos = new Vector3(touch.position.x, touch.position.y, 0);
                    indicator.transform.position = screenPos;
                    indicator.SetActive(true);
                    // check if touch is pen
                    //
                    //
                    indicator.transform.GetChild(2).gameObject.SetActive(!Drawing);
                    indicator.transform.GetChild(3).gameObject.SetActive(Drawing);
                }
            }
            else
            {
                touchIndicators[i].SetActive(false);
            }
        }
        
        for (int i = Input.touchCount; i < maxTouchIndicators; i++)
        {
            touchIndicators[i].SetActive(false);
        }
    }
}
}