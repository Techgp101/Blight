using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySistem : MonoBehaviour
{
    [SerializeField] private GameManagerSO gmSO;

    [SerializeField] private List<ItemSO> combatItems = new List<ItemSO>();
    [SerializeField] private List<ItemSO> nonCombatItems = new List<ItemSO>();

    public List<ItemSO> CombatItems { get => combatItems; set => combatItems = value; }

    private void OnEnable()
    {
        gmSO.ItemObtained += GmSO_ItemObtained;
    }

    private void GmSO_ItemObtained(ItemSO item)
    {
        if (item.UsableInCombat)
        {
            //combatItems.Add(item);
            bool alreadyGotItem = false;
            for (int i = 0; i < combatItems.Count; i++)
            {
                if (item.ItemType1 == combatItems[i].ItemType1)
                {
                    alreadyGotItem = true;
                    combatItems[i].ItemAmount++;
                }
            }

            if (!alreadyGotItem)
            {
                combatItems.Add(item);
            }
        }
        else
        {
            bool alreadyGotItem = false;
            for (int i = 0; i < nonCombatItems.Count; i++)
            {
                if (item.ItemType1 == nonCombatItems[i].ItemType1)
                {
                    alreadyGotItem = true;
                    nonCombatItems[i].ItemAmount++;
                }
            }

            if (!alreadyGotItem)
            {
                nonCombatItems.Add(item);
            }
        }

        // AQUI ORDENAR LOS ITEMS POR INDES Y LUEGO EN COMBATE CUANDO LO ENSEÑES CONTAR ANTES DE ENSEÑARLO POR EL CANVAS
        
        for(int i = 0; i < combatItems.Count; i++)
        {
            for(int j = 0; j < combatItems.Count - 1; j++)
            {
                if (combatItems[j].IndexOrder > combatItems[j + 1].IndexOrder)
                {
                    ItemSO aux = combatItems[j];
                    combatItems[j] = combatItems[j + 1];
                    combatItems[j + 1] = aux;
                }
            }
        }
    }

    private void OnDisable()
    {
        gmSO.ItemObtained -= GmSO_ItemObtained;
    }
}
