using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static StatusAbilitySO;

[CreateAssetMenu(fileName = "New StatChangerAblity", menuName = "StatChangerAbility")]
public class StatChangerAbilitySO : AbilitySO
{
    [Header("Stat Changer related :")]
    [SerializeField] private float changeAmount;

    [SerializeField] private bool changingAttackStat;
    [SerializeField] private bool changingMagicPowerStat;
    [SerializeField] private bool changingDefenseStat;
    [SerializeField] private bool changingSpeedStat;

    public float ChangeAmount { get => changeAmount; set => changeAmount = value; }

    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        int manaAUX = manaCost;
        if (usesMana == true && caster.IsPlayable)
        {
            bool hasManaTax = false;
            for (int i = 0; i < caster.GetComponent<Unit>().StatusList.Count; i++)
            {
                if (caster.GetComponent<Unit>().StatusList[i] == StatusType.MATA_TAX)
                {
                    hasManaTax = true;
                }
            }
            if (hasManaTax)
            {
                manaAUX = manaAUX * 125 / 100;
            }

            bool hasManaFlow = false;
            for (int i = 0; i < caster.GetComponent<Unit>().StatusList.Count; i++)
            {
                if (caster.GetComponent<Unit>().StatusList[i] == StatusType.MANA_FLOW)
                {
                    hasManaFlow = true;
                }
            }
            if(hasManaFlow)
            {
                manaAUX = manaAUX * 75 / 100;
            }
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaAUX;
        }

        if (charges == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().ChargeAmount += chargeAmount;
            if(caster.GetComponent<PlayableUnit>().ChargeAmount > 200)
            {
                caster.GetComponent<PlayableUnit>().ChargeAmount = 200;
            }
        }
        if (changingAttackStat)
        {
            for(int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentAttack = (int)Mathf.Round(targets[i].GetComponent<Unit>().CurrentAttack * changeAmount);
            }
        }
        if(changingMagicPowerStat)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentMagicPower = (int)Mathf.Round(targets[i].GetComponent<Unit>().CurrentMagicPower * changeAmount);
            }
        }
        if(changingDefenseStat)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentDefense = (int)Mathf.Round(targets[i].GetComponent<Unit>().CurrentDefense * changeAmount);
            }
        }
        if(changingSpeedStat)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentSpeed = (int)Mathf.Round(targets[i].GetComponent<Unit>().CurrentSpeed * changeAmount);
            }
        }
    }
}
