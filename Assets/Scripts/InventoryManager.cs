using UnityEngine;


public class InventoryManager : MonoBehaviour
{

    // We need to create an an inventory string array //
    // 4 rows and 4 columns //
    private string[,] inventory = new string[5, 4];

    public void AddItem(int row, int column, string item)
    {
        if (row < 0 || row >= 5 || column < 0 || column >= 4 )
        {
            return; // item wanting to add is out of bounds //
        }

        if (inventory[row, column] != null)
        {
            return; // cannot place the item there //
        }

        inventory[row, column] = item;

        Debug.Log("Added" + item);
    }

    public void RemoveItem(int row, int column)
    {
        if (row < 0 || row >= 4 || column < 0 || column >= 4 )
        {
            return; // item wanting to add is out of bounds //
        }

        inventory[row, column] = null;
    }

    public void MoveItem(
        int oldRow, 
        int oldColumn,
        int newRow, 
        int newColumn,
        string item)
    {
        if (oldRow < 0 || oldRow >= 5 || oldColumn < 0 || oldColumn >= 4
            || newRow < 0 || newRow >= 5 || newColumn < 0 || newColumn >= 4)
        {
            return;
        }

        if (oldRow == newRow && oldColumn == newColumn)
        {
            return;
        }
        if(inventory[newRow, newColumn] != null)
        {
            return;
        }

        inventory[oldRow, oldColumn] = null;
        inventory[newRow, newColumn] = item;

        Debug.Log("Moved " + item);
        PrintInventory();
    }
    public void PrintInventory()
    {
        for (int i = 0; i < 4; i++)
        {
            string row = "";

            for (int j = 0; j < 4; j++)
            {
                row += (string.IsNullOrEmpty(inventory[i, j]) ? "---" : inventory[i, j]) + " | ";
            }

            Debug.Log(row);
        }
    }
}
