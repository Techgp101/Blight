using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New OffensiveAblity", menuName = "OffensiveAblity")]
public class OffensiveAblitySO : AbilitySO
{
    [Header("Offensive related :")]
    [SerializeField] private int abilityDamage;
    [SerializeField] private bool magicAttack;

    public int AbilityDamage { get => abilityDamage; set => abilityDamage = value; }

    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        if(usesMana == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaCost;
        }
        if(charges == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().ChargeAmount += chargeAmount;
            if (caster.GetComponent<PlayableUnit>().ChargeAmount > 200)
            {
                caster.GetComponent<PlayableUnit>().ChargeAmount = 200;
            }
        }
        if(magicAttack)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentHP -= (abilityDamage * caster.CurrentMagicPower);
            }
        }
        else
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentHP -= (abilityDamage * caster.CurrentAttack);
            }
        }
    }
}
