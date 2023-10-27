using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New OffensiveAblity", menuName = "OffensiveAblity")]
public class OffensiveAblitySO : AbilitySO
{
    [SerializeField] private int abilityDamage;

    public override void UseThisAbility(params Transform[] targets)
    {
        for(int i = 0; i < targets.Length; i++)
        {
            targets[0].GetComponent<Unit>().CurrentHP -= abilityDamage;
        }
    }
}
