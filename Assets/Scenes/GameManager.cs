using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameManager")]
public class GameManager : ScriptableObject
{
    [SerializeField] private int score;
    [SerializeField] public int VIDAS;
    public event Action OnPlayerDamaged;

    public void ActualizarPuntuacion(int scoreNUevo)
    {
        score += scoreNUevo;
    }
    public void PlayerDanhado()
    {
        OnPlayerDamaged?.Invoke();
    }
}
