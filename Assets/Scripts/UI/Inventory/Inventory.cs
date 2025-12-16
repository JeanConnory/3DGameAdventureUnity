using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public Button confirmBt;

    public static Inventory Instance;

    private List<InventorySlot> slots = new List<InventorySlot>();

    public GameObject inventoryCanvas;
    
    public GameObject container;

    private void Awake()
    {
        Instance = this;

        slots.Clear();

        foreach (InventorySlot slot in container.GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }
    }

    public void AddItem(ItemData item)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.itemData == null)
            {
                slot.itemData = item;
                Debug.Log("Item adicionado: " + item.name);
                return;
            }
        }
    }


    public void ActivateInventory(bool isActive)
    {
        inventoryCanvas.SetActive(isActive);
    }

    public void RemoveApllyEffect()
    {
        confirmBt.onClick.RemoveAllListeners();
    }
}
