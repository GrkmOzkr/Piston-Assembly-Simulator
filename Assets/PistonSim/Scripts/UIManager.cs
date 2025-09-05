using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject congratulations; 
    public List<GameObject> snapPointObjects;

    private void Start()
    {
        congratulations.SetActive(false);
    }

    private void UpdateUI()
    {
        bool allSnapPointsFull = true;

        foreach (GameObject snapPoint in snapPointObjects)
        {
            int childCount = snapPoint.transform.childCount;
            if (childCount <= 2)
            {
                allSnapPointsFull = false;
                break; 
            }
        }
        
        if (congratulations != null)
        {
            congratulations.gameObject.SetActive(allSnapPointsFull);            
        }
    }

    private void Update()
    {
        UpdateUI();
    }
}