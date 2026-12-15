using UnityEngine;

[System.Serializable]
public class PlayerInfo
{
    [Header("Crabs")]
    public int VictoriasTotales = 0;
    public int DerrotasTotales = 0;

    [Header("Minigame")]
    public static bool EasyEnemy = true;
    public static bool MediumEnemy = true;
    public static bool HardEnemy = true;
    public static bool HealingEnemy = false;
    public static bool StandingEnemy = false;
    public static bool FastEnemy = false;
    public static bool SlowEnemy = false;
    public static bool DeathliestEnemy = false;
    public static bool BigPointsdEnemy = false;
}