using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatSetterSettings : MonoBehaviour
{
    [SerializeField] int setToSceneIndex = 1;
    [SerializeField, Range(1, 4)] private int setToMinSpawn;
    [SerializeField, Range(2, 5)] private int setToMaxSpawn;

    [SerializeField] DataCombatSettings dataCombatSetts;
    void Start()
    {
        dataCombatSetts.MinSpawn = setToMinSpawn;
        dataCombatSetts.MaxSpawn = setToMaxSpawn;
        dataCombatSetts.SceneIndex= setToSceneIndex;
    }
}
