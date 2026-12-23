using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{


    [Header("UI")]
    public Image image;
    public string itemName;

    public Transform parentAfterDrag;

    private void Awake()
    {
        if (image == null)
        {
            image = GetComponent<Image>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        image.raycastTarget = false; // Disable raycast target to allow dragging
        parentAfterDrag = transform.parent; // Store the original parent
        transform.SetParent(transform.root); // Move the item to the root of the hierarchy for dragging
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; // Move the item with the mouse
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        image.raycastTarget = true; // Re-enable raycast target after dragging
        transform.SetParent(parentAfterDrag); // Return the item to its original parent
    }
}
