using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New StatusAblity", menuName = "StatusAbility")]
public class StatusAbilitySO : AbilitySO
{
    [SerializeField] private int addedTurns;

    public enum StatusType { POISONED, SLEEPED, BURNT }
    public StatusType statusName;
    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        if (usesMana == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaCost;
        }
        for(int i = 0; i < targets.Length; i++)
        {
            for(int j = 0; j < addedTurns; j++)
            {
                targets[i].GetComponent<Unit>().StatusList.Add(statusName);
            }
        }
    }
}
