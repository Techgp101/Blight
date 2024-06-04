using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Unit : MonoBehaviour
{

    private Animator animator;

    private SpriteRenderer sr;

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

    [SerializeField] int myIndex;

    [SerializeField] Vector3 ogPosition;

    [SerializeField] private List<StatusAbilitySO.StatusType> statusList;

    [SerializeField] private bool isPlayable;

    [SerializeField] private Sprite unitIcon;

    [SerializeField] CombatManager combatManager;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    [SerializeField] List<ItemSO> unitItemsList = new List<ItemSO>();

    [SerializeField] AnimatorOverrideController animOverrideController;

    [SerializeField] float ability1AnimationTimer, ability2AnimationTimer;

    [SerializeField] private float scaleFact;

    [SerializeField] private Vector3 reposition;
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
    public Sprite UnitIcon { get => unitIcon; set => unitIcon = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }
    public List<StatusAbilitySO.StatusType> StatusList { get => statusList; set => statusList = value; }
    public List<ItemSO> UnitItemsList { get => unitItemsList; set => unitItemsList = value; }
    public AnimatorOverrideController AnimOverrideController { get => animOverrideController; set => animOverrideController = value; }
    public Vector3 OgPosition { get => ogPosition; set => ogPosition = value; }
    public float Ability1AnimationTimer { get => ability1AnimationTimer; set => ability1AnimationTimer = value; }
    public float Ability2AnimationTimer { get => ability2AnimationTimer; set => ability2AnimationTimer = value; }
    public float ScaleFact { get => scaleFact; set => scaleFact = value; }
    public Vector3 Reposition { get => reposition; set => reposition = value; }
    public int MyIndex { get => myIndex; set => myIndex = value; }

    //public List<StatusSO> StatusList { get => statusList; set => statusList = value; }

    //public List<Status> StatusList { get => statusList; set => statusList = value; }

    //public List<Status> UnitStatuses { get => unitStatuses; set => unitStatuses = value; }
    #endregion

    private void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        animator.runtimeAnimatorController = animOverrideController;
       
    }

    #region Funciones de animacion

    public void TriggerAbility1Animation()
    {
        animator.SetTrigger("ability1Trigger");
    }

    public void TriggerAbility2Animation()
    {
        animator.SetTrigger("ability2Trigger");
    }

    public void TriggerDamageAnimation()
    {
        animator.SetTrigger("damageTrigger");
        StartCoroutine(BlinkSR());
    }

    public void TriggerRebirthAnimation()
    {
        animator.SetTrigger("rebirthTrigger");
    }

    public void InitializeOgPostiion()
    {
        ogPosition = this.transform.position;
    }

    IEnumerator BlinkSR()
    {
        yield return new WaitForSeconds(0.1f);
        GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(0.1f);
        GetComponent<SpriteRenderer>().enabled = true;
        yield return new WaitForSeconds(0.1f);
        GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(0.1f);
        GetComponent<SpriteRenderer>().enabled = true;
    }

    #endregion

    public void OnAction(ref int usedAbilityIndex, int targetIndex, Transform _enemyTr, Transform _enemyTr2, Transform _enemyTr3, Transform _enemyTr4, Transform _playerTr, Transform _playerTr2, Transform _playerTr3, Transform _playerTr4)
    {
        if(isPlayable == true)
        {
            if (abilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                UseAbilityOnEnemies(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _enemyTr, _enemyTr2, _enemyTr3, _enemyTr4);
            }
            else
            {
                UseAbilityOnAllies(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _playerTr, _playerTr2, _playerTr3, _playerTr4);
            }
        }
        else
        {
            //usedAbilityIndex = Random.Range(0, abilitiesList.Count);

            if (abilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                UseAbilityOnEnemies(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _playerTr, _playerTr2, _playerTr3, _playerTr4);
            }
            else
            {
                UseAbilityOnAllies(combatManager, abilitiesList, usedAbilityIndex, targetIndex, _enemyTr, _enemyTr2, _enemyTr3, _enemyTr4);
            }
        }     
    }

    public void OnActionItem(ref int usedAbilityIndex, int targetIndex, Transform _enemyTr, Transform _enemyTr2, Transform _enemyTr3, Transform _enemyTr4, Transform _playerTr, Transform _playerTr2, Transform _playerTr3, Transform _playerTr4)
    {
        if (isPlayable == true)
        {
            if (unitItemsList[usedAbilityIndex].ItemAbility.IsTargetingEnemies)
            {
                UseItemOn(combatManager, UnitItemsList, usedAbilityIndex, targetIndex, _enemyTr, _enemyTr2, _enemyTr3, _enemyTr4);
            }
            else
            {
                UseItemOn(combatManager, UnitItemsList, usedAbilityIndex, targetIndex, _playerTr, _playerTr2, _playerTr3, _playerTr4);
            }
        }
    }

    public abstract void UseAbilityOnEnemies(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4);
    public abstract void UseAbilityOnAllies(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4);

    public abstract void UseItemOn(CombatManager combatManager, List<ItemSO> itemsList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4);
}
