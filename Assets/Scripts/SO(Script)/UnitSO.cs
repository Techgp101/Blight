using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit", menuName = "Unit")]
public abstract class UnitSO : ScriptableObject
{
    #region Variables
    [SerializeField] private string unitName;

    //public loQueSea artwork;
    [SerializeField] private Sprite sprite;
    [SerializeField] private Sprite hudIcon;
    [SerializeField] private Material material;

    [Header ("Unit Stats :")]
    [SerializeField] private int baseHealth;

    [SerializeField] private int baseAttack;
    [SerializeField] private int baseMagicPower;

    [SerializeField] private int baseDefense;
    [SerializeField] private int baseMagicDefense;

    [SerializeField] private int baseSpeed;

    [SerializeField] private bool isPlayable;

    [Header("Animations related :")]
    [SerializeField] AnimatorOverrideController animOvController;

    [SerializeField] private float timerAnim1, timerAnim2;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    [Header("Position and scale :")]
    [SerializeField] private float scaleFactor;
    [SerializeField] private Vector3 reposicionamiento;
    #endregion

    #region Encapsulation
    public string UnitName { get => unitName; set => unitName = value; }
    //public int CurrentHealth { get => currentHealth; set => currentHealth = value; }
    public int BaseHealth { get => baseHealth; set => baseHealth = value; }
    public int BaseAttack { get => baseAttack; set => baseAttack = value; }
    public int BaseMagicPower { get => baseMagicPower; set => baseMagicPower = value; }
    public int BaseDefense { get => baseDefense; set => baseDefense = value; }
    public int BaseMagicDefense { get => baseMagicDefense; set => baseMagicDefense = value; }
    public int BaseSpeed { get => baseSpeed; set => baseSpeed = value; }
    public bool IsPlayable { get => isPlayable; set => isPlayable = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }
    public Sprite Sprite { get => sprite; set => sprite = value; }
    public Sprite HudIcon { get => hudIcon; set => hudIcon = value; }
    public Material Material { get => material; set => material = value; }
    public AnimatorOverrideController AnimOvController { get => animOvController; set => animOvController = value; }
    public float TimerAnim1 { get => timerAnim1; set => timerAnim1 = value; }
    public float TimerAnim2 { get => timerAnim2; set => timerAnim2 = value; }
    public float ScaleFactor { get => scaleFactor; set => scaleFactor = value; }
    public Vector3 Reposicionamiento { get => reposicionamiento; set => reposicionamiento = value; }
    #endregion
}
