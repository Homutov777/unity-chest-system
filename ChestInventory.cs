using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChestInventory : MonoBehaviour
{
    [System.Serializable]
    public class LootItem 
    {
        public string itemName;
        public Sprite itemIcon;
        public int minCount = 1;
        public int maxCount = 50;
    }

    [SerializeField] private LootItem[] listOfItems; // список предметов 
    [SerializeField] private Image[] slotIcons; // 18 иконок
    [SerializeField] private TextMeshProUGUI[] slotTexts; // текст для слотов 
    
    private void Start()
    {
        SetTextSize(27);
    }
    public void ItemGeneration()
    {
        for(int i = 0; i < slotIcons.Length; i++)
        {
            if(Random.Range(0f, 1f) < 0.5f)
            {
                
                LootItem item = listOfItems[Random.Range(0, listOfItems.Length)];
                
                int rand = Random.Range(item.minCount, item.maxCount + 1);
                slotIcons[i].sprite = item.itemIcon;
                slotIcons[i].color = Color.white;
                slotTexts[i].text = item.itemName + " x" + rand;
                
            }

            else
            {
                slotIcons[i].sprite = null;
                slotIcons[i].color = Color.black;
                slotTexts[i].text = "";
            }
            

        }
    }

    public void SetTextSize( float newSize)
    {
        foreach(var text in slotTexts)
        {
            text.fontSize = newSize;
        }
    }

}
