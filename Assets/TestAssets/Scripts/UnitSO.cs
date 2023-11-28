using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit", menuName = "Unit")]
public class UnitSO : ScriptableObject
{
    #region Variables
    [SerializeField] string unitName;
    [SerializeField] int unitID;
    //public string description;

    //public loQueSea artwork;

    [SerializeField] int baseHealth;

    [SerializeField] int baseAttack;
    [SerializeField] int baseMagicPower;

    [SerializeField] int baseDefense;
    [SerializeField] int baseSpeed;

    [SerializeField] int givenEXP;   

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();
    #endregion

    #region Encapsulation
    public string UnitName { get => unitName; set => unitName = value; }
    //public int CurrentHealth { get => currentHealth; set => currentHealth = value; }
    public int BaseHealth { get => baseHealth; set => baseHealth = value; }
    public int BaseAttack { get => baseAttack; set => baseAttack = value; }
    public int BaseMagicPower { get => baseMagicPower; set => baseMagicPower = value; }
    public int BaseDefense { get => baseDefense; set => baseDefense = value; }
    public int BaseSpeed { get => baseSpeed; set => baseSpeed = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }
    #endregion
}
