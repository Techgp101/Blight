using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
//using UnityEditor.UI;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;
using Unity.VisualScripting;

public class CombatManager : MonoBehaviour
{
    #region Variables
    [SerializeField] private int maxEnemyUnits;
    [SerializeField] private int maxPlayerUnits;
    [SerializeField] private int aliveUnits;
    [SerializeField] private int currentZone;


    [SerializeField] private EnemyUnit[] enemyUnits = new EnemyUnit[4];
    [SerializeField] private PlayableUnit[] playableUnits = new PlayableUnit[4];


    [SerializeField] List<EnemyUnitSO> enemiesList;
    [SerializeField] List<PlayableUnitSO> charactersList;
    [SerializeField] List<PlayableUnitSO> permaCharactersList;

    [SerializeField] EnemyUnitSO rebirthUnit;
    [SerializeField] EnemyUnitSO rebirthBossUnit;
    [SerializeField] EnemyUnitSO forcedCorruptedGhoul;
    [SerializeField] EnemyUnitSO forcedCorruptedWolf;

    [SerializeField] List<Unit> unitsList = new List<Unit>();

    [SerializeField] List<Unit> aliveUnitsList = new List<Unit>();

    [SerializeField] List<ItemSO> itemsList = new List<ItemSO>();

    [SerializeField] Transform enemyTr, enemyTr2, enemyTr3, enemyTr4;
    [SerializeField] Transform playerTr, playerTr2, playerTr3, playerTr4;

    [SerializeField] private int unitsListIndex = 0;

    [SerializeField] private int usedAbilityIndex = 0, targetIndex = 0;
    [SerializeField] private bool usingPlayerMenu1 = false, usingPlayerMenu2 = false, selectingTarget = false, usingItems = false;
    [SerializeField] private bool selectingAbTgSingleEnemies = false, selectingAbTgAreaEnemies = false, selectingAbTgSingleAllies = false, selectingAbTgAreaAllies = false;

    [SerializeField] private bool hasAttackedTwice = false;

    [SerializeField] private bool combatEnded = false, gameOver = false;

    [SerializeField] private TMP_Text eventText;

    [SerializeField] private TMP_Text abDescriptionText, abDamageText, abChargeNumberText;

    [SerializeField] private GameObject menuPanel1, menuPanel2, menuPanel3, gameOverPanel, experiencePanel, eventTextPanel, TurnOrderBarPanel;
    [SerializeField] private Image menuArrow1, menuArrow2;

    [SerializeField] private CharacterHUD[] chHUDs = new CharacterHUD[4];
    [SerializeField] private CharacterEXPHUD[] chEXPHUDs = new CharacterEXPHUD[4];
    [SerializeField] private TMP_Text expGainedText;

    [SerializeField] private Image[] characterChargeBarIcons = new Image[4];
    [SerializeField] private Image[] overchargedHudIcons = new Image[4];

    [SerializeField] private RectTransform[] menuPanel1Buttons = new RectTransform[5];
    [SerializeField] private RectTransform[] menuPanel2Buttons = new RectTransform[10];
    [SerializeField] private Image[] enemiesArrowsArray = new Image[4];
    [SerializeField] private Image[] alliesArrowsArray = new Image[4];

    [SerializeField] private Image[] arrayHUDicons = new Image[8];

    [Header("DamageNumbersInCharacters")]
    [SerializeField] private TMP_Text[] playersDamageTexts = new TMP_Text[4];
    [SerializeField] private TMP_Text[] enemiesDamageTexts = new TMP_Text[4];

    [SerializeField] private float[] playersDamageNumberToShow= new float[4];
    [SerializeField] private float[] enemiesDamageNumberToShow= new float[4];

    [SerializeField] private Transform centerPositionCharacters;
    [SerializeField] private float moveToCenterDuration = 2f;

    [SerializeField] private SceneTransition sceneTr;

    [SerializeField] private GameObject cameraContainer;
    [SerializeField] private bool cameraOnIdle;
    [SerializeField] private float cameraRotationSpeed;
    [SerializeField] private float cameraRotationLimit;

    [SerializeField] private CameraShake shakeCam;
    [Header("Status Icons HUD")]
    [SerializeField] private List<GameObject> statusIcons1 = new List<GameObject>();
    [SerializeField] private List<GameObject> statusIcons2 = new List<GameObject>();
    [SerializeField] private List<GameObject> statusIcons3 = new List<GameObject>();
    [SerializeField] private List<GameObject> statusIcons4 = new List<GameObject>();
    [Header("Scenaries")]

    [SerializeField] Material skyboxCampFire;
    [SerializeField] Material skyboxTown, skyboxMolino, skyboxNive, skyboxCabin, skyboxRedNieve, skyboxCastle;
    [SerializeField] GameObject campfireScenary, townScenary, molinoScenary, nieveScenary, cabinScenary, redNieveScenary, castleScenary;
    [SerializeField] GameObject blueFires, redFires;

    [SerializeField] private DataControllerSO dataCtrlSO;
    [SerializeField] private DataCombatSettings combatSettings;

    [SerializeField] private GameManagerSO gmSO;

    private MyControlls controlls;

    public int MaxEnemyUnits { get => maxEnemyUnits; set => maxEnemyUnits = value; }
    public int MaxPlayerUnits { get => maxPlayerUnits; set => maxPlayerUnits = value; }
#endregion

    void Awake()
    {
        //currentZone = dataCtrlSO.CurrentPlayerZone;
        //if(currentZone == 1)
        //{

        //}
        //else
        //{
        //    currentZone = 2;
        //}

        currentZone = combatSettings.SceneIndex;

        maxEnemyUnits = Random.Range(combatSettings.MinSpawn, combatSettings.MaxSpawn);
        //maxEnemyUnits = 3;
        maxPlayerUnits = 4;

        if(currentZone == 4)
        {
            maxEnemyUnits = 3;
        }

        aliveUnits = maxEnemyUnits + maxPlayerUnits;

        //itemsList = dataCtrlSO.CombatItemsListData;
        setCombatScenary();

        //RenderSettings.skybox = skyboxMat1;

        DeactivateExtraUnits();
        //Hay que desactivar los huds de vida y mana de los personajes tambien
        if(currentZone != 4)
        {
            InitializeEnemies();
        }
        else
        {
            InitializeMolinoEnemies();
        }
        InitializeCharacters();

    }

    private void OnEnable()
    {
        controlls = new MyControlls();
        controlls.GameplayCombat.Enable();

        controlls.GameplayCombat.Action.started += Action_started;
        controlls.GameplayCombat.MenuBack.started += MenuBack_started;
        controlls.GameplayCombat.MoveDown.started += MoveDown_started;
        controlls.GameplayCombat.MoveUp.started += MoveUp_started;
        controlls.GameplayCombat.InfoButton.started += InfoButton_started;
        controlls.GameplayCombat.InfoButton.canceled += InfoButton_canceled;
    }


    private void Action_started(InputAction.CallbackContext ctx)
    {
        if(usingPlayerMenu1)
        {
            StartCoroutine(PressSpace1());
        }
        if (usingPlayerMenu2)
        {
            if(!usingItems)
            {
                if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].ManaCost <= unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana)
                {
                    StartCoroutine(PressSpace2());
                }
                else
                {
                    //sonido bruh de te falta mana
                }
            }
            else // Usando items
            {
                StartCoroutine(PressSpace2());
            }
        }
        if (selectingTarget)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            selectingTarget = false;
            BasicAttack();
        }
        if (selectingAbTgSingleEnemies)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            selectingAbTgSingleEnemies = false;
            if(!usingItems)
            {
                //UseAbility();
                StartCoroutine(UseAbility());
            }
            else
            {
                UseItem();
            }
        }
        if (selectingAbTgAreaEnemies)
        {
            for (int i = 0; i < maxEnemyUnits; i++)
            {
                enemiesArrowsArray[i].gameObject.SetActive(false);
            }
            selectingAbTgAreaEnemies = false;
            if(!usingItems)
            {
                //UseAbility();
                StartCoroutine(UseAbility());
            }
            else
            {
                UseItem();
            }
        }
        if (selectingAbTgSingleAllies)
        {
            alliesArrowsArray[targetIndex].gameObject.SetActive(false);
            selectingAbTgSingleAllies = false;
            if(!usingItems)
            {
                //UseAbility();
                StartCoroutine(UseAbility());
            }
            else
            {
                UseItem();
            }
        }
        if (selectingAbTgAreaAllies)
        {
            for (int i = 0; i < maxPlayerUnits; i++)
            {
                alliesArrowsArray[i].gameObject.SetActive(false);
            }
            selectingAbTgAreaAllies = false;
            if(!usingItems)
            {
                //UseAbility();
                StartCoroutine(UseAbility());
            }
            else
            {
                UseItem();
            }
        }
        if (combatEnded)
        {
            
            StartCoroutine(ReturnToPrevScene());
        }
        if(gameOver)
        {
            PressSpaceGameOver();
        }
    }
    private void MenuBack_started(InputAction.CallbackContext ctx)
    {
        usedAbilityIndex = 0;
        if (usingPlayerMenu2)
        {
            usingPlayerMenu1 = true;
            usingPlayerMenu2 = false;
            menuPanel2.SetActive(false);
        }
        if (selectingTarget)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            usingPlayerMenu1 = true;
            selectingTarget = false;
        }
        if (selectingAbTgSingleEnemies)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            menuPanel1.SetActive(true);
            usingPlayerMenu2 = true;
            selectingAbTgSingleEnemies = false;
        }
        if (selectingAbTgAreaEnemies)
        {
            for (int i = 0; i < enemiesArrowsArray.Length; i++)
            {
                enemiesArrowsArray[i].gameObject.SetActive(false);
            }
            menuPanel1.SetActive(true);
            usingPlayerMenu2 = true;
            selectingAbTgAreaEnemies = false;
        }
        if (selectingAbTgSingleAllies)
        {
            alliesArrowsArray[targetIndex].gameObject.SetActive(false);
            menuPanel1.SetActive(true);
            usingPlayerMenu2 = true;
            selectingAbTgSingleAllies = false;
        }
        if (selectingAbTgAreaAllies)
        {
            for (int i = 0; i < alliesArrowsArray.Length; i++)
            {
                alliesArrowsArray[i].gameObject.SetActive(false);
            }
            menuPanel1.SetActive(true);
            usingPlayerMenu2 = true;
            selectingAbTgAreaAllies = false;
        }
    }
    private void MoveDown_started(InputAction.CallbackContext ctx)
    {
        if(usingPlayerMenu1)
        {
            MoveSelectionArrowDown(menuPanel1Buttons, menuArrow1, menuPanel1Buttons.Length);
        }
        if (usingPlayerMenu2)
        {
            if(!usingItems)
            { 
                MoveSelectionArrowDown(menuPanel2Buttons, menuArrow2, unitsList[unitsListIndex].AbilitiesList.Count);
            }
            else
            {
                MoveSelectionArrowDown(menuPanel2Buttons, menuArrow2, itemsList.Count);
            }
            //SetAbilityDescription();
        }
        if (selectingTarget)
        {
            OnPressAttackButtonDown();
        }
        if (selectingAbTgSingleEnemies)
        {
            UseSingleTargetAbilityOnEnemiesDown();
        }
        if (selectingAbTgSingleAllies)
        {
            UseSingleTargetAbilityOnAlliesDown();
        }
    }
    private void MoveUp_started(InputAction.CallbackContext ctx)
    {
        if(usingPlayerMenu1)
        {
            MoveSelectionArrowUp(menuPanel1Buttons, menuArrow1, menuPanel1Buttons.Length);
        }
        if(usingPlayerMenu2)
        {
            if(!usingItems)
            {
                MoveSelectionArrowUp(menuPanel2Buttons, menuArrow2, unitsList[unitsListIndex].AbilitiesList.Count);
            }
            else
            {
                MoveSelectionArrowUp(menuPanel2Buttons, menuArrow2, itemsList.Count);
            }
            //SetAbilityDescription();
        }
        if(selectingTarget)
        {
            OnPressAttackButtonUp();
        }
        if (selectingAbTgSingleEnemies)
        {
            UseSingleTargetAbilityOnEnemiesUp();
        }
        if (selectingAbTgSingleAllies)
        {
            UseSingleTargetAbilityOnAlliesUp();
        }

     }
    private void InfoButton_started(InputAction.CallbackContext ctx)
    {
        if(usingPlayerMenu2)
        {
            menuPanel3.SetActive(true);
            //SetAbilityDescription();
        }
    }
    private void InfoButton_canceled(InputAction.CallbackContext ctx)
    {
        if (usingPlayerMenu2)
        {
            menuPanel3.SetActive(false);
        }
    }

    void Start()
    {
        //enable las imagenes
        EnableUnitsTurnsIcons();
        StartCoroutine(SetUpCombat());
        cameraOnIdle = true;
    }

    // Update is called once per frame
    void Update()
    {

        if(usingPlayerMenu1)
        {
            menuPanel1.SetActive(true);
            MoveSelectionArrow(menuPanel1Buttons, menuArrow1, menuPanel1Buttons.Length); 
        }
        if(usingPlayerMenu2)
        {
            menuPanel2.SetActive(true);
            if(!usingItems)
            {
                MoveSelectionArrow(menuPanel2Buttons, menuArrow2, unitsList[unitsListIndex].AbilitiesList.Count);
                SetAbilitiesButtons();
                SetAbilityDescription();
            }
            else
            {
                MoveSelectionArrow(menuPanel2Buttons, menuArrow2, itemsList.Count);
                SetItemsButtons();
                SetItemsDrescription();
            }
        }
        if(!usingPlayerMenu2)
        {
            menuPanel3.SetActive(false);
        }
        if (selectingTarget)
        {
            menuPanel1.SetActive(false);
            OnPressAttackButton();
        }
        if(selectingAbTgSingleEnemies)
        {
            menuPanel1.SetActive(false);
            menuPanel2.SetActive(false);
            UseSingleTargetAbilityOnEnemies();
        }
        if(selectingAbTgAreaEnemies)
        {
            menuPanel1.SetActive(false);
            menuPanel2.SetActive(false);
            UseAreaTargetAbilityOnEnemies();
        }
        if(selectingAbTgSingleAllies)
        {
            menuPanel1.SetActive(false);
            menuPanel2.SetActive(false);
            UseSingleTargetAbilityOnAllies();
        }
        if(selectingAbTgAreaAllies)
        {
            menuPanel1.SetActive(false);
            menuPanel2.SetActive(false);
            UseAreaTargetAbilityOnAllies();
        }

        CameraIdleMovement();

    }

    #region Functions
    void DeactivateExtraUnits()
    {
        if(maxEnemyUnits < 4)
        {
            enemyTr4.gameObject.SetActive(false);

            if(maxEnemyUnits < 3)
            {
                enemyTr3.gameObject.SetActive(false);
                if(maxEnemyUnits < 2)
                {
                    enemyTr2.gameObject.SetActive(false);
                }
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

            enemyUnits[i].GetComponent<SpriteRenderer>().sprite = enemiesList[unitIndex].Sprite;
            enemyUnits[i].GetComponent<SpriteRenderer>().material = enemiesList[unitIndex].Material;

            enemyUnits[i].UnitIcon = enemiesList[unitIndex].HudIcon;

            enemyUnits[i].AnimOverrideController = enemiesList[unitIndex].AnimOvController;

            enemyUnits[i].Ability1AnimationTimer = enemiesList[unitIndex].TimerAnim1;
            enemyUnits[i].Ability2AnimationTimer = enemiesList[unitIndex].TimerAnim2;

            enemyUnits[i].ScaleFact = enemiesList[unitIndex].ScaleFactor;
            enemyUnits[i].Reposition = enemiesList[unitIndex].Reposicionamiento;

            enemyUnits[i].MyIndex = i;

            if (enemyUnits[i].UnitName == "Skull Witch")
            {
                enemyUnits[i].StatusList.Add(StatusAbilitySO.StatusType.REBIRTH);
            }
            if (enemyUnits[i].UnitName == "Corrupted Monstrosity")
            {
                enemyUnits[i].StatusList.Add(StatusAbilitySO.StatusType.REBIRTHBOSS);
            }
        }
    }

    void InitializeMolinoEnemies()
    {
        //int unitIndex = 0;
        for (int i = 0; i < maxEnemyUnits; i++)
        {
            if(i == 0 || i == 2)
            {
                enemyUnits[i].UnitName = forcedCorruptedGhoul.UnitName;

                enemyUnits[i].CurrentHP = forcedCorruptedGhoul.BaseHealth;
                enemyUnits[i].MaxHP = forcedCorruptedGhoul.BaseHealth;

                enemyUnits[i].InitialAttack = forcedCorruptedGhoul.BaseAttack;
                enemyUnits[i].CurrentAttack = forcedCorruptedGhoul.BaseAttack;

                enemyUnits[i].InitialMagicPower = forcedCorruptedGhoul.BaseMagicPower;
                enemyUnits[i].CurrentMagicPower = forcedCorruptedGhoul.BaseMagicPower;

                enemyUnits[i].InitialDefense = forcedCorruptedGhoul.BaseDefense;
                enemyUnits[i].CurrentDefense = forcedCorruptedGhoul.BaseDefense;

                enemyUnits[i].InitialMagicDefense = forcedCorruptedGhoul.BaseMagicDefense;
                enemyUnits[i].CurrentMagicDefense = forcedCorruptedGhoul.BaseMagicDefense;

                enemyUnits[i].InitialSpeed = forcedCorruptedGhoul.BaseSpeed;
                enemyUnits[i].CurrentSpeed = forcedCorruptedGhoul.BaseSpeed;

                enemyUnits[i].IsPlayable = false;

                enemyUnits[i].GivenExp = forcedCorruptedGhoul.GivenEXP;

                enemyUnits[i].AbilitiesList = forcedCorruptedGhoul.AbilitiesList;

                enemyUnits[i].GetComponent<SpriteRenderer>().sprite = forcedCorruptedGhoul.Sprite;
                enemyUnits[i].GetComponent<SpriteRenderer>().material = forcedCorruptedGhoul.Material;

                enemyUnits[i].UnitIcon = forcedCorruptedGhoul.HudIcon;

                enemyUnits[i].AnimOverrideController = forcedCorruptedGhoul.AnimOvController;

                enemyUnits[i].Ability1AnimationTimer = forcedCorruptedGhoul.TimerAnim1;
                enemyUnits[i].Ability2AnimationTimer = forcedCorruptedGhoul.TimerAnim2;

                enemyUnits[i].ScaleFact = forcedCorruptedGhoul.ScaleFactor;
                enemyUnits[i].Reposition = forcedCorruptedGhoul.Reposicionamiento;

                enemyUnits[i].MyIndex = i;
            }
            else
            {
                enemyUnits[i].UnitName = forcedCorruptedWolf.UnitName;

                enemyUnits[i].CurrentHP = forcedCorruptedWolf.BaseHealth;
                enemyUnits[i].MaxHP = forcedCorruptedWolf.BaseHealth;

                enemyUnits[i].InitialAttack = forcedCorruptedWolf.BaseAttack;
                enemyUnits[i].CurrentAttack = forcedCorruptedWolf.BaseAttack;

                enemyUnits[i].InitialMagicPower = forcedCorruptedWolf.BaseMagicPower;
                enemyUnits[i].CurrentMagicPower = forcedCorruptedWolf.BaseMagicPower;

                enemyUnits[i].InitialDefense = forcedCorruptedWolf.BaseDefense;
                enemyUnits[i].CurrentDefense = forcedCorruptedWolf.BaseDefense;

                enemyUnits[i].InitialMagicDefense = forcedCorruptedWolf.BaseMagicDefense;
                enemyUnits[i].CurrentMagicDefense = forcedCorruptedWolf.BaseMagicDefense;

                enemyUnits[i].InitialSpeed = forcedCorruptedWolf.BaseSpeed;
                enemyUnits[i].CurrentSpeed = forcedCorruptedWolf.BaseSpeed;

                enemyUnits[i].IsPlayable = false;

                enemyUnits[i].GivenExp = forcedCorruptedWolf.GivenEXP;

                enemyUnits[i].AbilitiesList = forcedCorruptedWolf.AbilitiesList;

                enemyUnits[i].GetComponent<SpriteRenderer>().sprite = forcedCorruptedWolf.Sprite;
                enemyUnits[i].GetComponent<SpriteRenderer>().material = forcedCorruptedWolf.Material;

                enemyUnits[i].UnitIcon = forcedCorruptedWolf.HudIcon;

                enemyUnits[i].AnimOverrideController = forcedCorruptedWolf.AnimOvController;

                enemyUnits[i].Ability1AnimationTimer = forcedCorruptedWolf.TimerAnim1;
                enemyUnits[i].Ability2AnimationTimer = forcedCorruptedWolf.TimerAnim2;

                enemyUnits[i].ScaleFact = forcedCorruptedWolf.ScaleFactor;
                enemyUnits[i].Reposition = forcedCorruptedWolf.Reposicionamiento;

                enemyUnits[i].MyIndex = i;
            }

            if (enemyUnits[i].UnitName == "Skull Witch")
            {
                enemyUnits[i].StatusList.Add(StatusAbilitySO.StatusType.REBIRTH);
            }
            if (enemyUnits[i].UnitName == "Corrupted Monstrosity")
            {
                enemyUnits[i].StatusList.Add(StatusAbilitySO.StatusType.REBIRTHBOSS);
            }
        }
    }

    void InitializeCharacters()
    {
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            playableUnits[i].UnitName = charactersList[i].UnitName;

            playableUnits[i].CurrentHP = charactersList[i].BaseHealth;
            playableUnits[i].MaxHP = permaCharactersList[i].BaseHealth;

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
            playableUnits[i].InitialUnitMana = permaCharactersList[i].Mana;

            playableUnits[i].UnitLevel = charactersList[i].CharacterLevel;

            playableUnits[i].CurrentUnitEXP = charactersList[i].CurrentEXP;
            playableUnits[i].LvlUpUnitEXP = charactersList[i].LevelUpEXP;

            playableUnits[i].ChargeAmount = 0;
            playableUnits[i].ChgeState = PlayableUnit.ChargeState.LOW;

            playableUnits[i].GetComponent<SpriteRenderer>().sprite = charactersList[i].Sprite;
            playableUnits[i].GetComponent<SpriteRenderer>().material = charactersList[i].Material;

            playableUnits[i].UnitIcon = charactersList[i].HudIcon;

            //enemyUnits[i].AnimOverrideController = enemiesList[unitIndex].AnimOvController;

            playableUnits[i].AnimOverrideController = charactersList[i].AnimOvController;

            playableUnits[i].Ability1AnimationTimer = charactersList[i].TimerAnim1;
            playableUnits[i].Ability2AnimationTimer = charactersList[i].TimerAnim2;

            playableUnits[i].ScaleFact = charactersList[i].ScaleFactor;
            playableUnits[i].Reposition = charactersList[i].Reposicionamiento;

            playableUnits[i].InitialAgroValue = charactersList[i].AggroValue;
            playableUnits[i].CurrentAgroValue = charactersList[i].AggroValue;

            playableUnits[i].MyIndex = i;
        }

        // ES BASTANTE POSIBLE QUE ESTO NO HAGA FALTA CUANDO LA CARGA ENTRE ESCENAS Y SECUENCIACION FUNCIONE BIEN
        //for(int i = 0; i < itemsList.Count; i++)
        //{
        //    if (itemsList[i].ItemAmount <= 0)
        //    {
        //        itemsList.Remove(itemsList[i]);
        //    }
        //}

        UpdateItemsListOnUnits();
    }

    void InitializeScaleAndPosition()
    {
        for (int i = 0; i < maxPlayerUnits; i++)
        {
            if (playableUnits[i].ScaleFact != 0)
            {
                playableUnits[i].transform.localScale *= playableUnits[i].ScaleFact;
            }
            playableUnits[i].transform.position += playableUnits[i].Reposition;

            playableUnits[i].InitializeOgPostiion();

            alliesArrowsArray[i].rectTransform.localScale /= playableUnits[i].ScaleFact;
            alliesArrowsArray[i].rectTransform.position -= playableUnits[i].Reposition;
        }
        for(int i = 0; i < maxEnemyUnits; i++)
        {
            if (enemyUnits[i].ScaleFact != 0)
            { 
                enemyUnits[i].transform.localScale *= enemyUnits[i].ScaleFact;
            }
            enemyUnits[i].transform.position += enemyUnits[i].Reposition;

            enemyUnits[i].InitializeOgPostiion();
        }
        //for(int i = 0; i < unitsList.Count - 1; i++)
        //{
        //    if (unitsList[i].ScaleFact != 0)
        //    {
        //        unitsList[i].transform.localScale *= unitsList[i].ScaleFact;
        //    }
        //    unitsList[i].transform.position += unitsList[i].Reposition;
        //}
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
        EnableUnitsTurnsIcons();

        for (int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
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

        //AQUI WOWERS
        SetAliveUnits();
        FillAliveUnitsList();
        UpdateUnitsTunsIcons();
    }

    void EnableUnitsTurnsIcons()
    {
        for (int i = 0; i < 8; i++)
        {
            //arrayHUDicons[i].enabled = true;
            arrayHUDicons[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < aliveUnits; i++) // int de UnitsVivas
        {
            //arrayHUDicons[i].enabled = true;
            arrayHUDicons[i].gameObject.SetActive(true);
        }
    }

    void UpdateUnitsTunsIcons()
    {
        for (int i = 0; i < aliveUnits; i++)
        {
            arrayHUDicons[i].sprite = aliveUnitsList[i].UnitIcon;
        }
    }

    void SetCharactersHUDs()
    {
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            chHUDs[i].SetCharacterHUD(playableUnits[i]);
        }       
    }

    void NextInLine()
    {
        if (unitsList[unitsListIndex].CurrentHP <= 0)
        {
            OnActionEnded();
        }
        else
        {
            usedAbilityIndex = 0;
            bool skipTurn = false;

            // COMPROBACIÓN OVERCHARGED

            for(int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
            {
                if(unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.OVERCHARGED)
                {
                    Debug.Log("Estas sobrecargado, no puedes actuar");
                    skipTurn = true;
                    unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.OVERCHARGED);
                    unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount = 0;
                    unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChgeState = PlayableUnit.ChargeState.LOW;
                }
            }
            if(!skipTurn)
            {
                if (unitsList[unitsListIndex].IsPlayable)
                {
                    StartCoroutine(CharacterGoToCenter());
                    ResetAbilitiesButtons();
                    usingPlayerMenu1 = true;
                    usingPlayerMenu2 = false;
                    eventText.text = unitsList[unitsListIndex].UnitName + "'s Turn";
                }
                else
                {
                    StartCoroutine(EnemyUnitTurn());
                }
            }
            else
            {
                OnActionEnded();
            }
        }      
    }

    int CheckIsOneSideDead()
    {
        int aux = 0;
        int eneD = 0, plaD = 0;
        // 0 = todos vivos, 1 = players dead, 2 = enemigos dead
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            if (playableUnits[i].CurrentHP <= 0)
            {
                //playableUnits[i].CurrentHP = 0;
                plaD++;
            }
        }
        if(plaD >= maxPlayerUnits)
        {
            aux = 1;
        }
        for(int i = 0; i < maxEnemyUnits; i++)
        {
            if(enemyUnits[i].CurrentHP <= 0)
            {
                eneD++;
                //enemyUnits[i].gameObject.SetActive(false);
            }
        }
        if(eneD >= maxEnemyUnits)
        {
            aux = 2;
        }
        return aux; 
    }

    void OnActionEnded()
    {
        // AQUI COMPROBAR LOS ESTADOS DE DESPUES DE TU TURNO
        #region
        // COMPROBACION ESTADO POISONED
        for (int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.POISONED)
            {
                unitsList[unitsListIndex].CurrentHP = unitsList[unitsListIndex].CurrentHP - (unitsList[unitsListIndex].CurrentHP * 6 / 100);
                unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.POISONED);
                i = unitsList[unitsListIndex].StatusList.Count;
            }
        }

        //COMPROBACION ESTADO MATA_TAX Y MANA_FLOW
        for(int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.MATA_TAX)
            {
                unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.MATA_TAX);
                i = unitsList[unitsListIndex].StatusList.Count;
            }
        }
        for (int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.MANA_FLOW)
            {
                unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.MANA_FLOW);
                i = unitsList[unitsListIndex].StatusList.Count;
            }
        }

        //COMPROBACIÓN HOT Y MOT
        for(int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.HOT)
            {
                int auxHP = unitsList[unitsListIndex].MaxHP * 6 / 100;
                unitsList[unitsListIndex].CurrentHP += auxHP;
                if (unitsList[unitsListIndex].CurrentHP > unitsList[unitsListIndex].MaxHP)
                {
                    unitsList[unitsListIndex].CurrentHP = unitsList[unitsListIndex].MaxHP;
                }
                unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.HOT);
                i = unitsList[unitsListIndex].StatusList.Count;
            }
        }
        for (int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.MOT)
            {
                int auxMana = unitsList[unitsListIndex].GetComponent<PlayableUnit>().InitialUnitMana * 6 / 100;
                unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana += auxMana;
                if(unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana > unitsList[unitsListIndex].GetComponent<PlayableUnit>().InitialUnitMana)
                {
                    unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana = unitsList[unitsListIndex].GetComponent<PlayableUnit>().InitialUnitMana;
                }
                unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.MOT);
                i = unitsList[unitsListIndex].StatusList.Count;
            }
        }

        //COMPROBACIÓN EXTRATURN
        bool hasExtraTurn = false;
        for (int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.EXTRATURN)
            {
                hasExtraTurn = true;
                if(!hasAttackedTwice)
                {
                    unitsList[unitsListIndex].StatusList.Remove(StatusAbilitySO.StatusType.EXTRATURN);
                }
                i = unitsList[unitsListIndex].StatusList.Count;
            }
        }

        //COMPROBACIÓN BLEED 
        int bleedPorcetange = 0;
        bool isBleeding = false;
        for (int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++)
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.BLEED)
            {
                bleedPorcetange += 3;
                isBleeding = true;
            }
        }
        if(isBleeding)
        {
            Debug.Log("bled" + bleedPorcetange);
            unitsList[unitsListIndex].CurrentHP = unitsList[unitsListIndex].CurrentHP - (unitsList[unitsListIndex].CurrentHP * bleedPorcetange / 100);
            unitsList[unitsListIndex].StatusList.Add(StatusAbilitySO.StatusType.BLEED);
        }

        #endregion


        //if (unitsList[unitsListIndex].IsPlayable && !hasAttackedTwice)
        //{
        //    StartCoroutine(CharacterReturnFromCenter());
        //}

        SettleStatusIconsInHUD();

        ManageUnitsHps();
        SetAliveUnits();
        SetCharactersHUDs();

        FillAliveUnitsList();
        //
        EnableUnitsTurnsIcons();
        UpdateUnitsTunsIcons();

        UpdateChargeState();
        ManageChargeBarHUD();

        if (CheckIsOneSideDead() == 0) //ningun lado muerto muerto
        {
            if(hasExtraTurn && !hasAttackedTwice)
            {
                hasAttackedTwice = true;
            }
            else
            {
                hasAttackedTwice= false;
                if (unitsList[unitsListIndex].IsPlayable)
                {
                    StartCoroutine(CharacterReturnFromCenter());
                }
                
                unitsListIndex++;
            }
            
            if (unitsListIndex > (maxEnemyUnits + maxPlayerUnits) - 1)
            {
                ////// AQUI SE ACABO LA RONDA /////

                UpdateChargeState();

                ApplyChargeState();

                //ManageChargeBarHUD();

                SetTurnOrder();

                unitsListIndex = 0;
            }
            NextInLine();
        }
        else if (CheckIsOneSideDead() == 1) //players muertos
        {
            GameOverScreen();
        }
        else //enemigos muertos
        {
            GameExperienceScreen();
        }

        //SetCharactersHUDs();
    }

    void MoveSelectionArrow(RectTransform[] arrayButtons, Image menuArrow, int buttonsAvaiable)
    {
        menuArrow.rectTransform.position = arrayButtons[usedAbilityIndex].position + new Vector3 (-190, -5, 0);
    }
    void MoveSelectionArrowDown(RectTransform[] arrayButtons, Image menuArrow, int buttonsAvaiable)
    {
        menuArrow.rectTransform.position = arrayButtons[usedAbilityIndex].position + new Vector3(-190, -5, 0);

        if(buttonsAvaiable > 0)
        {
            usedAbilityIndex++;
            if (usedAbilityIndex > buttonsAvaiable - 1)
            {
                usedAbilityIndex = 0;
            }
        }
    }
    void MoveSelectionArrowUp(RectTransform[] arrayButtons, Image menuArrow, int buttonsAvaiable)
    {
        menuArrow.rectTransform.position = arrayButtons[usedAbilityIndex].position + new Vector3(-150, -5, 0);
        //menuArrow.rectTransform.position.y = arrayButtons[usedAbilityIndex].position.y ;

        if(buttonsAvaiable > 0)
        {
            usedAbilityIndex--;
            if (usedAbilityIndex < 0)
            {
                usedAbilityIndex = buttonsAvaiable - 1;
            }
        }
    }

    void OnPressAttackButton()
    {
        enemiesArrowsArray[targetIndex].gameObject.SetActive(true);
        if (enemyUnits[targetIndex].CurrentHP <= 0)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            targetIndex++;
            if (targetIndex > maxEnemyUnits - 1)
            {
                targetIndex = 0;
            }
        }
    }
    void OnPressAttackButtonDown()
    {
        enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
        targetIndex--;
        if (targetIndex < 0)
        {
            targetIndex = maxEnemyUnits - 1;
        }
        if (enemyUnits[targetIndex].CurrentHP <= 0)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            targetIndex--;
        }
        if (targetIndex < 0)
        {
            targetIndex = maxEnemyUnits - 1;
        }
    }
    void OnPressAttackButtonUp()
    {
        enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
        targetIndex++;
        if (targetIndex > maxEnemyUnits - 1)
        {
            targetIndex = 0;
        }
        if (enemyUnits[targetIndex].CurrentHP <= 0)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            targetIndex++;
        }
        if (targetIndex > maxEnemyUnits - 1)
        {
            targetIndex = 0;
        }
    }

    void UseSingleTargetAbilityOnEnemies()
    {
        enemiesArrowsArray[targetIndex].gameObject.SetActive(true);
        if (enemyUnits[targetIndex].CurrentHP <= 0)
        {
            enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
            targetIndex++;
            if (targetIndex > maxEnemyUnits - 1)
            {
                targetIndex = 0;
            }
        }
    }
    void UseSingleTargetAbilityOnEnemiesDown()
    {
         enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
         targetIndex--;
         if (targetIndex < 0)
         {
             targetIndex = maxEnemyUnits - 1;
         }
         if (enemyUnits[targetIndex].CurrentHP <= 0)
         {
             enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
             targetIndex--;
         }
         if (targetIndex < 0)
         {
             targetIndex = maxEnemyUnits - 1;
         }
    }
    void UseSingleTargetAbilityOnEnemiesUp()
    {
         enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
         targetIndex++;
         if (targetIndex > maxEnemyUnits - 1)
         {
             targetIndex = 0;
         }
         if (enemyUnits[targetIndex].CurrentHP <= 0)
         {
             enemiesArrowsArray[targetIndex].gameObject.SetActive(false);
             targetIndex++;
         }
         if (targetIndex > maxEnemyUnits - 1)
         {
             targetIndex = 0;
         }
    }


    void UseAreaTargetAbilityOnEnemies()
    {
        for(int i = 0; i < maxEnemyUnits; i++)
        {
            if (enemyUnits[i].CurrentHP > 0)
            {
                enemiesArrowsArray[i].gameObject.SetActive(true);
            }            
        }
    }


    void UseSingleTargetAbilityOnAllies()
    {
        alliesArrowsArray[targetIndex].gameObject.SetActive(true);
        //if (playableUnits[targetIndex].CurrentHP <= 0)
        //{
        //    alliesArrowsArray[targetIndex].gameObject.SetActive(false);
        //    targetIndex++;
        //    if (targetIndex > maxPlayerUnits - 1)
        //    {
        //        targetIndex = 0;
        //    }
        //}
    }
    void UseSingleTargetAbilityOnAlliesDown()
    {
        alliesArrowsArray[targetIndex].gameObject.SetActive(false);
        targetIndex--;
        if (targetIndex < 0)
        {
            targetIndex = maxPlayerUnits - 1;
        }
        //if (playableUnits[targetIndex].CurrentHP <= 0)
        //{
        //    alliesArrowsArray[targetIndex].gameObject.SetActive(false);
        //    targetIndex--;
        //}
        if (targetIndex < 0)
        {
            targetIndex = maxPlayerUnits - 1;
        }
        
    }
    void UseSingleTargetAbilityOnAlliesUp()
    {
        alliesArrowsArray[targetIndex].gameObject.SetActive(false);
        targetIndex++;
        if (targetIndex > maxPlayerUnits - 1)
        {
            targetIndex = 0;
        }
        //if (playableUnits[targetIndex].CurrentHP <= 0)
        //{
        //    alliesArrowsArray[targetIndex].gameObject.SetActive(false);
        //    targetIndex++;
        //}
        if (targetIndex > maxPlayerUnits - 1)
        {
            targetIndex = 0;
        }
    }


    void UseAreaTargetAbilityOnAllies()
    {
        for (int i = 0; i < maxPlayerUnits; i++)
        {
            //if (playableUnits[i].CurrentHP > 0)
            //{
                alliesArrowsArray[i].gameObject.SetActive(true);
            //}
        }
    }


    void BasicAttack()
    {
        //targets[i].GetComponent<Unit>().CurrentHP -=  caster.CurrentAttack);
        enemyUnits[targetIndex].CurrentHP -= unitsList[unitsListIndex].CurrentAttack;

        unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount -= 18;
        if(unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount < 0)
        {
            unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount = 0;
        }

        eventText.text = unitsList[unitsListIndex].UnitName + " used his basic attack";

        StartCoroutine(PlayerUnitTurn());
    }

    IEnumerator UseAbility()
    {
        float actionTextTime = 1f;
        eventText.text = unitsList[unitsListIndex].UnitName + " used " + unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].AbilityName;

        yield return new WaitForSeconds(actionTextTime);

        // VFX DE LA HABILIDAD
        if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
        {
            if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].AreaBUT)
            {
                StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(unitsList[unitsListIndex].transform.position));
            }
            else
            {
                if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
                {
                    for(int i = 0; i < maxEnemyUnits; i++)
                    {
                        if (enemyUnits[i].CurrentHP >  0)
                        {
                            StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(enemyUnits[i].transform.position));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < maxPlayerUnits; i++)
                    {
                        if (playableUnits[i].CurrentHP > 0)
                        {
                            StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(playableUnits[i].transform.position));
                        }
                    }
                }
            }
        }
        else
        {
            if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(enemyUnits[targetIndex].transform.position));
            }
            else
            {
                StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(playableUnits[targetIndex].transform.position));
            }
        }

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].Animtrigger == AbilitySO.AnimationTrigger.ABILITY_1)
        {
            unitsList[unitsListIndex].TriggerAbility1Animation();
            yield return new WaitForSeconds(unitsList[unitsListIndex].Ability1AnimationTimer);
        }
        else if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].Animtrigger == AbilitySO.AnimationTrigger.ABILITY_2)
        {
            unitsList[unitsListIndex].TriggerAbility2Animation();
            yield return new WaitForSeconds(unitsList[usedAbilityIndex].Ability2AnimationTimer);
        }

        if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].abilityType == AbilitySO.AbilityType.OFFENSIVE)
        {
            StartCoroutine(shakeCam.ShakeCamera());
        }

        // AQUI SE RECIBE EL HIT

        float[] auxHPArray2 = new float[4];

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            for(int i = 0; i < maxEnemyUnits; i++)
            {
                auxHPArray2[i] = enemyUnits[i].CurrentHP;
            }
        }
        else
        {
            for (int i = 0; i < maxPlayerUnits; i++)
            {
                auxHPArray2[i] = playableUnits[i].CurrentHP;
            }
        }

        unitsList[unitsListIndex].OnAction(ref usedAbilityIndex, targetIndex, enemyTr, enemyTr2, enemyTr3, enemyTr4, playerTr, playerTr2, playerTr3, playerTr4);

        yield return new WaitForEndOfFrame();

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            for(int i = 0; i < maxEnemyUnits; i++)
            {
                auxHPArray2[i] = auxHPArray2[i] - enemyUnits[i].CurrentHP;
                auxHPArray2[i] = Mathf.Abs(auxHPArray2[i]);
                enemiesDamageTexts[i].text = "" + auxHPArray2[i];
            }
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].ShowDamageNumbers)
            {
                StartCoroutine(ShowDamageNumbersPlayers());
            }
        }
        else
        {
            for (int i = 0; i < maxPlayerUnits; i++)
            {
                auxHPArray2[i] = auxHPArray2[i] - playableUnits[i].CurrentHP;
                auxHPArray2[i] = Mathf.Abs(auxHPArray2[i]);
                playersDamageTexts[i].text = "" + auxHPArray2[i];
            }
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].ShowDamageNumbers)
            {
                StartCoroutine(ShowDamageNumbersPlayers());
            }
        }


            StartCoroutine(PlayerUnitTurn());
    }

    void UseItem()
    {
        unitsList[unitsListIndex].OnActionItem(ref usedAbilityIndex, targetIndex, enemyTr, enemyTr2, enemyTr3, enemyTr4, playerTr, playerTr2, playerTr3, playerTr4);

        //AQUI HAY QUE BAJAR EN UNO EL ITEM NUMBER

        eventText.text = unitsList[unitsListIndex].UnitName + " used " + unitsList[unitsListIndex].UnitItemsList[usedAbilityIndex].ItemAbility.AbilityName;

        //itemsList[usedAbilityIndex].ItemAmount--;
        //if (itemsList[usedAbilityIndex].ItemAmount <= 0)
        //{
        //    itemsList.Remove(itemsList[usedAbilityIndex]);
        //}

        UpdateItemsListOnUnits();

        StartCoroutine(PlayerUnitTurn());
    }

    void SetAbilitiesButtons()
    {
        for(int i = 0; i < menuPanel2Buttons.Length; i++)
        {
            menuPanel2Buttons[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < unitsList[unitsListIndex].AbilitiesList.Count; i++)
        {
            menuPanel2Buttons[i].gameObject.SetActive(true);
            //arrayButtons[0].GetComponentInChildren<TextMeshProUGUI>().text = "pingo";
            //menuPanel2Buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = unitsList[unitsListIndex].AbilitiesList[i].AbilityName;
            TextMeshProUGUI[] arrayTextsButtons = menuPanel2Buttons[i].GetComponentsInChildren<TextMeshProUGUI>();
            arrayTextsButtons[0].text = unitsList[unitsListIndex].AbilitiesList[i].AbilityName;
            arrayTextsButtons[1].text = unitsList[unitsListIndex].AbilitiesList[i].ManaCost.ToString();
        }
    }

    void SetItemsButtons()
    {
        for (int i = 0; i < menuPanel2Buttons.Length; i++)
        {
            menuPanel2Buttons[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < itemsList.Count; i++)
        {
            menuPanel2Buttons[i].gameObject.SetActive(true);
            TextMeshProUGUI[] arrayTextsButtons = menuPanel2Buttons[i].GetComponentsInChildren<TextMeshProUGUI>();
            arrayTextsButtons[0].text = itemsList[i].ItemType1.ToString();
            arrayTextsButtons[1].text = "";
        }
    }

    void SetAbilityDescription()
    {
        abDescriptionText.text = unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].AbilityDescription;
        abDamageText.text = unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].AbilityDataDescription;
        if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].Charges)
        {
            abChargeNumberText.text = "Charge : " + unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].ChargeAmount;
        }
        else
        {
            abChargeNumberText.text = "Charge : 0";
        }
    }
    void SetItemsDrescription()
    {
        abDescriptionText.text = unitsList[unitsListIndex].UnitItemsList[usedAbilityIndex].ItemAbility.AbilityDescription;
        abDamageText.text = unitsList[unitsListIndex].UnitItemsList[usedAbilityIndex].ItemAbility.AbilityDataDescription;
        abChargeNumberText.text = "";
    }

    void UpdateItemsListOnUnits()
    {
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            playableUnits[i].UnitItemsList = itemsList;
        }
    }


    void ResetAbilitiesButtons()
    {
        for(int i = 0; i < menuPanel2Buttons.Length; i++)
        {
            menuPanel2Buttons[i].gameObject.SetActive(false);
        }
    }

    void ManageUnitsHps()
    {
        for (int i = 0; i < maxPlayerUnits; i++)
        {
            if (playableUnits[i].CurrentHP <= 0)
            {
                //restaral int de 
                //aliveUnits--;
                playableUnits[i].CurrentHP = 0;
            }
        }
        for (int i = 0; i < maxEnemyUnits; i++)
        {
            if (enemyUnits[i].CurrentHP <= 0)
            {
                //restar al int de untisvivas uno
                //aliveUnits--;
                bool witchRebirth = false;
                for(int j = 0; j < enemyUnits[i].StatusList.Count; j++)
                {
                    //Debug.Log("Entras");
                    if (enemyUnits[i].StatusList[j] == StatusAbilitySO.StatusType.REBIRTH)
                    {
                        witchRebirth = true;
                        enemyUnits[i].StatusList.Remove(StatusAbilitySO.StatusType.REBIRTH);
                    }
                }

                bool bossRebirth = false;
                for (int j = 0; j < enemyUnits[i].StatusList.Count; j++)
                {
                    //Debug.Log("Entras");
                    if (enemyUnits[i].StatusList[j] == StatusAbilitySO.StatusType.REBIRTHBOSS)
                    {
                        bossRebirth = true;
                        enemyUnits[i].StatusList.Remove(StatusAbilitySO.StatusType.REBIRTHBOSS);
                    }
                }


                if (!witchRebirth && !bossRebirth)
                {
                    enemyUnits[i].gameObject.SetActive(false);
                }
                else
                {
                    if(witchRebirth)
                    {
                        StartCoroutine(WitchRebirth(enemyUnits[i]));
                        //WitchRebirth(enemyUnits[i]);
                    }
                }

                if(!bossRebirth && !witchRebirth)
                {
                    enemyUnits[i].gameObject.SetActive(false);
                }
                else
                {
                    if(bossRebirth)
                    {
                        StartCoroutine(BossRebirth(enemyUnits[i]));
                    }
                }
            }
        }
    }

    IEnumerator WitchRebirth(EnemyUnit enemyUnit)
    {
        enemyUnit.TriggerRebirthAnimation();


        enemyUnit.UnitName = rebirthUnit.UnitName;

        enemyUnit.CurrentHP = rebirthUnit.BaseHealth;
        enemyUnit.MaxHP = rebirthUnit.BaseHealth;

        enemyUnit.AbilitiesList = rebirthUnit.AbilitiesList;

        enemyUnit.InitialAttack = rebirthUnit.BaseAttack;
        enemyUnit.CurrentAttack = rebirthUnit.BaseAttack;

        enemyUnit.InitialDefense= rebirthUnit.BaseDefense;
        enemyUnit.CurrentDefense = rebirthUnit.BaseDefense;

        enemyUnit.InitialMagicPower = rebirthUnit.BaseMagicPower;
        enemyUnit.CurrentMagicPower= rebirthUnit.BaseMagicPower;

        enemyUnit.CurrentMagicDefense= rebirthUnit.BaseMagicDefense;
        enemyUnit.InitialMagicDefense= rebirthUnit.BaseMagicDefense;

        enemyUnit.InitialSpeed = rebirthUnit.BaseSpeed;
        enemyUnit.CurrentSpeed = rebirthUnit.BaseSpeed;

        enemyUnit.IsPlayable = false;

        enemyUnit.GivenExp = rebirthUnit.GivenEXP;


        enemyUnit.GetComponent<SpriteRenderer>().material = rebirthUnit.Material;
        enemyUnit.GetComponent<SpriteRenderer>().sprite = rebirthUnit.Sprite;

        enemyUnit.UnitIcon = rebirthUnit.HudIcon;

        yield return new WaitForSeconds(1.25f);

        enemyUnit.AnimOverrideController = rebirthUnit.AnimOvController;

        enemyUnit.Ability1AnimationTimer = rebirthUnit.TimerAnim1;
        enemyUnit.Ability2AnimationTimer = rebirthUnit.TimerAnim2;

        enemyUnit.transform.localScale /= enemyUnit.ScaleFact;
        enemyUnit.ScaleFact = rebirthUnit.ScaleFactor;
        enemyUnit.transform.localScale *= enemyUnit.ScaleFact;

        enemyUnit.transform.position -= enemyUnit.Reposition;
        enemyUnit.Reposition = rebirthUnit.Reposicionamiento;
        enemyUnit.transform.position += enemyUnit.Reposition;

        //enemyUnit.MyIndex = rebirthUnit.Index

        enemyUnit.GetComponent<Animator>().runtimeAnimatorController = enemyUnit.AnimOverrideController;
    }

    IEnumerator BossRebirth(EnemyUnit enemyUnit)
    {
        enemyUnit.TriggerRebirthAnimation();

        StartCoroutine(TurnOnOffFiresCastle());

        enemyUnit.UnitName = rebirthBossUnit.UnitName;

        enemyUnit.CurrentHP = rebirthBossUnit.BaseHealth;
        enemyUnit.MaxHP = rebirthBossUnit.BaseHealth;

        enemyUnit.AbilitiesList = rebirthBossUnit.AbilitiesList;

        enemyUnit.InitialAttack = rebirthBossUnit.BaseAttack;
        enemyUnit.CurrentAttack = rebirthBossUnit.BaseAttack;

        enemyUnit.InitialDefense = rebirthBossUnit.BaseDefense;
        enemyUnit.CurrentDefense = rebirthBossUnit.BaseDefense;

        enemyUnit.InitialMagicPower = rebirthBossUnit.BaseMagicPower;
        enemyUnit.CurrentMagicPower = rebirthBossUnit.BaseMagicPower;

        enemyUnit.CurrentMagicDefense = rebirthBossUnit.BaseMagicDefense;
        enemyUnit.InitialMagicDefense = rebirthBossUnit.BaseMagicDefense;

        enemyUnit.InitialSpeed = rebirthBossUnit.BaseSpeed;
        enemyUnit.CurrentSpeed = rebirthBossUnit.BaseSpeed;

        enemyUnit.IsPlayable = false;

        enemyUnit.GivenExp = rebirthBossUnit.GivenEXP;


        enemyUnit.GetComponent<SpriteRenderer>().material = rebirthBossUnit.Material;
        enemyUnit.GetComponent<SpriteRenderer>().sprite = rebirthBossUnit.Sprite;

        enemyUnit.UnitIcon = rebirthBossUnit.HudIcon;

        yield return new WaitForSeconds(4f);

        enemyUnit.AnimOverrideController = rebirthBossUnit.AnimOvController;

        enemyUnit.Ability1AnimationTimer = rebirthBossUnit.TimerAnim1;
        enemyUnit.Ability2AnimationTimer = rebirthBossUnit.TimerAnim2;

        enemyUnit.transform.localScale /= enemyUnit.ScaleFact;
        enemyUnit.ScaleFact = rebirthBossUnit.ScaleFactor;
        enemyUnit.transform.localScale *= enemyUnit.ScaleFact;

        enemyUnit.transform.position -= enemyUnit.Reposition;
        enemyUnit.Reposition = rebirthBossUnit.Reposicionamiento;
        enemyUnit.transform.position += enemyUnit.Reposition;

        //enemyUnit.MyIndex = rebirthUnit.Index

        enemyUnit.GetComponent<Animator>().runtimeAnimatorController = enemyUnit.AnimOverrideController;
    }

    void SetAliveUnits()
    {
        aliveUnits = 0;
        for(int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
        {
            if (unitsList[i].CurrentHP > 0)
            {
                aliveUnits++;
            }
        }
    }

    void FillAliveUnitsList()
    {
        int aux = 0;
        for(int i = 0; i < aliveUnitsList.Count; i++)
        {
            aux++;
            //aliveUnitsList.Remove(aliveUnitsList[i]);
        }

        for(int i = 0; i < aux; i++)
        {
            aliveUnitsList.Remove(aliveUnitsList[0]);
        }

        for(int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
        {
            if (unitsList[i].CurrentHP > 0)
            {
                aliveUnitsList.Add(unitsList[i]);
            }
        }
    }

    void UpdateChargeState()
    {
        for (int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
        {
            if (unitsList[i].IsPlayable)
            {
                if (unitsList[i].GetComponent<PlayableUnit>().ChargeAmount < 60)
                {
                    unitsList[i].GetComponent<PlayableUnit>().ChgeState = PlayableUnit.ChargeState.LOW;
                }
                else if (unitsList[i].GetComponent<PlayableUnit>().ChargeAmount >= 60 && unitsList[i].GetComponent<PlayableUnit>().ChargeAmount < 120)
                {
                    unitsList[i].GetComponent<PlayableUnit>().ChgeState = PlayableUnit.ChargeState.MEDIUM;
                }
                else if (unitsList[i].GetComponent<PlayableUnit>().ChargeAmount >= 120 && unitsList[i].GetComponent<PlayableUnit>().ChargeAmount < 180)
                {
                    unitsList[i].GetComponent<PlayableUnit>().ChgeState = PlayableUnit.ChargeState.HIGH;
                }
                else
                {
                    unitsList[i].GetComponent<PlayableUnit>().ChgeState = PlayableUnit.ChargeState.OVERCHARGE;
                }
            }
        }
    }

    void ApplyChargeState()
    {
        for (int i = 0; i < (maxEnemyUnits + maxPlayerUnits); i++)
        {
            if (unitsList[i].IsPlayable)
            {
                if (unitsList[i].GetComponent<PlayableUnit>().ChgeState == PlayableUnit.ChargeState.LOW)
                {
                    unitsList[i].CurrentSpeed = unitsList[i].InitialSpeed;
                }
                else if(unitsList[i].GetComponent<PlayableUnit>().ChgeState == PlayableUnit.ChargeState.MEDIUM)
                {
                    unitsList[i].CurrentSpeed = (int)Mathf.Round(unitsList[i].InitialSpeed * 1.1f);
                }
                else if(unitsList[i].GetComponent<PlayableUnit>().ChgeState == PlayableUnit.ChargeState.HIGH)
                {
                    unitsList[i].CurrentSpeed = (int)Mathf.Round(unitsList[i].InitialSpeed * 1.2f);
                }
                else if(unitsList[i].GetComponent<PlayableUnit>().ChgeState == PlayableUnit.ChargeState.OVERCHARGE)
                {
                    //Cositas
                    unitsList[i].StatusList.Add(StatusAbilitySO.StatusType.OVERCHARGED);
                }
            }
        }
    }

    void CheckIfLevelUp(PlayableUnit unit)
    {
        if (unit.CurrentUnitEXP > unit.LvlUpUnitEXP)
        {
            LevelUpUnit(unit);
        }
    }

    void LevelUpUnit(PlayableUnit unit)
    {
        // CUIDADO CON SUBIR DOS NIVELES EN UN MISMO COMBATE, maybe while para arreglarlo
        int remainingExp = 0;
        remainingExp = unit.CurrentUnitEXP - unit.LvlUpUnitEXP;
        unit.UnitLevel++;
        unit.CurrentUnitEXP = remainingExp;
        // DE AQUÍ PARA ABAJO SUBIT STATS y subir LvlUpUnitExp

    }

    void ManageChargeBarHUD()
    {
        Color32 green = new Color32(203, 255, 191, 255);
        Color32 yellow = new Color32(255, 252, 191, 255);
        Color32 orange = new Color32(255, 220, 191, 255);
        Color32 red = new Color32(255, 191, 194, 255);
        
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            //if (playableUnits[i] == unitsList[unitsListIndex])
            //{
            //    float aux = (playableUnits[i].ChargeAmount * 280 / 200) - 140;
            //    //characterChargeBarIcons[i].rectTransform.Translate(new Vector3(-aux, 0, 0), Space.Self);
            //    characterChargeBarIcons[i].rectTransform.anchoredPosition = new Vector2(characterChargeBarIcons[i].rectTransform.anchoredPosition.x, aux);
            //    //characterChargeBarIcons[i].rectTransform.position = new Vector3(characterChargeBarIcons[i].rectTransform.position.x, aux -140, characterChargeBarIcons[i].rectTransform.position.z);
            //}
            
            if (playableUnits[i].ChgeState == PlayableUnit.ChargeState.LOW)
            {
                overchargedHudIcons[i].color = green;
            }
            else if(playableUnits[i].ChgeState == PlayableUnit.ChargeState.MEDIUM)
            {
                overchargedHudIcons[i].color = yellow;
            }
            else if(playableUnits[i].ChgeState == PlayableUnit.ChargeState.HIGH)
            {
                overchargedHudIcons[i].color = orange;
            }
            else if(playableUnits[i].ChgeState == PlayableUnit.ChargeState.OVERCHARGE)
            {
                overchargedHudIcons[i].color = red;
            }
        }
    }

    IEnumerator CharacterGoToCenter()
    {
        Unit currentUnit = unitsList[unitsListIndex];

        float auxTimer = 0f;
        Vector3 startingPosition = currentUnit.transform.position;
        Vector3 finishPosition = centerPositionCharacters.position;

        finishPosition.y += currentUnit.Reposition.y;

        while(auxTimer < moveToCenterDuration)
        {
            currentUnit.transform.position = Vector3.Lerp(startingPosition, finishPosition, auxTimer / moveToCenterDuration);
            auxTimer += Time.deltaTime;
            yield return null;
        }

        currentUnit.transform.position = finishPosition;
    }

    IEnumerator CharacterReturnFromCenter()
    {
        Unit currentUnit = unitsList[unitsListIndex];

        float auxTimer = 0f;
        Vector3 startingPosition = currentUnit.transform.position;
        Vector3 finishPosition = currentUnit.OgPosition;
        while (auxTimer < moveToCenterDuration)
        {
            currentUnit.transform.position = Vector3.Lerp(startingPosition, finishPosition, auxTimer / moveToCenterDuration);
            auxTimer += Time.deltaTime;
            yield return null;
        }

        currentUnit.transform.position = finishPosition;
    }

    void FleeButton()
    {
        usingPlayerMenu1 = false;
        menuPanel1.SetActive(false);
        StartCoroutine(FleeCoroutine());
    }

    void GameOverScreen()
    {
        gameOverPanel.SetActive(true);
        gameOver = true;
    }

    void PressSpaceGameOver()
    {
        sceneTr.FadeToScene("MainMenuScene");
    }

    void GameExperienceScreen()
    {
        experiencePanel.SetActive(true);    
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            chHUDs[i].gameObject.SetActive(false);
            eventTextPanel.gameObject.SetActive(false);
            TurnOrderBarPanel.gameObject.SetActive(false);
        }
        StartCoroutine(SetExperiencePanel());
    }

    IEnumerator ReturnToPrevScene()
    {
        //get previous scene and send the player
        //Scene auxScene = SceneManager.GetSceneByBuildIndex(currentZone);
        //auxScene.
        //SceneManager.LoadScene(currentZone);
        CarryOnCharacterStats();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        if(currentZone == 1)
        {
            sceneTr.FadeToScene("CampfireScene2");
        }
        else if(currentZone == 3)
        {
            sceneTr.FadeToScene("ForestWorld");
        }
        else if(currentZone == 4)
        {
            sceneTr.FadeToScene("MolinoScene2");
        }
        else if(currentZone == 6)
        {
            sceneTr.FadeToScene("SnowWorld");
        }
        else if(currentZone == 7)
        {
            sceneTr.FadeToScene("SnowWorldRed");
        }
        else if(currentZone == 9)
        {
            sceneTr.FadeToScene("SnowWorldRed_WEIRD");
        }
        else if(currentZone == 10)
        {
            sceneTr.FadeToScene("CastleScene2");
        }
        else
        {
            sceneTr.FadeToScene("SnowWorld");
        }
    }

    void CameraIdleMovement()
    {
        if(cameraOnIdle)
        {
            cameraContainer.transform.eulerAngles += new Vector3(0, 1, 0) * cameraRotationSpeed * Time.deltaTime;
            if(cameraContainer.transform.eulerAngles.y > cameraRotationLimit || cameraContainer.transform.eulerAngles.y < -cameraRotationLimit)
            {
                cameraRotationSpeed *= -1;
            }
        }
    }

    void CarryOnCharacterStats()
    {
        for(int i = 0; i < charactersList.Count; i++)
        {
            //Debug.Log(i + " " + charactersList[i].BaseHealth);
            charactersList[i].BaseHealth = playableUnits[i].CurrentHP;
            charactersList[i].Mana = playableUnits[i].CurrentUnitMana;
            //Debug.Log(i + " " + charactersList[i].BaseHealth);
        }
    }

    void setCombatScenary()
    {
        if (currentZone == 1)
        {
            campfireScenary.SetActive(true);
            RenderSettings.skybox = skyboxCampFire;
        }
        else if (currentZone == 3)
        {
            townScenary.SetActive(true);
            RenderSettings.skybox = skyboxTown;
        }
        else if (currentZone == 4)
        {
            molinoScenary.SetActive(true);
            RenderSettings.skybox = skyboxMolino;
        }
        else if (currentZone == 6)
        {
            nieveScenary.SetActive(true);
            RenderSettings.skybox = skyboxNive;
        }
        else if (currentZone == 7)
        {
            cabinScenary.SetActive(true);
            RenderSettings.skybox = skyboxCabin;
        }
        else if (currentZone == 9)
        {
            redNieveScenary.SetActive(true);
            RenderSettings.skybox = skyboxRedNieve;
        }
        else if (currentZone == 10)
        {
            castleScenary.SetActive(true);
            RenderSettings.skybox = skyboxCastle;
        }
        else
        {
            campfireScenary.SetActive(true);
            RenderSettings.skybox = skyboxCampFire;
        }
    }

    void SettleStatusIconsInHUD()
    {
        //for(int i = 0; i < 1; i++)
        for(int i = 0; i < maxPlayerUnits; i++)
        {
            bool hasExtraTurnn = false, hasPoison = false, hasBleed = false, hasHOT = false, hasMOT = false, hasManaFLOW = false, hasManaTAX = false;
            if(i == 0)
            {
                for(int j = 0; j < playableUnits[i].StatusList.Count; j++)
                {
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.EXTRATURN)
                    {
                        hasExtraTurnn = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.POISONED)
                    {
                        hasPoison = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.BLEED)
                    {
                        hasBleed = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.HOT)
                    {
                        hasHOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MOT)
                    {
                        hasMOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MANA_FLOW)
                    {
                        hasManaFLOW = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MATA_TAX)
                    {
                        hasManaTAX = true;
                    }
                }
                if(hasExtraTurnn)
                {
                    statusIcons1[0].SetActive(true);
                }
                else
                {
                    statusIcons1[0].SetActive(false);
                }
                if (hasPoison)
                {
                    statusIcons1[1].SetActive(true);
                }
                else
                {
                    statusIcons1[1].SetActive(false);
                }
                if (hasBleed)
                {
                    statusIcons1[2].SetActive(true);
                }
                else
                {
                    statusIcons1[2].SetActive(false);
                }
                if (hasHOT)
                {
                    statusIcons1[3].SetActive(true);
                }
                else
                {
                    statusIcons1[3].SetActive(false);
                }
                if (hasMOT)
                {
                    statusIcons1[4].SetActive(true);
                }
                else
                {
                    statusIcons1[4].SetActive(false);
                }
                if (hasManaFLOW)
                {
                    statusIcons1[5].SetActive(true);
                }
                else
                {
                    statusIcons1[5].SetActive(false);
                }
                if (hasManaTAX)
                {
                    statusIcons1[6].SetActive(true);
                }
                else
                {
                    statusIcons1[6].SetActive(false);
                }
            }
            else if(i == 1)
            {
                for (int j = 0; j < playableUnits[i].StatusList.Count; j++)
                {
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.EXTRATURN)
                    {
                        hasExtraTurnn = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.POISONED)
                    {
                        hasPoison = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.BLEED)
                    {
                        hasBleed = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.HOT)
                    {
                        hasHOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MOT)
                    {
                        hasMOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MANA_FLOW)
                    {
                        hasManaFLOW = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MATA_TAX)
                    {
                        hasManaTAX = true;
                    }
                }
                if (hasExtraTurnn)
                {
                    statusIcons2[0].SetActive(true);
                }
                else
                {
                    statusIcons2[0].SetActive(false);
                }
                if (hasPoison)
                {
                    statusIcons2[1].SetActive(true);
                }
                else
                {
                    statusIcons2[1].SetActive(false);
                }
                if (hasBleed)
                {
                    statusIcons2[2].SetActive(true);
                }
                else
                {
                    statusIcons2[2].SetActive(false);
                }
                if (hasHOT)
                {
                    statusIcons2[3].SetActive(true);
                }
                else
                {
                    statusIcons2[3].SetActive(false);
                }
                if (hasMOT)
                {
                    statusIcons2[4].SetActive(true);
                }
                else
                {
                    statusIcons2[4].SetActive(false);
                }
                if (hasManaFLOW)
                {
                    statusIcons2[5].SetActive(true);
                }
                else
                {
                    statusIcons2[5].SetActive(false);
                }
                if (hasManaTAX)
                {
                    statusIcons2[6].SetActive(true);
                }
                else
                {
                    statusIcons2[6].SetActive(false);
                }
            }
            else if (i == 2)
            {
                for (int j = 0; j < playableUnits[i].StatusList.Count; j++)
                {
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.EXTRATURN)
                    {
                        hasExtraTurnn = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.POISONED)
                    {
                        hasPoison = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.BLEED)
                    {
                        hasBleed = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.HOT)
                    {
                        hasHOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MOT)
                    {
                        hasMOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MANA_FLOW)
                    {
                        hasManaFLOW = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MATA_TAX)
                    {
                        hasManaTAX = true;
                    }
                }
                if (hasExtraTurnn)
                {
                    statusIcons3[0].SetActive(true);
                }
                else
                {
                    statusIcons3[0].SetActive(false);
                }
                if (hasPoison)
                {
                    statusIcons3[1].SetActive(true);
                }
                else
                {
                    statusIcons3[1].SetActive(false);
                }
                if (hasBleed)
                {
                    statusIcons3[2].SetActive(true);
                }
                else
                {
                    statusIcons3[2].SetActive(false);
                }
                if (hasHOT)
                {
                    statusIcons3[3].SetActive(true);
                }
                else
                {
                    statusIcons3[3].SetActive(false);
                }
                if (hasMOT)
                {
                    statusIcons3[4].SetActive(true);
                }
                else
                {
                    statusIcons3[4].SetActive(false);
                }
                if (hasManaFLOW)
                {
                    statusIcons3[5].SetActive(true);
                }
                else
                {
                    statusIcons3[5].SetActive(false);
                }
                if (hasManaTAX)
                {
                    statusIcons3[6].SetActive(true);
                }
                else
                {
                    statusIcons3[6].SetActive(false);
                }
            }
            else if (i == 3)
            {
                for (int j = 0; j < playableUnits[i].StatusList.Count; j++)
                {
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.EXTRATURN)
                    {
                        hasExtraTurnn = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.POISONED)
                    {
                        hasPoison = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.BLEED)
                    {
                        hasBleed = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.HOT)
                    {
                        hasHOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MOT)
                    {
                        hasMOT = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MANA_FLOW)
                    {
                        hasManaFLOW = true;
                    }
                    if (playableUnits[i].StatusList[j] == StatusAbilitySO.StatusType.MATA_TAX)
                    {
                        hasManaTAX = true;
                    }
                }
                if (hasExtraTurnn)
                {
                    statusIcons4[0].SetActive(true);
                }
                else
                {
                    statusIcons4[0].SetActive(false);
                }
                if (hasPoison)
                {
                    statusIcons4[1].SetActive(true);
                }
                else
                {
                    statusIcons4[1].SetActive(false);
                }
                if (hasBleed)
                {
                    statusIcons4[2].SetActive(true);
                }
                else
                {
                    statusIcons4[2].SetActive(false);
                }
                if (hasHOT)
                {
                    statusIcons4[3].SetActive(true);
                }
                else
                {
                    statusIcons4[3].SetActive(false);
                }
                if (hasMOT)
                {
                    statusIcons4[4].SetActive(true);
                }
                else
                {
                    statusIcons4[4].SetActive(false);
                }
                if (hasManaFLOW)
                {
                    statusIcons4[5].SetActive(true);
                }
                else
                {
                    statusIcons4[5].SetActive(false);
                }
                if (hasManaTAX)
                {
                    statusIcons4[6].SetActive(true);
                }
                else
                {
                    statusIcons4[6].SetActive(false);
                }
            }
        }
    }

    #endregion 

    #region Coroutines
    IEnumerator SetUpCombat()
    {
        SetCharactersHUDs();
        MixPlayersEnemies();
        yield return new WaitForEndOfFrame();
        InitializeScaleAndPosition();
        SetTurnOrder();

        eventText.text = "Enemies appeared!";

        yield return new WaitForSeconds(3f);

        NextInLine();
    }

    IEnumerator EnemyUnitTurn()
    {
        float actionTextTime = 1f;

        usedAbilityIndex = Random.Range(0, unitsList[unitsListIndex].AbilitiesList.Count);

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            int aux = 0, aux2 = 0;
            targetIndex = 0;

            for (int i = 0; i < playableUnits.Length; i++)
            {
                aux2 = aux2 + playableUnits[i].CurrentAgroValue;
            }

            aux = Random.Range(0, aux2);

            if(aux <= playableUnits[0].CurrentAgroValue)
            {
                targetIndex = 0;
            }
            else if (playableUnits[0].CurrentAgroValue < aux && aux <= playableUnits[0].CurrentAgroValue + playableUnits[1].CurrentAgroValue)
            {
                targetIndex = 1;
            }
            else if(playableUnits[0].CurrentAgroValue + playableUnits[1].CurrentAgroValue < aux &&
                    aux <= playableUnits[0].CurrentAgroValue + playableUnits[1].CurrentAgroValue + playableUnits[2].CurrentAgroValue)
            {
                targetIndex = 2;
            }
            else if(playableUnits[0].CurrentAgroValue + playableUnits[1].CurrentAgroValue + playableUnits[2].CurrentAgroValue < aux &&
                    aux <= playableUnits[0].CurrentAgroValue + playableUnits[1].CurrentAgroValue + playableUnits[2].CurrentAgroValue + playableUnits[3].CurrentAgroValue)
            {
                targetIndex = 3;
            }

            while (playableUnits[targetIndex].CurrentHP <= 0)
            {
                aux = Random.Range(0, aux2);

                if (aux <= playableUnits[0].CurrentAgroValue)
                {
                    targetIndex = 0;
                }
                else if (playableUnits[0].CurrentAgroValue < aux && aux <= playableUnits[1].CurrentAgroValue)
                {
                    targetIndex = 1;
                }
                else if (playableUnits[1].CurrentAgroValue < aux && aux <= playableUnits[2].CurrentAgroValue)
                {
                    targetIndex = 2;
                }
                else if (playableUnits[2].CurrentAgroValue < aux && aux <= playableUnits[3].CurrentAgroValue)
                {
                    targetIndex = 3;
                }
            }

            //Debug.Log("aux : " + aux);
            //Debug.Log("aux2 : " + aux2);
            //Debug.Log("targetIndex : " + targetIndex);
        }
        else
        {
            targetIndex = Random.Range(0, maxEnemyUnits);
            while (enemyUnits[targetIndex].CurrentHP <= 0)
            {
                targetIndex = Random.Range(0, maxEnemyUnits);
            }

        }

        eventText.text = "The " + unitsList[unitsListIndex].UnitName + " used " + unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].AbilityName;

        yield return new WaitForSeconds(actionTextTime);

        //animasion de ataque

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].AreaBUT)
            {
                StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(unitsList[unitsListIndex].transform.position));
            }
            else
            {
                if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
                {
                    for(int i = 0; i < maxPlayerUnits; i++)
                    {
                        if (playableUnits[i].CurrentHP > 0)
                        {
                            StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(playableUnits[i].transform.position));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < maxEnemyUnits; i++)
                    {
                        if (enemyUnits[i].CurrentHP > 0)
                        {
                            StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(enemyUnits[i].transform.position));
                        }
                    }
                }
            }
        }
        else
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(playableUnits[targetIndex].transform.position));
            }
            else
            {
                StartCoroutine(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].InstantiateAbilityVFX(enemyUnits[targetIndex].transform.position));
            }
        }

        //yield return new WaitForSeconds(1.5f);

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].Animtrigger == AbilitySO.AnimationTrigger.ABILITY_1)
        {
            unitsList[unitsListIndex].TriggerAbility1Animation();
            yield return new WaitForSeconds(unitsList[unitsListIndex].Ability1AnimationTimer);
        }
        else if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].Animtrigger == AbilitySO.AnimationTrigger.ABILITY_2)
        {
            unitsList[unitsListIndex].TriggerAbility2Animation();
            yield return new WaitForSeconds(unitsList[unitsListIndex].Ability2AnimationTimer);
        }

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].abilityType == AbilitySO.AbilityType.OFFENSIVE)
        {
            StartCoroutine(shakeCam.ShakeCamera());
        }

        // AQUI SE RECIBE EL HIT

        float[] auxHPArray = new float[4];

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            for(int i = 0; i < maxPlayerUnits; i ++)
            {
                auxHPArray[i] = playableUnits[i].CurrentHP;
            }
        }
        else
        {
            for (int i = 0; i < maxEnemyUnits; i++)
            {
                auxHPArray[i] = enemyUnits[i].CurrentHP;
            }
        }

        Debug.Log("targetIndex2 : " + targetIndex);
        unitsList[unitsListIndex].OnAction(ref usedAbilityIndex, targetIndex, enemyTr, enemyTr2, enemyTr3, enemyTr4, playerTr, playerTr2, playerTr3, playerTr4);

        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            
            for(int i = 0; i < maxPlayerUnits; i++)
            {
                auxHPArray[i] = auxHPArray[i] - playableUnits[i].CurrentHP;
                auxHPArray[i] = Mathf.Abs(auxHPArray[i]);
                playersDamageTexts[i].text = "" + auxHPArray[i];
            }
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].ShowDamageNumbers)
            {
                StartCoroutine(ShowDamageNumbersEnemies());
            }
        }
        else
        {
            for (int i = 0; i < maxEnemyUnits; i++)
            {
                auxHPArray[i] = auxHPArray[i] - enemyUnits[i].CurrentHP;
                auxHPArray[i] = Mathf.Abs(auxHPArray[i]);
            }
            for (int i = 0; i < maxEnemyUnits; i++)
            {
                enemiesDamageTexts[i].text = "" + auxHPArray[i];
            }
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].ShowDamageNumbers)
            {
                StartCoroutine(ShowDamageNumbersEnemies());
            }
        }

        yield return new WaitForSeconds(2.5f);

        OnActionEnded();
    }

    IEnumerator ShowDamageNumbersEnemies()
    {
        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
            {
                for(int i = 0; i < maxPlayerUnits; i++)
                {
                    if (playableUnits[i].CurrentHP > 0)
                    {
                        Animator auxAnim = playersDamageTexts[i].GetComponent<Animator>();
                        auxAnim.SetTrigger("textTrigger");
                        playersDamageTexts[i].enabled = true;
                        playersDamageTexts[i].color= Color.red;
                    }
                }
            }
            else
            {
                Animator auxAnim = playersDamageTexts[targetIndex].GetComponent<Animator>();
                auxAnim.SetTrigger("textTrigger");
                playersDamageTexts[targetIndex].enabled = true;
                playersDamageTexts[targetIndex].color = Color.red;
            }
        }
        else
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
            {
                for (int i = 0; i < maxEnemyUnits; i++)
                {
                    if (enemyUnits[i].CurrentHP > 0)
                    {
                        Animator auxAnim = enemiesDamageTexts[i].GetComponent<Animator>();
                        auxAnim.SetTrigger("textTrigger");
                        enemiesDamageTexts[i].enabled = true;
                        enemiesDamageTexts[i].color = Color.green;
                    }
                }
            }
            else
            {
                Animator auxAnim = enemiesDamageTexts[targetIndex].GetComponent<Animator>();
                auxAnim.SetTrigger("textTrigger");
                enemiesDamageTexts[targetIndex].enabled = true;
                enemiesDamageTexts[targetIndex].color = Color.green;
            }
        }
        yield return new WaitForSeconds(2f);
        for(int i = 0; i < 4; i++)
        {
            playersDamageTexts[i].enabled = false;
            enemiesDamageTexts[i].enabled = false;
        }
    }

    IEnumerator ShowDamageNumbersPlayers()
    {
        if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
            {
                for (int i = 0; i < maxEnemyUnits; i++)
                {
                    if (enemyUnits[i].CurrentHP > 0)
                    {
                        Animator auxAnim = enemiesDamageTexts[i].GetComponent<Animator>();
                        auxAnim.SetTrigger("textTrigger");
                        enemiesDamageTexts[i].enabled = true;
                        enemiesDamageTexts[i].color = Color.red;
                    }
                }
            }
            else
            {
                Animator auxAnim = enemiesDamageTexts[targetIndex].GetComponent<Animator>();
                auxAnim.SetTrigger("textTrigger");
                enemiesDamageTexts[targetIndex].enabled = true;
                enemiesDamageTexts[targetIndex].color = Color.red;
            }
        }
        else
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
            {
                for (int i = 0; i < maxPlayerUnits; i++)
                {
                    if (playableUnits[i].CurrentHP > 0)
                    {
                        Animator auxAnim = playersDamageTexts[i].GetComponent<Animator>();
                        auxAnim.SetTrigger("textTrigger");
                        playersDamageTexts[i].enabled = true;
                        playersDamageTexts[i].color = Color.green;
                    }
                }
            }
            else
            {
                Animator auxAnim = playersDamageTexts[targetIndex].GetComponent<Animator>();
                auxAnim.SetTrigger("textTrigger");
                playersDamageTexts[targetIndex].enabled = true;
                playersDamageTexts[targetIndex].color = Color.green;
            }
        }
        yield return new WaitForSeconds(1.75f);
        for (int i = 0; i < 4; i++)
        {
            playersDamageTexts[i].enabled = false;
            enemiesDamageTexts[i].enabled = false;
        }
        //yield return new WaitForSeconds(2f);
    }

    IEnumerator PlayerUnitTurn()
    {
        //animasion de ataque normal
        yield return new WaitForSeconds(2.5f);

        OnActionEnded();
    }

    IEnumerator PressSpace1()
    {
        yield return new WaitForEndOfFrame();
        switch (usedAbilityIndex)
            {
                case 4:
                //Attack button
                //targetIndex = 0;
                selectingTarget = true;
                usingPlayerMenu1 = false;                    
                    break;
                case 0:
                //Abilities Button
                usingItems = false;
                usedAbilityIndex = 0;
                usingPlayerMenu1 = false;
                usingPlayerMenu2 = true;
                    break;
                case 1:
                //Rest Button
                StartCoroutine(RestCoroutine());
                    break;
                case 2:
                //Items Button
                usingItems = true;
                usedAbilityIndex = 0;
                usingPlayerMenu1 = false;
                usingPlayerMenu2 = true;
                break;
                case 3:
                FleeButton();
                break;

                default:
                    break;
            }        
    }

    IEnumerator PressSpace2()
    {
        yield return new WaitForEndOfFrame();
        //selectingAbilitiesTarget = true;
        usingPlayerMenu2 = false;
        if(!usingItems)
        {
            if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsTargetingEnemies)
            {
                if(unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
                {
                    selectingAbTgAreaEnemies = true;
                }
                else
                {
                    selectingAbTgSingleEnemies = true;
                }
            }
            else
            {
                if (unitsList[unitsListIndex].AbilitiesList[usedAbilityIndex].IsOnArea)
                {
                    selectingAbTgAreaAllies = true;
                }
                else
                {
                    selectingAbTgSingleAllies = true;
                }
            }
        }
        else
        {
            if (unitsList[unitsListIndex].UnitItemsList[usedAbilityIndex].ItemAbility.IsTargetingEnemies)
            {
                if (unitsList[unitsListIndex].UnitItemsList[usedAbilityIndex].ItemAbility.IsOnArea)
                {
                    selectingAbTgAreaEnemies = true;
                }
                else
                {
                    selectingAbTgSingleEnemies = true;
                }
            }
            else
            {
                if(unitsList[unitsListIndex].UnitItemsList[usedAbilityIndex].ItemAbility.IsOnArea)
                {
                    selectingAbTgAreaAllies = true;
                }
                else
                {
                    selectingAbTgSingleAllies = true;
                }
            }
        }
    }

    IEnumerator SetExperiencePanel()
    {
        int expGained = 0;
        for(int i = 0; i < MaxEnemyUnits; i++)
        {
            expGained += enemyUnits[i].GivenExp; 
        }

        expGainedText.text = "Experience gained : " + expGained;

        for(int i = 0; i < maxPlayerUnits; i++)
        {
            chEXPHUDs[i].SetCharacterEXPHUD(playableUnits[i]);
        }

        yield return new WaitForSeconds(1.5f);


        for (int i = 0; i < maxPlayerUnits; i++)
        {
            playableUnits[i].CurrentUnitEXP += expGained;
            //Aqui comprobar si subimos de nivel (creo)
            CheckIfLevelUp(playableUnits[i]);
            chEXPHUDs[i].SetCharacterEXPHUD(playableUnits[i]);
        }

        combatEnded = true;
    }

    IEnumerator FleeCoroutine()
    {
        if(currentZone != 1 && currentZone != 4 && currentZone != 7 && currentZone != 10)
        {
            eventText.text = "Trying to flee...";
            int random = Random.Range(0, 2);

            yield return new WaitForSeconds(3f);

            if(random == 0)
            {
                eventText.text = "You escaped successfully...";
                yield return new WaitForSeconds(3f);
                StartCoroutine(ReturnToPrevScene());
            }
            else
            {
                eventText.text = "You couldn't escape.";
                yield return new WaitForSeconds(3f);           
                OnActionEnded();
            }
        }
        else
        {
            eventText.text = "You can't Escape!";

            yield return new WaitForSeconds(3f);
            OnActionEnded();
        }
    }

    IEnumerator RestCoroutine()
    {
        usingPlayerMenu1 = false;
        menuPanel1.SetActive(false);

        eventText.text = unitsList[unitsListIndex].UnitName + " rested";

        for(int i = 0; i < unitsList[unitsListIndex].StatusList.Count; i++) 
        {
            if (unitsList[unitsListIndex].StatusList[i] == StatusAbilitySO.StatusType.BLEED)
            {
                unitsList[unitsListIndex].StatusList.Remove(unitsList[unitsListIndex].StatusList[i]);
                i--;
            }
        }

        yield return new WaitForSeconds(3f);

        unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount -= (int)Mathf.Round(unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount * 0.80f);
        if(unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount < 0)
        {
            unitsList[unitsListIndex].GetComponent<PlayableUnit>().ChargeAmount = 0;
        }
        unitsList[unitsListIndex].CurrentHP += (int)Mathf.Round(unitsList[unitsListIndex].MaxHP * 0.1f);
        if(unitsList[unitsListIndex].CurrentHP > unitsList[unitsListIndex].MaxHP)
        {
            unitsList[unitsListIndex].CurrentHP = unitsList[unitsListIndex].MaxHP;
        }
        unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana += (int)Mathf.Round(unitsList[unitsListIndex].GetComponent<PlayableUnit>().InitialUnitMana * 0.1f);
        if(unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana > unitsList[unitsListIndex].GetComponent<PlayableUnit>().InitialUnitMana)
        {
            unitsList[unitsListIndex].GetComponent<PlayableUnit>().CurrentUnitMana = unitsList[unitsListIndex].GetComponent<PlayableUnit>().InitialUnitMana;
        }

        OnActionEnded();
    }

    IEnumerator TurnOnOffFiresCastle()
    {
        yield return new WaitForSeconds(2.5f);
        redFires.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        blueFires.SetActive(false);
    }

    #endregion



    private void OnDisable()
    {
        controlls.GameplayCombat.Action.started -= Action_started;
        controlls.GameplayCombat.MenuBack.started -= MenuBack_started;
        controlls.GameplayCombat.MoveDown.started -= MoveDown_started;
        controlls.GameplayCombat.MoveUp.started -= MoveUp_started;
        controlls.GameplayCombat.InfoButton.started -= InfoButton_started;
        controlls.GameplayCombat.InfoButton.canceled -= InfoButton_canceled;
    }
}
