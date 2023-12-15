using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharacterEXPHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text lvlText, nameText;
    [SerializeField] private Image expBar;

    float auxFloat, aux2Float;

    public void SetCharacterEXPHUD(PlayableUnit unit)
    {
        nameText.text = unit.UnitName;
        lvlText.text = "LvL : " + unit.UnitLevel;

        auxFloat = unit.CurrentUnitEXP;
        aux2Float = unit.LvlUpUnitEXP;

        expBar.fillAmount = auxFloat / aux2Float;
    }
}
