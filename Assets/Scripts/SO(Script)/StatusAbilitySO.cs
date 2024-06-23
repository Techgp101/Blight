using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New StatusAblity", menuName = "StatusAbility")]
public class StatusAbilitySO : AbilitySO
{
    [Header("Status related :")]
    [SerializeField] private int addedTurns;

    public enum StatusType { POISONED, MATA_TAX, MANA_FLOW, HOT, MOT, EXTRATURN, BLEED, OVERCHARGED, REBIRTH, REBIRTHBOSS}
    public StatusType statusName;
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
                manaAUX = manaAUX * 110 / 100;
            }

            bool hasManaFlow = false;
            for (int i = 0; i < caster.GetComponent<Unit>().StatusList.Count; i++)
            {
                if (caster.GetComponent<Unit>().StatusList[i] == StatusType.MANA_FLOW)
                {
                    hasManaFlow = true;
                }
            }
            if (hasManaFlow)
            {
                manaAUX = manaAUX * 90 / 100;
            }
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaAUX;
        }

        if (charges == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().ChargeAmount += chargeAmount;
            if (caster.GetComponent<PlayableUnit>().ChargeAmount > 200)
            {
                caster.GetComponent<PlayableUnit>().ChargeAmount = 200;
            }
        }
        for (int i = 0; i < targets.Length; i++)
        {
            for(int j = 0; j < addedTurns; j++)
            {
                targets[i].GetComponent<Unit>().StatusList.Add(statusName);
            }
        }
    }
}
