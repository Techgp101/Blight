using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New PlayableUnit", menuName = "PlayableUnit")]
public class PlayableUnitSO : UnitSO
{
    #region Variables
    [SerializeField] int characterIndex;

    [SerializeField] int characterLevel;

    [SerializeField] int currentEXP;
    [SerializeField] int levelUpEXP;

    #endregion
}
