using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New DataCombatSettings", menuName = "CombatSettings")]
public class DataCombatSettings : ScriptableObject
{
    [SerializeField] int sceneIndex = 1;
    [SerializeField] private int minSpawn;
    [SerializeField] private int maxSpawn;

    public int SceneIndex { get => sceneIndex; set => sceneIndex = value; }
    public int MinSpawn { get => minSpawn; set => minSpawn = value; }
    public int MaxSpawn { get => maxSpawn; set => maxSpawn = value; }
}
