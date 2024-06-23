using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New DataController", menuName = "DataController")]
public class DataControllerSO : ScriptableObject
{


    [Header ("InGame values")]
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] private bool gotKey;
    [SerializeField] private int currentPlayerZone;

    [Header ("First time bools")]
    [SerializeField] private bool haveBeenInForest;
    [SerializeField] private bool haveBeenInSnow;
    [SerializeField] private bool haveBeenInRedSnow;

    [Header("Original position Scenes")]
    public Vector3 ogPositionForest;
    public Vector3 ogPositionSnow;
    public Vector3 ogPositionRedSnow;

    [Header("Other")]
    [SerializeField] private List<ItemSO> combatItemsListData;


    public Vector3 PlayerPosition { get => playerPosition; set => playerPosition = value; }
    public bool GotKey { get => gotKey; set => gotKey = value; }
    public int CurrentPlayerZone { get => currentPlayerZone; set => currentPlayerZone = value; }
    public List<ItemSO> CombatItemsListData { get => combatItemsListData; set => combatItemsListData = value; }
    public bool HaveBeenInForest { get => haveBeenInForest; set => haveBeenInForest = value; }
    public bool HaveBeenInSnow { get => haveBeenInSnow; set => haveBeenInSnow = value; }
    public bool HaveBeenInRedSnow { get => haveBeenInRedSnow; set => haveBeenInRedSnow = value; }

    private void OnEnable()
    {

    }
}
