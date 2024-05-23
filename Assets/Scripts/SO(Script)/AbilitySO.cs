//using Mono.Cecil;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Ability", menuName = "Ability")]
public abstract class AbilitySO : ScriptableObject
{
    //public enum AbilityType { OFFENSIVE, HEALING, STATUS, STAT }
    //public AbilityType abilityType;
    [SerializeField] protected string abilityName;
    [SerializeField] protected string abilityDescription;
    [SerializeField] private string abilityDataDescription;
    [SerializeField] protected bool isTargetingEnemies;
    [SerializeField] protected bool isOnArea;
    //[SerializeField] private bool isSelfCast;
    [SerializeField] protected bool usesMana;
    [SerializeField] protected int manaCost;
    [SerializeField] protected bool charges;
    [SerializeField] protected int chargeAmount;
    [SerializeField] protected bool showDamageNumbers;

    public enum AnimationTrigger { ABILITY_1, ABILITY_2 };
    [Header("Animations:")]
    [SerializeField] protected AnimationTrigger animtrigger;

    [Header("VFX")]
    [SerializeField] protected GameObject prefabVFX;
    [SerializeField] protected float timeToStartVFX;
    [SerializeField] protected float timeToDestroyVFX;
    [SerializeField] private bool areaBUT;
    [SerializeField] protected Vector3 displacement;
    [SerializeField] protected Vector3 rotation;
    //[SerializeField] protected float scaleModifier;


    #region Encapsulation
    public string AbilityName { get => abilityName; set => abilityName = value; }
    public string AbilityDescription { get => abilityDescription; set => abilityDescription = value; }
    public string AbilityDataDescription { get => abilityDataDescription; set => abilityDataDescription = value; }
    public bool IsTargetingEnemies { get => isTargetingEnemies; set => isTargetingEnemies = value; }
    public bool IsOnArea { get => isOnArea; set => isOnArea = value; }
    public bool UsesMana { get => usesMana; set => usesMana = value; }
    public int ManaCost { get => manaCost; set => manaCost = value; }
    //public bool IsSelfCast { get => isSelfCast; set => isSelfCast = value; }
    public bool Charges { get => charges; set => charges = value; }
    public int ChargeAmount { get => chargeAmount; set => chargeAmount = value; }
    public AnimationTrigger Animtrigger { get => animtrigger; set => animtrigger = value; }
    public bool ShowDamageNumbers { get => showDamageNumbers; set => showDamageNumbers = value; }
    public bool AreaBUT { get => areaBUT; set => areaBUT = value; }
    #endregion

    public abstract void UseThisAbility(Unit caster, params Transform[] targets);

    public IEnumerator InstantiateAbilityVFX(Vector3 placeToInstantiate)
    {
        if(prefabVFX != null)
        {
            yield return new WaitForSeconds(timeToStartVFX);
            //GameObject clon = Instantiate(prefabVFX, placeToInstantiate.position + displacement);
            //clon.transform.localScale *= scaleModifier;
            GameObject clon = Instantiate(prefabVFX);
            clon.transform.position = placeToInstantiate + displacement;
            //clon.transform.Rotate(rotation);
            yield return new WaitForSeconds(timeToDestroyVFX);
            Destroy(clon);
        }
    }

}
