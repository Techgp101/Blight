using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayableUnit : Unit
{
    #region Variables
    [SerializeField] private int unitLevel;
    [SerializeField] private int currentUnitEXP;
    [SerializeField] private int lvlUpUnitEXP;

    [SerializeField] private int currentUnitMana;
    [SerializeField] private int initialUnitMana;

    [SerializeField] private int currentAgroValue;
    [SerializeField] private int initialAgroValue;

    [SerializeField] int chargeAmount;
    public enum ChargeState { LOW, MEDIUM, HIGH , OVERCHARGE}
    [SerializeField] private ChargeState chgeState;

    #endregion

    #region Encapsulation
    public int UnitLevel { get => unitLevel; set => unitLevel = value; }
    public int CurrentUnitEXP { get => currentUnitEXP; set => currentUnitEXP = value; }
    public int LvlUpUnitEXP { get => lvlUpUnitEXP; set => lvlUpUnitEXP = value; }
    public int CurrentUnitMana { get => currentUnitMana; set => currentUnitMana = value; }
    public int InitialUnitMana { get => initialUnitMana; set => initialUnitMana = value; }
    public int ChargeAmount { get => chargeAmount; set => chargeAmount = value; }
    public ChargeState ChgeState { get => chgeState; set => chgeState = value; }
    public int CurrentAgroValue { get => currentAgroValue; set => currentAgroValue = value; }
    public int InitialAgroValue { get => initialAgroValue; set => initialAgroValue = value; }

    #endregion

    public override void UseAbilityOnEnemies(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (abilitiesList[_usedAbilityIndex].IsOnArea)
        {
            //Animaciones recibir daño de los enemigos:
            if(tr.GetComponent<Unit>().CurrentHP > 0)
            {
                tr.GetComponent<Unit>().TriggerDamageAnimation();
            }
            if (tr2.GetComponent<Unit>().CurrentHP > 0)
            {
                tr2.GetComponent<Unit>().TriggerDamageAnimation();
            }
            if (tr3.GetComponent<Unit>().CurrentHP > 0)
            {
                tr3.GetComponent<Unit>().TriggerDamageAnimation();
            }
            if (tr4.GetComponent<Unit>().CurrentHP > 0)
            {
                tr4.GetComponent<Unit>().TriggerDamageAnimation();
            }
            abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr, tr2, tr3, tr4);
        }
        else
        {
            switch (targetIndex)
            {
                case 0:
                    if (tr.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr);
                    break;
                case 1:
                    if (tr2.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr2.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr2);
                    break;
                case 2:
                    if (tr3.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr3.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr3);
                    break;
                case 3:
                    if (tr4.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr4.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr4);
                    break;
            }
        }
    }
    public override void UseAbilityOnAllies(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (abilitiesList[_usedAbilityIndex].IsOnArea)
        {
            abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr, tr2, tr3, tr4);
        }
        else
        {
            switch (targetIndex)
            {
                case 0:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr);
                    break;
                case 1:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr2);
                    break;
                case 2:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr3);
                    break;
                case 3:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr4);
                    break;
            }
        }
    }

    public override void UseItemOn(CombatManager combatManager, List<ItemSO> itemsList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (itemsList[_usedAbilityIndex].ItemAbility.IsOnArea)
        {
            itemsList[_usedAbilityIndex].ItemAbility.UseThisAbility(this, tr, tr2, tr3, tr4);
        }
        else
        {
            switch (targetIndex)
            {
                case 0:
                    itemsList[_usedAbilityIndex].ItemAbility.UseThisAbility(this, tr);
                    break;
                case 1:
                    itemsList[_usedAbilityIndex].ItemAbility.UseThisAbility(this, tr2);
                    break;
                case 2:
                    itemsList[_usedAbilityIndex].ItemAbility.UseThisAbility(this, tr3);
                    break;
                case 3:
                    itemsList[_usedAbilityIndex].ItemAbility.UseThisAbility(this, tr4);
                    break;
            }
        }
    }
}
