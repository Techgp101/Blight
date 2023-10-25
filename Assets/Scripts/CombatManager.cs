using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    //[SerializeField] private GameObject[] enemyUnits;

    [SerializeField] private Unit[] enemyUnits = new Unit[4];

    [SerializeField] private int maxEnemyUnits;

    [SerializeField] List<UnitSO> enemiesList;
    void Start()
    {
        maxEnemyUnits = Random.Range(2, 5);

        for(int i = 0; i < maxEnemyUnits; i++)
        {
            enemyUnits[i].unitName = enemiesList[i].UnitName;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
