using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Ability", menuName = "Ability")]
public class AbilitySO : ScriptableObject
{
    [SerializeField] private string abilityName;
    [SerializeField] private string abilityDescription;

    [SerializeField] private int abilityDamage;

    public string AbilityName { get => abilityName;}

    public void UseThisAbility()
    {
      UnitSO parentSO =  CreateInstance<UnitSO>();
        parentSO.CurrentAttack *= 2;
    }
}
