using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    public bool isDead; //tu debes morir

    #region Variables
    public BattleState state;
    public GameObject playerPrefab, enemyPrefab;

    private Unit playerUnit, enemyUnit;
    public Transform playerBattleStation, enemyBattleStation;

    public TMP_Text dialogueText;
    public BattleHUD playerHUD, enemyHUD;
    private int selectionArrowIndex;
    [SerializeField] private RawImage selectionArrow;

    #endregion

    void Start()
    {
        state = BattleState.START;
        StartCoroutine(SetUpBattle());
        
    }
    void Update()
    {
        if(state == BattleState.PLAYERTURN)
        {
            selectionArrow.enabled = true;
            MoveSelectionArrow();
            PressSpace();
        }
        else
        {
            selectionArrow.enabled = false;
        }
    }

    IEnumerator SetUpBattle()
    {
        GameObject playerGo = Instantiate(playerPrefab);
        playerGo.transform.position = playerBattleStation.position;

        playerUnit = playerGo.GetComponent<Unit>();

        GameObject enemyGo = Instantiate(enemyPrefab);
        enemyGo.transform.position = enemyBattleStation.position;  
        
        enemyUnit= enemyGo.GetComponent<Unit>();

        dialogueText.text = "Apareció un '" + enemyUnit.UnitName + "' de la nada...";

        playerHUD.SetHUD(playerUnit);
        enemyHUD.SetHUD(enemyUnit);

        yield return new WaitForSeconds(3f);

        state = BattleState.PLAYERTURN;
        PlayerTurn();
    }

    void PlayerTurn()
    {
        dialogueText.text = "Elige una acción: ";
    }

    IEnumerator PlayerAttack()
    {
        //bool isDead = enemyUnit.TakeDamage(playerUnit.Damage);

        enemyHUD.SetHP(enemyUnit.CurrentHP);
        dialogueText.text = "Acertaste el ataque, crazy";

        yield return new WaitForSeconds(2f);

        if(isDead)
        {
            state = BattleState.WON;
            EndBattle();
        }
        else
        {
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator PlayerHeal()
    {
        playerUnit.CurrentHP += 10;

        if (playerUnit.CurrentHP > playerUnit.MaxHP)
        {
            playerUnit.CurrentHP = playerUnit.MaxHP;
        }

        playerHUD.SetHP(playerUnit.CurrentHP);
        
        dialogueText.text = "Te bebes un monster, YUMMY!";

        yield return new WaitForSeconds(3f);

        state = BattleState.ENEMYTURN;
        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        dialogueText.text = enemyUnit.UnitName + " está atacando "; 

        yield return new WaitForSeconds(1f);

        //bool isDead = playerUnit.TakeDamage(enemyUnit.Damage);

        playerHUD.SetHP(playerUnit.CurrentHP);

        yield return new WaitForSeconds(1f);

        if(isDead)
        {
            state = BattleState.LOST;
            EndBattle();
        }
        else
        {
            state = BattleState.PLAYERTURN;
            PlayerTurn();
        }
    }

    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        StartCoroutine(PlayerAttack());
    }

    public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        StartCoroutine(PlayerHeal());
    }

    void MoveSelectionArrow()
    {
        int maxIndexSelArrow = 2;

        Vector3[] selecArrowPos = new Vector3[maxIndexSelArrow];
        selecArrowPos[0] = new Vector3(530, 45, 0);
        selecArrowPos[1] = new Vector3(750, 45, 0);

        selectionArrow.rectTransform.position = selecArrowPos[selectionArrowIndex];

        if(Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            selectionArrowIndex++;
            if(selectionArrowIndex > maxIndexSelArrow - 1)
            {
                selectionArrowIndex = 0;
            }
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            selectionArrowIndex--;
            if (selectionArrowIndex <  0)
            {
                selectionArrowIndex = maxIndexSelArrow - 1;
            }
        }
    }

    void PressSpace()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            if(selectionArrowIndex == 0)
            {
                OnAttackButton();
            }
            else if(selectionArrowIndex == 1)
            {
                OnHealButton();
            }
        }
    }

    void EndBattle()
    {
        if(state == BattleState.WON)
        {
            dialogueText.text = "Ganaste el duelo epico";
        }
        else if(state == BattleState.LOST)
        {
            dialogueText.text = "Perdiste, que malo";
        }
    }
    
}
