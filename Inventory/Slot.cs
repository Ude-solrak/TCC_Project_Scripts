using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class Slot : MonoBehaviour
{
    private InventoryManager Inventory;

    public int i;
    public TextMeshProUGUI amountText;
    public int amount;

    void Start()
    {
        Inventory = FindAnyObjectByType<InventoryManager>();
        UpdateUI();
    }

    public void UpdateUI()
    {
        amountText.text = amount.ToString();
        amountText.enabled = amount > 1;
    }

    public void AddItem()
    {
        amount++;
        UpdateUI();
    }

    public void RemoveItem()
    {
        amount--;

        if (amount <= 0)
        {
            Inventory.isFull[i] = false;

            Spawn item = GetComponentInChildren<Spawn>();
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }

        UpdateUI();
    }

    public void DropItem()
    {
        RemoveItem();
    }
}
