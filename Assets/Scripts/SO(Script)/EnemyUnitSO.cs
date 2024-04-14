using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New EnemyUnit", menuName = "EnemyUnit")]
public class EnemyUnitSO : UnitSO
{
    [Header("Enemy unique to:")]
    [SerializeField] private int unitID;

    [SerializeField] private string description;

    [SerializeField] private int givenEXP;

    public int UnitID { get => unitID; set => unitID = value; }
    public string Description { get => description; set => description = value; }
    public int GivenEXP { get => givenEXP; set => givenEXP = value; }
}
