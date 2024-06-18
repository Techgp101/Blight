using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (menuName = "GameManager")]
public class GameManagerSO : ScriptableObject
{
    public event Action InteractionEnded;

    public event Action<string> ObjectCanvasShowed;

    public event Action<ItemSO> ItemObtained;

    public event Action<int> TalkIndex;

    public void EndOfInteraction()
    {
        InteractionEnded?.Invoke();
        Debug.Log("Accion terminada evento GMSO");
    }

    public void ShowObjectCanvas(string text)
    {
        ObjectCanvasShowed?.Invoke(text);
    }

    public void ObtainItem(ItemSO item)
    {
        ItemObtained?.Invoke(item);
    }

    public void IndexTalk(int index)
    {
        TalkIndex?.Invoke(index);
    }

}
