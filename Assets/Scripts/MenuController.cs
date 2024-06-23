using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Reflection;

public class MenuController : MonoBehaviour
{

    private MyControlls controlls;

    [SerializeField] private int menuOptionIndex;

    [SerializeField] private RectTransform[] menuButtons = new RectTransform[6];

    [SerializeField] private Image pointerImage;

    [SerializeField] private ControladorDatosJuego controladorDatosJuego;
    [SerializeField] private SceneTransition st;

    private void OnEnable()
    {
        controlls = new MyControlls();

        controlls.GameplayOoCMenu.Enable();

        controlls.GameplayOoCMenu.MenuSelection.started += MenuSelection_started;
        controlls.GameplayOoCMenu.MoveMenuUp.performed += MoveMenuUp_performed;
        controlls.GameplayOoCMenu.MoveMenuDown.performed += MoveMenuDown_performed;
        menuOptionIndex = 0;

        pointerImage.rectTransform.position = menuButtons[menuOptionIndex].transform.position + new Vector3(1, 0, 0) * -200;
    }



    private void MenuSelection_started(InputAction.CallbackContext obj)
    {
        if(menuOptionIndex == 0)
        {
            controladorDatosJuego.GuardarDatos();
        }
        else if(menuOptionIndex == 1)
        {
            st.FadeToScene("MainMenuScene");
        }
        else
        {
            Application.Quit();
        }
    }
    private void MoveMenuUp_performed(InputAction.CallbackContext obj)
    {
        MovePointerUp(pointerImage, menuButtons);
    }
    private void MoveMenuDown_performed(InputAction.CallbackContext obj)
    {
        MovePointerDown(pointerImage, menuButtons);
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void MovePointerUp(Image pointer, RectTransform[] buttons)
    {
        menuOptionIndex--;

        if(menuOptionIndex < 0)
        {
            menuOptionIndex = buttons.Length - 1;
        }

        pointer.rectTransform.position = buttons[menuOptionIndex].transform.position + new Vector3(1, 0, 0) * -200;
    }

    void MovePointerDown(Image pointer, RectTransform[] buttons)
    {
        menuOptionIndex++;

        if(menuOptionIndex > buttons.Length - 1)
        {
            menuOptionIndex = 0;
        }

        pointer.rectTransform.position = buttons[menuOptionIndex].transform.position + new Vector3(1, 0, 0) * -200;
    }

    private void OnDisable()
    {
        controlls.GameplayOoCMenu.MenuSelection.started -= MenuSelection_started;
        controlls.GameplayOoCMenu.MoveMenuUp.performed -= MoveMenuUp_performed;
        controlls.GameplayOoCMenu.MoveMenuDown.performed -= MoveMenuDown_performed;
    }
}
