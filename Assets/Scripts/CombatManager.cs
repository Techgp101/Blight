using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private int maxEnemyUnits;
    [SerializeField] private int maxPlayerUnits;
    [SerializeField] private int currentZone;


    [SerializeField] private EnemyUnit[] enemyUnits = new EnemyUnit[4];
    [SerializeField] private PlayableUnit[] playableUnits = new PlayableUnit[4];


    [SerializeField] List<EnemyUnitSO> enemiesList;

    [SerializeField] List<Unit> unitsList = new List<Unit>();

    [SerializeField] Transform enemyTr, enemyTr2, enemyTr3, enemyTr4;
    [SerializeField] Transform playerTr, playerTr2, playerTr3, playerTr4;

    public int MaxEnemyUnits { get => maxEnemyUnits; set => maxEnemyUnits = value; }
    public int MaxPlayerUnits { get => maxPlayerUnits; set => maxPlayerUnits = value; }

    void Awake()
    {
        maxEnemyUnits = Random.Range(2, 5);

        DeactivateExtraUnits();
        InitializeEnemies();

        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            int usedAbilityIndex = 0, targetIndex = 0;
            enemyUnits[0].OnAction(usedAbilityIndex, targetIndex, enemyTr, enemyTr2, enemyTr3, enemyTr4, playerTr, playerTr2, playerTr3, playerTr4);
        }
    }

    void DeactivateExtraUnits()
    {
        if(maxEnemyUnits < 4)
        {
            enemyTr4.gameObject.SetActive(false);

            if(maxEnemyUnits < 3)
            {
                enemyTr3.gameObject.SetActive(false);
            }
        }
    }
    void InitializeEnemies()
    {
        int unitIndex = 0;
        for (int i = 0; i < maxEnemyUnits; i++)
        {
            unitIndex = Random.Range(0, enemiesList.Count);
            while(enemiesList[unitIndex].UnitID != currentZone)
            {
                unitIndex = Random.Range(0, enemiesList.Count);
            }

            enemyUnits[i].UnitName = enemiesList[unitIndex].UnitName;

            enemyUnits[i].CurrentHP = enemiesList[unitIndex].BaseHealth;
            enemyUnits[i].MaxHP = enemiesList[unitIndex].BaseHealth;

            enemyUnits[i].InitialAttack = enemiesList[unitIndex].BaseAttack;
            enemyUnits[i].CurrentAttack = enemiesList[unitIndex].BaseAttack;

            enemyUnits[i].InitialMagicPower = enemiesList[unitIndex].BaseMagicPower;
            enemyUnits[i].CurrentMagicPower = enemiesList[unitIndex].BaseMagicPower;

            enemyUnits[i].InitialDefense = enemiesList[unitIndex].BaseDefense;
            enemyUnits[i].CurrentDefense = enemiesList[unitIndex].BaseDefense;

            enemyUnits[i].InitialMagicDefense = enemiesList[unitIndex].BaseMagicDefense;
            enemyUnits[i].CurrentMagicDefense = enemiesList[unitIndex].BaseMagicDefense;

            enemyUnits[i].InitialSpeed = enemiesList[unitIndex].BaseSpeed;
            enemyUnits[i].CurrentSpeed = enemiesList[unitIndex].BaseSpeed;

            enemyUnits[i].IsPlayable = false;

            enemyUnits[i].GivenExp = enemiesList[unitIndex].GivenEXP;

            enemyUnits[i].AbilitiesList = enemiesList[unitIndex].AbilitiesList;
        }
    }

    void InitializeCharacters()
    {

    }

    void SetTurnOrder()
    {
        for (int i = 0; i < maxEnemyUnits + maxPlayerUnits; i++)
        {
            if (i < maxEnemyUnits)
            {
                unitsList[i] = enemyUnits[i];
            }
            else
            {
                unitsList[i] = playableUnits[i - maxEnemyUnits];
            }

        }
    }
}
