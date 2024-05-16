using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New StatusAblity", menuName = "StatusAbility")]
public class StatusAbilitySO : AbilitySO
{
    [Header("Status related :")]
    [SerializeField] private int addedTurns;

    public enum StatusType { POISONED, SLEEPED, BURNT , OVERCHARGED}
    public StatusType statusName;
    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        if (usesMana == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaCost;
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
