using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("DROP DETECTED!");

        InventoryItem inventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();

        if (inventoryItem == null)
        {
            Debug.Log("No InventoryItem found!");
            return;
        }

        InventoryItem existingItem = GetComponentInChildren<InventoryItem>();

        if (existingItem == null)
        {
            Debug.Log("Slot is empty. Moving item!");
            inventoryItem.parentAfterDrag = transform;
        }
        else
        {
            Debug.Log("Slot is occupied!");
        }
    }
}