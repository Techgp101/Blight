using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EncounterManager : MonoBehaviour
{
    [SerializeField] private float encounterTimer = 0;
    void Start()
    {
        encounterTimer = 0;
    }


    void Update()
    {
        encounterTimer += Time.deltaTime;
        if(encounterTimer >= 10)
        {
            int random = Random.Range(0, 3);
            if(random == 0)
            {
                SceneManager.LoadScene("CombatScene");
            }
            encounterTimer = 0;
        }
    }
}
