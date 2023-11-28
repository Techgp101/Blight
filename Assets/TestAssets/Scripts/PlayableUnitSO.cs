using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New PlayableUnit", menuName = "PlayableUnit")]
public class PlayableUnitSO : ScriptableObject
{
    #region Variables
    [SerializeField] string unitName;
    [SerializeField] int characterIndex;
    [SerializeField] int charcterLevel;

    //public string description;

    //public loQueSea artwork;

    [SerializeField] int baseHealth;

    [SerializeField] int baseAttack;
    [SerializeField] int baseMagicPower;

    [SerializeField] int baseDefense;
    [SerializeField] int baseSpeed;

    [SerializeField] int currentEXP;
    [SerializeField] int levelUpEXP;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();
    #endregion
}
