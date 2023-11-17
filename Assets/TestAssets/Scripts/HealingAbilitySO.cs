using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New HealingAblity", menuName = "HealingAbility")]
public class HealingAbilitySO : AbilitySO
{
    [SerializeField] private int healingPower;
    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].GetComponent<Unit>().CurrentHP += (healingPower * caster.GetComponent<Unit>().CurrentMagicPower);
            if (targets[i].GetComponent<Unit>().CurrentHP > targets[i].GetComponent<Unit>().MaxHP)
            {
                targets[i].GetComponent<Unit>().CurrentHP = targets[i].GetComponent<Unit>().MaxHP;
            }
        }
    }
}
