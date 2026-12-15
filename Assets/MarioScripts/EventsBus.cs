using System;
using UnityEditor;
using UnityEngine;

public static class EventsBus
{
    #region Events
    public static event Action OnContinue;
    public static event Action OnGamePause;
    public static event Action OnPlayerDeath;
    public static event Action OnClickerInactive;
    public static event Action<int> OnGetPoints;
    public  static event Action<int> OnReceiveDamage;
    #endregion

    #region EventCall
    public static void Continue() { OnContinue?.Invoke(); }
    public static void GamePause() { OnGamePause?.Invoke(); }
    public static void PlayerDeath() { OnPlayerDeath?.Invoke(); }
    public static void ClickerGoesInactive() { OnClickerInactive?.Invoke(); }
    public static void GetPoints(int points) { OnGetPoints?.Invoke(points); }
    public static void ReduceLife(int damage) { OnReceiveDamage?.Invoke(damage); }
    #endregion
}
