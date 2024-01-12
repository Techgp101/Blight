using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Unit : MonoBehaviour
{
    #region Variables
    [SerializeField] string unitName;
    //[SerializeField] string unitEXP;

    [SerializeField] int currentHP;
    [SerializeField] int maxHP;

    [SerializeField] int currentAttack;
    [SerializeField] int initialAttack;

    [SerializeField] int currentMagicPower;
    [SerializeField] int initialMagicPower;

    [SerializeField] int currentDefense;
    [SerializeField] int initialDefense;

    [SerializeField] int currentMagicDefense;
    [SerializeField] int initialMagicDefense;

    [SerializeField] int currentSpeed;
    [SerializeField] int initialSpeed;

    private enum State { POISON, SLEEP, CORRUPTED }

    [SerializeField] List<State> unitStates = new List<State>();

    [SerializeField] private bool isPlayable;

    [SerializeField] CombatManager combatManager;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();
    #endregion

    #region Encapsulation
    public string UnitName { get => unitName; set => unitName = value; }
    public int CurrentHP { get => currentHP; set => currentHP = value; }
    public int InitialAttack { get => initialAttack; set => initialAttack = value; }
    public int CurrentAttack { get => currentAttack; set => currentAttack = value; }
    public int InitialMagicPower { get => initialMagicPower; set => initialMagicPower = value; }
    public int CurrentMagicPower { get => currentMagicPower; set => currentMagicPower = value; }
    public int InitialDefense { get => initialDefense; set => initialDefense = value; }
    public int CurrentDefense { get => currentDefense; set => currentDefense = value; }
    public int InitialMagicDefense { get => initialMagicDefense; set => initialMagicDefense = value; }
    public int CurrentMagicDefense { get => currentMagicDefense; set => currentMagicDefense = value; }
    public int InitialSpeed { get => initialSpeed; set => initialSpeed = value; }
    public int CurrentSpeed { get => currentSpeed; set => currentSpeed = value; }
    public int MaxHP { get => maxHP; set => maxHP = value; }
    public bool IsPlayable { get => isPlayable; set => isPlayable = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }
    #endregion

    private void Start()
    {
        unitStates.Add(State.POISON);
        unitStates.Add(State.SLEEP);
        unitStates.Add(State.CORRUPTED);
        
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.O))
        {
            unitStates.Add(State.POISON);
        }
        if(Input.GetKeyDown(KeyCode.L))
        {
            unitStates.Remove(State.POISON);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            unitStates.Remove(State.SLEEP);
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            unitStates.Remove(State.CORRUPTED);
        }
    }

    public void OnAction(ref int usedAbilityIndex, int targetIndex, Transform _enemyTr, Transform _enemyTr2, Transform _enemyTr3, Transform _enemyTr4, Transform _playerTr, Transform _playerTr2, Transform _playerTr3, Transform _playerTr4)
    {
        if(isPlayable == true)
        {
            if (abilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                UseAbilityOn(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _enemyTr, _enemyTr2, _enemyTr3, _enemyTr4);
            }
            else
            {
                UseAbilityOn(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _playerTr, _playerTr2, _playerTr3, _playerTr4);
            }
        }
        else
        {
            usedAbilityIndex = Random.Range(0, abilitiesList.Count);

            if (abilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                UseAbilityOn(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _playerTr, _playerTr2, _playerTr3, _playerTr4);
            }
            else
            {
                UseAbilityOn(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _enemyTr, _enemyTr2, _enemyTr3, _enemyTr4);
            }
        }     
    }

    public abstract void UseAbilityOn(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4);

}
