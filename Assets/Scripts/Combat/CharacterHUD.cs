using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class CharacterHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText, hpText, manaText;
    [SerializeField] private Image hpBar, manaBar;

    float auxFloat, aux2Float;

    public void SetCharacterHUD(PlayableUnit unit)
    {
        nameText.text = unit.UnitName;
        hpText.text = unit.CurrentHP + "/" + unit.MaxHP;
        manaText.text = unit.CurrentUnitMana + "/" + unit.InitialUnitMana;

        auxFloat = unit.CurrentHP;
        aux2Float = unit.MaxHP;
        hpBar.fillAmount = auxFloat / aux2Float;

        auxFloat = unit.CurrentUnitMana;
        aux2Float = unit.InitialUnitMana;
        manaBar.fillAmount = auxFloat / aux2Float;
    }
}
