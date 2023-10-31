using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private Unit[] enemyUnits = new Unit[4];

    [SerializeField] private int maxEnemyUnits;
    [SerializeField] private int maxPlayerUnits;

    [SerializeField] List<UnitSO> enemiesList;

    public int MaxEnemyUnits { get => maxEnemyUnits; set => maxEnemyUnits = value; }
    public int MaxPlayerUnits { get => maxPlayerUnits; set => maxPlayerUnits = value; }

    void Awake()
    {
        maxEnemyUnits = Random.Range(2, 5);

        for(int i = 0; i < maxEnemyUnits; i++)
        {
            enemyUnits[i].UnitName = enemiesList[i].UnitName;
            //enemyUnits[i].Damage = enemiesList[i].CurrentAttack;
            //enemyUnits[i].MaxHP = enemiesList[i].CurrentHealth;
            enemyUnits[i].CurrentHP = enemyUnits[i].MaxHP;

            enemyUnits[i].AbilitiesList = enemiesList[i].AbilitiesList;            
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            //enemyUnits[0].OnAction();
            for(int i = 0; i < maxEnemyUnits; i++)
            {
                //enemyUnits[i].OnAction(trcompi1, trcompi2, );
            }
        }
    }
}
