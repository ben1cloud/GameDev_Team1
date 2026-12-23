using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public int row;
    public int column;

    private InventoryManager inventoryManager;

    private void Start()
    {
        Debug.Log("Searching for InventoryManager...");

        InventoryManager[] managers =
            FindObjectsByType<InventoryManager>(FindObjectsSortMode.None);

        Debug.Log("Managers found: " + managers.Length);

        if (managers.Length > 0)
        {
            inventoryManager = managers[0];
            Debug.Log("Manager connected!");
        }
    }

    private void Awake()
    {
        int index = transform.GetSiblingIndex(); // position under its parent

        if (transform.parent.name == "ToolBar")
        {
            row = 4;
            column = index;
        }
        else
        {
            row = index / 4;
            column = index % 4;
        }
    }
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

            // get the original slot //
            InventorySlot sourceSlot = inventoryItem.parentAfterDrag.GetComponent<InventorySlot>();

            if (sourceSlot != null)
            {
                // Update the 2D array 
                inventoryManager.MoveItem(
                    sourceSlot.row,
                    sourceSlot.column, 
                    row,
                    column,
                    inventoryItem.itemName
                );
            }
            else
            {
                inventoryManager.AddItem(
                    row, 
                    column,
                    inventoryItem.itemName
                );

            }

            inventoryItem.parentAfterDrag = transform;
        }
    
        else
        {
            Debug.Log("Slot is occupied!");
        }
    }
}