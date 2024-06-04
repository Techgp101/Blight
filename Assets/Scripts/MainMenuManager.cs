using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    private MyControlls controlls;

    [SerializeField] private int index1 = 0;

    [SerializeField] private bool inMenu1 = false;

    [SerializeField] private GameObject[] arrayButtonsMainMenu = new GameObject[5];
    private void OnEnable()
    {
        controlls = new MyControlls();

        controlls.MainMenuControlls.Enable();

        controlls.MainMenuControlls.Interact.started += Interact_started;
        controlls.MainMenuControlls.GoBack.started += GoBack_started;
        controlls.MainMenuControlls.MoveDown.started += MoveDown_started;
        controlls.MainMenuControlls.MoveUp.started += MoveUp_started;
    }

    private void Start()
    {
        inMenu1 = true;
    }

    private void Interact_started(InputAction.CallbackContext obj)
    {
        PressSpaceMenu();
    }

    private void MoveUp_started(InputAction.CallbackContext obj)
    {
        index1--;
        if(index1 < 0)
        {
            index1 = arrayButtonsMainMenu.Length - 1;
        }
    }

    private void MoveDown_started(InputAction.CallbackContext obj)
    {
        index1++;
        if(index1 > arrayButtonsMainMenu.Length - 1)
        {
            index1 = 0;
        }
    }

    private void GoBack_started(InputAction.CallbackContext obj)
    {

    }

    void PressSpaceMenu()
    {
        if(inMenu1)
        {
            switch(index1)
            {
                case 0:
                    //New Game Button
                    break;

                case 1:
                    // Load Game Button
                    break;

                case 2:
                    //Settings Button
                    break;

                case 3:
                    //Credits Button
                    break;

                case 4:
                    //Exit Game Button
                    Application.Quit();
                    break;

                default: break;
            }
        }
    }


    private void OnDisable()
    {
        controlls.MainMenuControlls.Interact.started -= Interact_started;
        controlls.MainMenuControlls.GoBack.started -= GoBack_started;
        controlls.MainMenuControlls.MoveDown.started -= MoveDown_started;
        controlls.MainMenuControlls.MoveUp.started -= MoveUp_started;
    }
}
