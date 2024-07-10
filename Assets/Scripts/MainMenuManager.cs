using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    private MyControlls controlls;

    [SerializeField] private int index1 = 0, index2 = 0, index3 = 0, index4 = 0;

    [SerializeField] private bool inMenu1 = false, inMenu2 = false, inMenu3 = false, inMenu4 = false;

    [SerializeField] private GameObject[] arrayButtonsMainMenu = new GameObject[5];
    [SerializeField] private GameObject[] arrayButtonsMainMenu2 = new GameObject[2];
    [SerializeField] private Image menuPointer, menuPointer2;

    [SerializeField] private GameObject[] tutoPanels1 = new GameObject[2];
    [SerializeField] private GameObject[] tutoPanels2 = new GameObject[4];

    [SerializeField] private GameObject panel0, panel1, panel2, panel3;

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
        controlls.MainMenuControlls.MoveLeft.started += MoveLeft_started;
        controlls.MainMenuControlls.MoveRight.started += MoveRight_started;
    }

    private void MoveRight_started(InputAction.CallbackContext obj)
    {
        if(inMenu3)
        {
            tutoPanels1[index3].SetActive(false);
            index3++;
            if(index3 > tutoPanels1.Length -1)
            {
                index3--;
            }
            tutoPanels1[index3].SetActive(true);
        }
        if(inMenu4)
        {
            tutoPanels2[index4].SetActive(false);
            index4++;
            if(index4 > tutoPanels2.Length - 1)
            {
                index4--;
            }
            tutoPanels2[index4].SetActive(true);
        }
    }

    private void MoveLeft_started(InputAction.CallbackContext obj)
    {
        if (inMenu3)
        {
            tutoPanels1[index3].SetActive(false);
            index3--;
            if (index3 < 0)
            {
                index3++;
            }
            tutoPanels1[index3].SetActive(true);
        }
        if (inMenu4)
        {
            tutoPanels2[index4].SetActive(false);
            index4--;
            if(index4 < 0)
            {
                index4++;
            }
            tutoPanels2[index4].SetActive(true);
        }
    }

    private void Start()
    {
        inMenu1 = true;
        inMenu2 = false;
        MovePointer();
    }

    private void Interact_started(InputAction.CallbackContext obj)
    {
        if(inMenu2)
        {
            PressSpaceMenu2();
        }
        if(inMenu1)
        {
            PressSpaceMenu();
        }
    }

    private void MoveUp_started(InputAction.CallbackContext obj)
    {
        if(inMenu1)
        {
            index1--;
            if(index1 < 0)
            {
                index1 = arrayButtonsMainMenu.Length - 1;
            }
            MovePointer();
        }
        if(inMenu2)
        {
            index2--;
            if(index2 < 0)
            {
                index2 = arrayButtonsMainMenu2.Length - 1;
            }
            MovePointer2();
        }
    }

    private void MoveDown_started(InputAction.CallbackContext obj)
    {
        if(inMenu1)
        {
            index1++;
            if(index1 > arrayButtonsMainMenu.Length - 1)
            {
                index1 = 0;
            }
            MovePointer();
        }
        if(inMenu2)
        {
            index2++;
            if(index2 > arrayButtonsMainMenu2.Length - 1)
            {
                index2 = 0;
            }
            MovePointer2();
        }
    }

    private void GoBack_started(InputAction.CallbackContext obj)
    {
        if (inMenu2)
        {
            panel0.SetActive(true);
            panel1.SetActive(false);
            inMenu1= true;
            inMenu2= false;
        }
        if (inMenu3)
        {
            panel1.SetActive(true);
            panel2.SetActive(false);
            inMenu3 = false;
            inMenu2 = true;
        }
        if(inMenu4)
        {
            panel1.SetActive(true);
            panel3.SetActive(false);
            inMenu4 = false;
            inMenu2= true;
        }
    }

    void PressSpaceMenu()
    {
        if(inMenu1)
        {
            switch(index1)
            {
                case 0:
                    inMenu1= false;
                    inMenu2= true;
                    panel0.SetActive(false);
                    panel1.SetActive(true);
                    MovePointer2();
                    break;

                case 1:
                    //New Game Button
                    NewGameReset();
                    sT.FadeToScene("CampfireScene");
                    break;

                case 2:
                    // Load Game Button
                    ctrlDatosJuego.CargarDatos();
                    if(ctrlDatosJuego.ExtraBool)
                    {
                        StartCoroutine(LoadGameFunciton());
                    }
                    break;

                case 3:
                    //Exit Game Button
                    Application.Quit();
                    break;

                default: break;
            }
        }
        
    }

    void PressSpaceMenu2()
    {
        if (inMenu2)
        {
            switch (index2)
            {
                case 0:
                    panel1.SetActive(false);
                    panel2.SetActive(true);
                    inMenu2 = false;
                    inMenu3 = true;
                    break;
                case 1:
                    panel1.SetActive(false);
                    panel3.SetActive(true);
                    inMenu2 = false;
                    inMenu4 = true;
                    break;
                default:
                    break;
            }
        }
    }

    void MovePointer()
    {
        menuPointer.rectTransform.position = arrayButtonsMainMenu[index1].transform.position + new Vector3(-300, -5, 0);
    }
    void MovePointer2()
    {
        menuPointer2.rectTransform.position = arrayButtonsMainMenu2[index2].transform.position + new Vector3(-300, -5, 0);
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
        controlls.MainMenuControlls.MoveLeft.started -= MoveLeft_started;
        controlls.MainMenuControlls.MoveRight.started -= MoveRight_started;
    }
}
