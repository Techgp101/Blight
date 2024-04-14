using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New DataController", menuName = "DataController")]
public class DataControllerSO : ScriptableObject
{
    [Header ("Initial Values")]
    [SerializeField] private Vector3 playerPositionInitial;
    [SerializeField] private bool gotKeyInitial;
    [SerializeField] private int currentPlayerZoneInitial;

    [Header ("InGame values")]
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] private bool gotKey;
    [SerializeField] private int currentPlayerZone;

    [Header("Other")]
    [SerializeField] private List<ItemSO> combatItemsListData;


    public Vector3 PlayerPosition { get => playerPosition; set => playerPosition = value; }
    public bool GotKey { get => gotKey; set => gotKey = value; }
    public int CurrentPlayerZone { get => currentPlayerZone; set => currentPlayerZone = value; }
    public List<ItemSO> CombatItemsListData { get => combatItemsListData; set => combatItemsListData = value; }

    private void OnEnable()
    {
        //health = max Health (Como para resetear las cosas cada vez que le damos al play)(No se como funcionara con sistema de guardado, definitivamente así no)
        playerPosition = playerPositionInitial;
        gotKey = gotKeyInitial;
        currentPlayerZone= currentPlayerZoneInitial;
    }
}
