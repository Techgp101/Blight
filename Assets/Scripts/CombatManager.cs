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
    [SerializeField] List<PlayableUnitSO> charactersList;

    [SerializeField] List<Unit> unitsList = new List<Unit>();

    [SerializeField] Transform enemyTr, enemyTr2, enemyTr3, enemyTr4;
    [SerializeField] Transform playerTr, playerTr2, playerTr3, playerTr4;

    [SerializeField] private CharacterHUD[] chHUDs = new CharacterHUD[4];

    public int MaxEnemyUnits { get => maxEnemyUnits; set => maxEnemyUnits = value; }
    public int MaxPlayerUnits { get => maxPlayerUnits; set => maxPlayerUnits = value; }

    void Awake()
    {
        maxEnemyUnits = Random.Range(2, 5);
        maxPlayerUnits = 4;
        DeactivateExtraUnits();
        InitializeEnemies();
        InitializeCharacters();
        

    }

    void Start()
    {
        SetCharactersHUDs();
        MixPlayersEnemies();
        SetTurnOrder();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            SetCharactersHUDs();
        }
        if (Input.GetKeyDown(KeyCode.E))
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

        if(maxPlayerUnits < 4)
        {
            playerTr4.gameObject.SetActive(false);

            if(maxPlayerUnits < 3)
            {
                playerTr3.gameObject.SetActive(false);

                if(maxPlayerUnits < 2)
                {
                    playerTr2.gameObject.SetActive(false);
                }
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
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            playableUnits[i].UnitName = charactersList[i].UnitName;

            playableUnits[i].CurrentHP = charactersList[i].BaseHealth;
            playableUnits[i].MaxHP = charactersList[i].BaseHealth;

            playableUnits[i].CurrentAttack = charactersList[i].BaseAttack;
            playableUnits[i].InitialAttack = charactersList[i].BaseAttack;

            playableUnits[i].CurrentMagicPower = charactersList[i].BaseMagicPower;
            playableUnits[i].InitialMagicPower = charactersList[i].BaseMagicPower;

            playableUnits[i].CurrentDefense = charactersList[i].BaseDefense;
            playableUnits[i].InitialDefense = charactersList[i].BaseDefense;

            playableUnits[i].CurrentMagicDefense = charactersList[i].BaseMagicDefense;
            playableUnits[i].InitialMagicDefense = charactersList[i].BaseMagicDefense;

            playableUnits[i].CurrentSpeed = charactersList[i].BaseSpeed;
            playableUnits[i].InitialSpeed = charactersList[i].BaseSpeed;

            playableUnits[i].IsPlayable = true;

            playableUnits[i].AbilitiesList = charactersList[i].AbilitiesList;

            playableUnits[i].CurrentUnitMana = charactersList[i].Mana;
            playableUnits[i].InitialUnitMana = charactersList[i].Mana;

            playableUnits[i].UnitLevel = charactersList[i].CharacterLevel;

            playableUnits[i].CurrentUnitEXP = charactersList[i].CurrentEXP;
            playableUnits[i].LvlUpUnitEXP = charactersList[i].LevelUpEXP;
        }
    }

    void MixPlayersEnemies()
    {
        for (int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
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

    void SetTurnOrder()
    {
        for(int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
        {
            for(int j = 0; j < (maxEnemyUnits + maxPlayerUnits) - 1; j++)
            {
                if (unitsList[j].CurrentSpeed < unitsList[j + 1].CurrentSpeed)
                {
                    Unit aux = unitsList[j];
                    unitsList[j] = unitsList[j + 1];
                    unitsList[j + 1] = aux;
                }
            }
        }
    }

    void SetCharactersHUDs()
    {
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            chHUDs[i].SetCharacterHUD(playableUnits[i]);
        }       
    }
}
