using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EncounterManager : MonoBehaviour
{
    //[SerializeField] private float encounterTimer = 0;
    [SerializeField] private SceneTransition sceneTr;
    [SerializeField] private PlayerController player;

    [SerializeField] private GameManagerSO gmSO;
    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    void Start()
    {
        //encounterTimer = 0;
    }


    void Update()
    {
        //encounterTimer += Time.deltaTime;
        //if(encounterTimer >= 7)
        //{
        //    int random = Random.Range(0, 3);
        //    if(random == 0)
        //    {
        //        GetComponentInParent<PlayerController>().CanMove = false;

        //        GetComponentInParent<PlayerController>().DataCtrlSO.PlayerPosition = GetComponentInParent<PlayerController>().transform.position;

        //        sceneTr.FadeToScene("CombatScene");
        //    }
        //    encounterTimer = 0;
        //}
        if(Input.GetKeyDown(KeyCode.J))
        {
            //GetComponentInParent<PlayerController>().CanMove = false;

            GetComponentInParent<PlayerController>().DataCtrlSO.PlayerPosition = GetComponentInParent<PlayerController>().transform.position;

            List<ItemSO> auxList = GetComponent<InventorySistem>().CombatItems;

            player.DataCtrlSO.CombatItemsListData = auxList;

            sceneTr.FadeToScene("CombatScene");
        }
    }
}
