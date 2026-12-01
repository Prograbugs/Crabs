using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private int _maxHealth = 15;
    public int Health { get; private set; } = 10;

    private void Awake()
    {
        Instance = this;
    }

    public void ReduceHealth(int lifeReduction)
    {
        Health -= lifeReduction;
        Health = Mathf.Clamp(Health, 0, _maxHealth);
        Debug.Log(Health);
    }
}
