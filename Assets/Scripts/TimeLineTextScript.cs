using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimeLineTextScript : MonoBehaviour
{
    TMP_Text thisText;
    [SerializeField] float textSpeed;
    void Start()
    {
        thisText = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     IEnumerator ChangeLongText(string textToSay)
    {
        //thisText.text = textToSay;
        char[] caracteresSeparados = textToSay.ToCharArray();

        thisText.text = string.Empty;

        for(int i = 0; i < caracteresSeparados.Length; i++)
        {
            thisText.text += caracteresSeparados[i];
            yield return new WaitForSeconds(textSpeed);
        }
    }

    public void ChangeLongTextCheat(string _text)
    {
        StartCoroutine(ChangeLongText(_text));
    }

    public void ChangeNameText(string _text)
    {
        thisText.text = _text;
    }

    public void LoadCombatSceneFromCampfire()
    {
        SceneManager.LoadScene("CombatScene");
    }
}
