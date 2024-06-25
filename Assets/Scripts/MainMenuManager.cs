using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    private MyControlls controlls;

    [SerializeField] private int index1 = 0;

    [SerializeField] private bool inMenu1 = false;

    [SerializeField] private GameObject[] arrayButtonsMainMenu = new GameObject[5];
    [SerializeField] private Image menuPointer;

    [SerializeField] private SceneTransition sT;
    [SerializeField] private DataControllerSO dataCtrl;
    [SerializeField] private ControladorDatosJuego ctrlDatosJuego;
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
        MovePointer();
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
        MovePointer();
    }

    private void MoveDown_started(InputAction.CallbackContext obj)
    {
        index1++;
        if(index1 > arrayButtonsMainMenu.Length - 1)
        {
            index1 = 0;
        }
        MovePointer();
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
                    NewGameReset();
                    sT.FadeToScene("CampfireScene");
                    break;

                case 1:
                    // Load Game Button
                    ctrlDatosJuego.CargarDatos();
                    if(ctrlDatosJuego.ExtraBool)
                    {
                        StartCoroutine(LoadGameFunciton());
                    }
                    break;

                case 2:
                    //Exit Game Button
                    Application.Quit();
                    break;

                default: break;
            }
        }
    }

    void MovePointer()
    {
        menuPointer.rectTransform.position = arrayButtonsMainMenu[index1].transform.position + new Vector3(-300, -5, 0);
    }

    void NewGameReset()
    {
        dataCtrl.HaveBeenInForest = false;
        dataCtrl.HaveBeenInSnow = false;
        dataCtrl.HaveBeenInRedSnow = false;
    }

    IEnumerator LoadGameFunciton()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        if(dataCtrl.CurrentPlayerZone == 3)
        {
            sT.FadeToScene("ForestWorld");
        }
        else if(dataCtrl.CurrentPlayerZone == 6)
        {
            sT.FadeToScene("SnowWorld");
        }
        else if(dataCtrl.CurrentPlayerZone == 9)
        {
            sT.FadeToScene("SnowWorldRed_WEIRD");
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
