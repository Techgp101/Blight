using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayableUnit : MonoBehaviour
{
    #region Variables
    [SerializeField] private int unitLevel;
    [SerializeField] private int currentUnitEXP;
    [SerializeField] private int lvlUpUnitEXP;

    [SerializeField] private int currentUnitMana;
    [SerializeField] private int initialUnitMana;


    //[SerializeField] int unitPosition;  (?)
    //[SerializeField] int unitAggro;     (?)

    #endregion

    #region Encapsulation
    public int UnitLevel { get => unitLevel; set => unitLevel = value; }
    public int CurrentUnitEXP { get => currentUnitEXP; set => currentUnitEXP = value; }
    public int LvlUpUnitEXP { get => lvlUpUnitEXP; set => lvlUpUnitEXP = value; }
    public int CurrentUnitMana { get => currentUnitMana; set => currentUnitMana = value; }
    public int InitialUnitMana { get => initialUnitMana; set => initialUnitMana = value; }

    #endregion
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Mucho texto turnos y selección bla bla bla
    }
}
