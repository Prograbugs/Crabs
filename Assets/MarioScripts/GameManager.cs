using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int MaxHealth { get; private set; } = 10;
    private int _health;

    private void Awake()
    {
        if(Instance == null) { Instance = this; }
        else { Destroy(this.gameObject); }

        _health = MaxHealth;
    }

    private void OnEnable()
    {
        EventsBus.OnReceiveDamage += ReduceHealth;
    }

    private void OnDisable()
    {
        EventsBus.OnReceiveDamage -= ReduceHealth;
    }

    public void ReduceHealth(int lifeReduction)
    {
        _health -= lifeReduction;
        _health = Mathf.Clamp(_health, 0, MaxHealth);
        Debug.Log(_health);

        if (_health <= 0) { EventsBus.PlayerDeath(); }
    }
}
