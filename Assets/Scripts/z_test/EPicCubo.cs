using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EPicCubo : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private UnitSO lobo;

    [SerializeField] string name2;
    [SerializeField] int hp;
    [SerializeField] int attackStat;

    [SerializeField] List<AbilitySO> abilitiesList;
    void Start()
    {
        name2 = lobo.UnitName;
       // hp = lobo.CurrentHealth;
       // attackStat = lobo.CurrentAttack;
        abilitiesList = lobo.AbilitiesList;
        Debug.Log(lobo.AbilitiesList[1].AbilityName);
    }

    private void Update()
    {
        //attackStat = lobo.CurrentAttack;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //lobo.OnAction();
        }
    }

    // Update is called once per frame

}
