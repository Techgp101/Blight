using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private Unit[] enemyUnits = new Unit[4];
    [SerializeField] private Unit[] playableyUnits = new Unit[4];

    [SerializeField] private static int maxEnemyUnits;
    [SerializeField] private static int maxPlayerUnits;

    [SerializeField] List<Unit> unitsList = new List<Unit>();

    [SerializeField] List<UnitSO> enemiesList;

    [SerializeField] Transform enemyTr, enemyTr2, enemyTr3, enemyTr4;
    [SerializeField] Transform playerTr, playerTr2, playerTr3, playerTr4;

    public int MaxEnemyUnits { get => maxEnemyUnits; set => maxEnemyUnits = value; }
    public int MaxPlayerUnits { get => maxPlayerUnits; set => maxPlayerUnits = value; }

    void Awake()
    {
        maxEnemyUnits = Random.Range(2, 5);

        InitializeEnemies();

        for(int i = 0; i < maxEnemyUnits + maxPlayerUnits; i++)
        {
            if(i < maxEnemyUnits)
            {
                unitsList[i] = enemyUnits[i];
            }
            else
            {
                unitsList[i] = playableyUnits[i - maxEnemyUnits];
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            //enemyUnits[0].OnAction();
            //for(int i = 0; i < maxEnemyUnits; i++)
            //{
            //    enemyUnits[i].OnAction(enemyTr, enemyTr2, enemyTr3, enemyTr4, playerTr, playerTr2, playerTr3, playerTr4);
            //}
            enemyUnits[0].OnAction(enemyTr, enemyTr2, enemyTr3, enemyTr4, playerTr, playerTr2, playerTr3, playerTr4);
        }
    }

    void InitializeEnemies()
    {
        int unitIndex = 0;
        for (int i = 0; i < maxEnemyUnits; i++)
        {
            unitIndex = Random.Range(0, enemiesList.Count);
            //enemyUnits[i].UnitName = enemiesList[unitIndex].UnitName;
            enemyUnits[i].UnitName = enemiesList[i].UnitName;

            enemyUnits[i].CurrentHP = enemiesList[i].BaseHealth;
            enemyUnits[i].MaxHP = enemiesList[i].BaseHealth;

            enemyUnits[i].InitialAttack = enemiesList[i].BaseAttack;
            enemyUnits[i].CurrentAttack = enemiesList[i].BaseAttack;

            enemyUnits[i].InitialMagicPower = enemiesList[i].BaseMagicPower;
            enemyUnits[i].CurrentMagicPower = enemiesList[i].BaseMagicPower;

            enemyUnits[i].InitialDefense = enemiesList[i].BaseDefense;
            enemyUnits[i].CurrentDefense = enemiesList[i].BaseDefense;

            enemyUnits[i].InitialSpeed = enemiesList[i].BaseSpeed;
            enemyUnits[i].CurrentSpeed = enemiesList[i].BaseSpeed;

            enemyUnits[i].AbilitiesList = enemiesList[i].AbilitiesList;
        }
    }
}
