using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static StatusAbilitySO;

[CreateAssetMenu(fileName = "New HealingAblity", menuName = "HealingAbility")]
public class HealingAbilitySO : AbilitySO
{
    [Header("Healing related : ")]
    [SerializeField] private bool isAnItem;
    public enum HealingType { HEALTH, MANA, REVIVE, STATUS}
    [SerializeField] private HealingType healType;
    [SerializeField] private StatusAbilitySO.StatusType statusToHealType;
    [SerializeField] private int healingPower;

    public int HealingPower { get => healingPower; set => healingPower = value; }

    public override void UseThisAbility(Unit caster, params Transform[] targets)
    {
        int manaAUX = manaCost;
        if (usesMana == true && caster.IsPlayable)
        {
            bool hasManaTax = false;
            for (int i = 0; i < caster.GetComponent<Unit>().StatusList.Count; i++)
            {
                if (caster.GetComponent<Unit>().StatusList[i] == StatusType.MATA_TAX)
                {
                    hasManaTax = true;
                }
            }
            if (hasManaTax)
            {
                manaAUX = manaAUX * 125 / 100;
            }

            bool hasManaFlow = false;
            for (int i = 0; i < caster.GetComponent<Unit>().StatusList.Count; i++)
            {
                if (caster.GetComponent<Unit>().StatusList[i] == StatusType.MANA_FLOW)
                {
                    hasManaFlow = true;
                }
            }
            if (hasManaFlow)
            {
                manaAUX = manaAUX * 75 / 100;
            }
            caster.GetComponent<PlayableUnit>().CurrentUnitMana -= manaAUX;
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
            if(healType == HealingType.HEALTH)
            {
                if (targets[i].GetComponent<Unit>().CurrentHP > 0)
                {
                    if (isAnItem)
                    {
                        targets[i].GetComponent<Unit>().CurrentHP += healingPower;
                    }
                    else
                    {
                        targets[i].GetComponent<Unit>().CurrentHP += (healingPower * caster.GetComponent<Unit>().CurrentMagicPower);
                    }

                    if (targets[i].GetComponent<Unit>().CurrentHP > targets[i].GetComponent<Unit>().MaxHP)
                    {
                        targets[i].GetComponent<Unit>().CurrentHP = targets[i].GetComponent<Unit>().MaxHP;
                    }
                }  
            }
            else if(healType == HealingType.MANA)
            {
                if (targets[i].GetComponent<PlayableUnit>().CurrentHP > 0)
                {
                    if (isAnItem)
                    {
                        targets[i].GetComponent<PlayableUnit>().CurrentUnitMana += healingPower;
                    }
                    else
                    {
                        targets[i].GetComponent<PlayableUnit>().CurrentUnitMana += (healingPower * caster.GetComponent<Unit>().CurrentMagicPower);
                    }

                    if (targets[i].GetComponent<PlayableUnit>().CurrentUnitMana > targets[i].GetComponent<PlayableUnit>().InitialUnitMana)
                    {
                        targets[i].GetComponent<PlayableUnit>().CurrentUnitMana = targets[i].GetComponent<PlayableUnit>().InitialUnitMana;
                    }
                }
            }
            else if(healType == HealingType.REVIVE)
            {
                if(targets[i].GetComponent<Unit>().CurrentHP <= 0)
                {
                    targets[i].GetComponent<Unit>().CurrentHP = 0;

                    if (isAnItem)
                    {
                        targets[i].GetComponent<Unit>().CurrentHP += healingPower;
                    }
                    else
                    {
                        targets[i].GetComponent<Unit>().CurrentHP += (healingPower * caster.GetComponent<Unit>().CurrentMagicPower);
                    }

                    if (targets[i].GetComponent<Unit>().CurrentHP > targets[i].GetComponent<Unit>().MaxHP)
                    {
                        targets[i].GetComponent<Unit>().CurrentHP = targets[i].GetComponent<Unit>().MaxHP;
                    }
                }
            }
            else if(healType == HealingType.STATUS)
            {
                if (targets[i].GetComponent<Unit>().CurrentHP > 0)
                {
                    if(isAnItem)
                    {
                        for(int j = 0; j < targets[i].GetComponent<Unit>().StatusList.Count; j++)
                        {
                            if (targets[i].GetComponent<Unit>().StatusList[j] == statusToHealType)
                            {
                                targets[i].GetComponent<Unit>().StatusList.Remove(targets[i].GetComponent<Unit>().StatusList[j]);
                                j--;
                            }
                        }
                    }
                    else
                    {
                        for (int j = 0; j < targets[i].GetComponent<Unit>().StatusList.Count; j++)
                        {
                            if (targets[i].GetComponent<Unit>().StatusList[j] == statusToHealType)
                            {
                                targets[i].GetComponent<Unit>().StatusList.Remove(targets[i].GetComponent<Unit>().StatusList[j]);
                                j--;
                            }
                        }
                    }
                }
            }
        }
    }
}
