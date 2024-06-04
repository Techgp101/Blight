using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New PlayableUnit", menuName = "PlayableUnit")]
public class PlayableUnitSO : UnitSO
{
    #region Variables
    [Header ("Playable unique to:")]
    [SerializeField] int mana;

    [SerializeField] int aggroValue;

    [SerializeField] int characterIndex;
    [SerializeField] int characterLevel;

    [SerializeField] int currentEXP;
    [SerializeField] int levelUpEXP;

    public int Mana { get => mana; set => mana = value; }
    public int CharacterIndex { get => characterIndex; set => characterIndex = value; }
    public int CharacterLevel { get => characterLevel; set => characterLevel = value; }
    public int CurrentEXP { get => currentEXP; set => currentEXP = value; }
    public int LevelUpEXP { get => levelUpEXP; set => levelUpEXP = value; }
    public int AggroValue { get => aggroValue; set => aggroValue = value; }

    #endregion
}
