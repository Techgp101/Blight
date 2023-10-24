using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit", menuName = "Unit")]
public class UnitSO : ScriptableObject
{
    public string unitName;
    public int idUnit;
    //public string description;

    //public loQueSea artwork;

    public int maxHealth;
    public int currentHealth;

    public int maxAttack;
    public int currentAttack;

    public int maxDefense;
    public int currentDefense;

    public void PrintName()
    {
        Debug.Log(unitName);
    }
}
