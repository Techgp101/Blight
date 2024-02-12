using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New HealingAblity", menuName = "HealingAbility")]
public class HealingAbilitySO : AbilitySO
{
    [SerializeField] private int healingPower;

    public int HealingPower { get => healingPower; set => healingPower = value; }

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
            if (targets[i].GetComponent<Unit>().CurrentHP > 0)
            {
                targets[i].GetComponent<Unit>().CurrentHP += (healingPower * caster.GetComponent<Unit>().CurrentMagicPower);
                if (targets[i].GetComponent<Unit>().CurrentHP > targets[i].GetComponent<Unit>().MaxHP)
                {
                    targets[i].GetComponent<Unit>().CurrentHP = targets[i].GetComponent<Unit>().MaxHP;
                }
            }            
        }
    }
}
