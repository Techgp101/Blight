using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BattleHUD : MonoBehaviour
{
    public TMP_Text nameText, levelText;
    public Slider hpSlider;

    public void SetHUD(Unit unit)
    {
        nameText.text = unit.UnitName;
        levelText.text = "Lvl " + unit.UnitLevel;
        hpSlider.maxValue = unit.MaxHP;
        hpSlider.value = unit.CurrentHP;
    }

    public void SetHP(float hp)
    {
        hpSlider.value = hp;
    }
}
