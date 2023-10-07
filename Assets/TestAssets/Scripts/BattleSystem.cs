using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST }

public class BattleSystem : MonoBehaviour
{

    public BattleState state;

    public GameObject playerPrefab, enemyPrefab;
    public Transform playerBattleStation, enemyBattleStation;

    Unit playerUnit, enemyUnit;

    public TMP_Text dialogueText;

    public BattleHUD playerHUD, enemyHUD;

    void Start()
    {
        state = BattleState.START;
        StartCoroutine(SetUpBattle());
        
    }

    IEnumerator SetUpBattle()
    {
        GameObject playerGo = Instantiate(playerPrefab);
        playerGo.transform.position = playerBattleStation.position;

        playerUnit = playerGo.GetComponent<Unit>();

        GameObject enemyGo = Instantiate(enemyPrefab);
        enemyGo.transform.position = enemyBattleStation.position;  
        
        enemyUnit= enemyGo.GetComponent<Unit>();

        dialogueText.text = "Apareció un '" + enemyUnit.unitName + "' de la nada...";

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
        bool isDead = enemyUnit.TakeDamage(playerUnit.damage);

        enemyHUD.SetHP(enemyUnit.currentHP);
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
        playerUnit.currentHP += 10;

        if (playerUnit.currentHP > playerUnit.maxHP)
        {
            playerUnit.currentHP = playerUnit.maxHP;
        }

        playerHUD.SetHP(playerUnit.currentHP);
        
        dialogueText.text = "Te bebes un monster, YUMMY!";

        yield return new WaitForSeconds(3f);

        state = BattleState.ENEMYTURN;
        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        dialogueText.text = enemyUnit.unitName + " está atacando "; 

        yield return new WaitForSeconds(1f);

        bool isDead = playerUnit.TakeDamage(enemyUnit.damage);

        playerHUD.SetHP(playerUnit.currentHP);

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
