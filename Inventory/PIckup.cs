using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PIckup : MonoBehaviour
{

    private InventoryManager Inventory;
    public GameObject ItemButton;
    public string ItemName; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Inventory = FindAnyObjectByType<InventoryManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < Inventory.slots.Length; i++)
            {
                if (Inventory.isFull[i] == true && Inventory.slots[i].GetComponent<Slot>().amount < 2 && ItemName == Inventory.slots[i].GetComponentInChildren<Spawn>().ItemName )
                {
                    Inventory.slots[i].GetComponent<Slot>().AddItem();
                    Destroy(gameObject);
                    break;
                }

                if (Inventory.isFull[i] == false)
                {
                    Inventory.isFull[i] = true;
                    Instantiate(ItemButton, Inventory.slots[i].transform, false);
                    Inventory.slots[i].GetComponent<Slot>().amount += 1;
                    Destroy(gameObject);
                    break;
                }
            }
        }
    }
}
