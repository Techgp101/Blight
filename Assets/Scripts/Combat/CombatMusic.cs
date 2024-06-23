using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatMusic : MonoBehaviour
{
    AudioSource music;
    private int currentZone;
    [SerializeField] private int index;
    [SerializeField] DataCombatSettings combatSettings;
    [SerializeField] AudioClip combatTownMusic, combatMolinoMusic, combatSnowMusic, combatRedSnowMusic, bossMusic;
    void Start()
    {
        currentZone = combatSettings.SceneIndex;
        music= GetComponent<AudioSource>();

        SetUpCombatMusic();
        
        music.Play();
    }

    void SetUpCombatMusic()
    {
        if (currentZone == 1)
        {
            music.clip = combatTownMusic;
            if (index == 0)
            {

            }
            else if (index == 1)
            {
                music.volume = 0.5f;
            }
        }
        else if (currentZone == 3)
        {
            music.clip = combatTownMusic;
            if (index == 0)
            {

            }
            else if (index == 1)
            {
                music.volume = 0.5f;
            }
        }
        else if (currentZone == 4)
        {
            music.clip = combatMolinoMusic;
            if (index == 0)
            {

            }
            else if (index == 1)
            {

            }
        }
        else if (currentZone == 6)
        {
            music.clip = combatSnowMusic;
            if (index == 0)
            {

            }
            else if (index == 1)
            {

            }
        }
        else if (currentZone == 7)
        {
            music.clip = combatSnowMusic;
            if (index == 0)
            {
                music.pitch = 1.2f;
            }
            else if (index == 1)
            {
                music.pitch = 1.2f;
            }
        }
        else if (currentZone == 9)
        {
            music.clip = combatRedSnowMusic;
            if (index == 0)
            {

            }
            else if (index == 1)
            {
                music.volume = 0.5f;
            }
        }
        else if (currentZone == 10)
        {
            music.clip = bossMusic;
            if (index == 0)
            {
                
            }
            else if(index == 1)
            {
                
            }
        }
        else
        {
            music.clip = combatTownMusic;
            if (index == 0)
            {

            }
            else if (index == 1)
            {
                music.volume = 0.5f;
            }
        }
    }
}
