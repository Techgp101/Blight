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

    private float defenseImpact;
    private float defenseMultiplier, defenseFactor;
    private float abilityDamageCause;

    private float totalDamage;

    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        defenseImpact = 500;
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
                defenseMultiplier = targets[i].GetComponent<Unit>().CurrentMagicDefense / (targets[i].GetComponent<Unit>().CurrentMagicDefense + defenseImpact);
                defenseFactor = 1 - defenseMultiplier;

                abilityDamageCause = (abilityDamage * caster.CurrentMagicPower) / 100;

                float aux = abilityDamageCause * defenseFactor;

                float aux2 = Random.Range(100, 115);
                aux2 = aux2 / 100;

                totalDamage = aux * aux2;
                Mathf.Round(totalDamage);

                targets[i].GetComponent<Unit>().CurrentHP -= (int)totalDamage;

                //targets[i].GetComponent<Unit>().CurrentHP -= (abilityDamage * caster.CurrentMagicPower);
            }
        }
        else
        {
            for (int i = 0; i < targets.Length; i++)
            {
                defenseMultiplier = targets[i].GetComponent<Unit>().CurrentDefense / (targets[i].GetComponent<Unit>().CurrentDefense + defenseImpact);
                defenseFactor = 1 - defenseMultiplier;

                abilityDamageCause = (abilityDamage * caster.CurrentAttack) / 100;

                float aux = abilityDamageCause * defenseFactor;

                float aux2 = Random.Range(100, 115);
                aux2 = aux2 / 100;

                totalDamage = aux * aux2;
                Mathf.Round(totalDamage);

                targets[i].GetComponent<Unit>().CurrentHP -= (int)totalDamage;
            }
        }
    }
}
