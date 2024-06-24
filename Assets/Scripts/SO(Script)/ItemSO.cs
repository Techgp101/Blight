using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Item")]
public class ItemSO : ScriptableObject
{
    //[SerializeField] private string itemName; //Probablemente esto debería ser un enum
    public enum ItemType { POCION, HIPERPOCION, MANAPOTION, REVIVIR, MAXREVIVIR, ANTIDOTO , ELIXIR, BANDAGE, POTION, REVIVE, LARGEREVIVE }
    [SerializeField] ItemType itemType;
    [SerializeField] private int itemAmount;
    [SerializeField] private bool usableInCombat;
    [SerializeField] private int indexOrder;

    [SerializeField] private AbilitySO itemAbility;

    public ItemType ItemType1 { get => itemType; set => itemType = value; }
    public int ItemAmount { get => itemAmount; set => itemAmount = value; }
    public bool UsableInCombat { get => usableInCombat; set => usableInCombat = value; }
    public int IndexOrder { get => indexOrder; set => indexOrder = value; }
    public AbilitySO ItemAbility { get => itemAbility; set => itemAbility = value; }
    //[SerializeField] private Image itemIcon;


}
