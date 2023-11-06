using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New HealingAblity", menuName = "HealingAbility")]
public class HealingAbilitySO : AbilitySO
{
    [SerializeField] private int healingPower;
    public override void UseThisAbility(params Transform[] targets)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].GetComponent<Unit>().CurrentHP += healingPower;
        }
    }
}
