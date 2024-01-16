using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Status : MonoBehaviour
{
    [SerializeField] private string statusName;
    [SerializeField] private int turnsRemaining;

    public string StatusName { get => statusName; set => statusName = value; }
    public int TurnsRemaining { get => turnsRemaining; set => turnsRemaining = value; }
}
