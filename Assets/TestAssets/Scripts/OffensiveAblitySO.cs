using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New OffensiveAblity", menuName = "OffensiveAblity")]
public class OffensiveAblitySO : AbilitySO
{
    [SerializeField] private int abilityDamage;
    [SerializeField] private bool magicAttack;

    public override void UseThisAbility(params Transform[] targets)
    {
        if(magicAttack)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentHP -= (abilityDamage * this.GetComponent<Unit>().CurrentMagicPower);
            }
        }
        else
        {
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].GetComponent<Unit>().CurrentHP -= (abilityDamage * this.GetComponent<Unit>().CurrentAttack);
            }
        }
    }
}
