using System.Collections.Generic;
using UnityEngine;

public class PartClickAndDrag : MonoBehaviour
{
    [SerializeField] private GameObject greenSilhouette;
    [SerializeField] private GameObject redSilhouette;

    private bool isDragging = false;
    private bool canSnap = true; 
    private Vector3 originalPosition;
    private Vector3 screenPointOffset;
    private Transform snapPoint;
    private Transform originalParent;
    private Animator animator;

    [SerializeField] private float snapProximityMouse = 1.0f;
    [SerializeField] private Transform serializedSnapPoint;
    [SerializeField] private List<GameObject> gameObjects;

    private void Start()
    {
        snapPoint = serializedSnapPoint;
        originalPosition = transform.position;
        originalParent = transform.parent;
                
        if (greenSilhouette != null)
        {
            greenSilhouette.SetActive(false);
        }
        if (redSilhouette != null)
        {
            redSilhouette.SetActive(false);
        }

        animator = GetComponent<Animator>();       
    }

    private void OnMouseDown()
    {
        CheckChildCount();

        isDragging = true;
        screenPointOffset = transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z));
              
        if (greenSilhouette != null && canSnap)
        {
            greenSilhouette.SetActive(true);
        }
    }

    private void OnMouseUp()
    {
        isDragging = false;

        if (canSnap && Vector3.Distance(transform.position, snapPoint.position) <= snapProximityMouse)
        {
            transform.position = snapPoint.position;
            transform.parent = snapPoint;

            if (animator != null)
            {
                animator.SetTrigger("Snap");
            }
        }
        else
        {
            transform.position = originalPosition;
            transform.parent = originalParent;
        }
               
        if (greenSilhouette != null)
        {
            greenSilhouette.SetActive(false);
        }
        if (redSilhouette != null)
        {
            redSilhouette.SetActive(false);
        }
    }

    private void Update()
    {
        if (isDragging)
        {
            Vector3 currentMousePosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z);
            Vector3 currentPosition = Camera.main.ScreenToWorldPoint(currentMousePosition) + screenPointOffset;
            transform.position = currentPosition;            

            if (canSnap && Vector3.Distance(transform.position, snapPoint.position) <= snapProximityMouse)
            {
                transform.position = snapPoint.position;
            }
        }
    }

    private void CheckChildCount()
    {
        bool allHaveMoreThanTwoChildren = true;

        foreach (GameObject obj in gameObjects)
        {
            if (obj.transform.childCount <= 2)
            {
                allHaveMoreThanTwoChildren = false;
                break;
            }
        }        
                
        canSnap = allHaveMoreThanTwoChildren;
        if (redSilhouette != null)
        {
            redSilhouette.SetActive(!canSnap);
        }        
    }
}