using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeLineSkipper : MonoBehaviour
{
    private MyControlls controlls;

    [SerializeField] SceneTransition st;
    [SerializeField] DataCombatSettings dataCombatsettings;

    private void OnEnable()
    {
        controlls = new MyControlls();
        controlls.MainMenuControlls.Enable();

        controlls.MainMenuControlls.GoBack.started += GoBack_started;
    }

    private void GoBack_started(InputAction.CallbackContext obj)
    {
        if(dataCombatsettings.SceneIndex == 1)
        {
            st.FadeToScene("CombatScene");
        }
        else if(dataCombatsettings.SceneIndex == 2)
        {
            st.FadeToScene("ForestWorld");
        }
        else if(dataCombatsettings.SceneIndex == 4)
        {
            st.FadeToScene("CombatScene");
        }
        else if(dataCombatsettings.SceneIndex == 5)
        {
            st.FadeToScene("SnowWorld");
        }
        else if(dataCombatsettings.SceneIndex == 7)
        {
            st.FadeToScene("CombatScene");
        }
        else if(dataCombatsettings.SceneIndex == 8)
        {
            st.FadeToScene("SnowWorldRed_WEIRD");
        }
        else if(dataCombatsettings.SceneIndex == 10)
        {
            st.FadeToScene("CombatScene");
        }
    }

    private void OnDisable()
    {
        controlls.MainMenuControlls.GoBack.started -= GoBack_started;
    }
}
