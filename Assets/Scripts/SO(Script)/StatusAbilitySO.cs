using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New StatusAblity", menuName = "StatusAbility")]
public class StatusAbilitySO : AbilitySO
{
    [SerializeField] private int addedTurns;

    private bool hasTheStatus;
    private Status auxStatus;

    [SerializeField] private bool poisonAbility;
    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        if (usesMana == true && caster.IsPlayable)
        {
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaCost;
        }
        if(poisonAbility)
        {
            for(int i = 0; i < targets.Length; i++)
            {
                hasTheStatus = false;
                for(int j = 0; j < targets[i].GetComponent<Unit>().StatusList.Count; j++)
                {
                    if (targets[i].GetComponent<Unit>().StatusList[j].StatusName == "poison")
                    {
                        hasTheStatus = true;
                        targets[i].GetComponent<Unit>().StatusList[j].TurnsRemaining = targets[i].GetComponent<Unit>().StatusList[j].TurnsRemaining + addedTurns;
                    }
                }
                if(hasTheStatus == false)
                {                   
                    auxStatus.StatusName = "poison";
                    auxStatus.TurnsRemaining = addedTurns;
                    //targets[i].GetComponent<Unit>().StatusList.Add(auxStatus);
                }
            }
        }
    }
}
