using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EncounterManager : MonoBehaviour
{
    [SerializeField] private float encounterTimer = 0;
    [SerializeField] private SceneTransition sceneTr;
    [SerializeField] private PlayerController player;
    void Start()
    {
        encounterTimer = 0;
    }


    void Update()
    {
        encounterTimer += Time.deltaTime;
        if(encounterTimer >= 7)
        {
            int random = Random.Range(0, 3);
            if(random == 0)
            {
                player.SetPlayerPrefs();
                sceneTr.FadeToScene("CombatScene");
                //SceneManager.LoadScene("CombatScene");
            }
            encounterTimer = 0;
        }
    }
}
