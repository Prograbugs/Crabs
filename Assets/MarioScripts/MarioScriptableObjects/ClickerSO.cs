using UnityEngine;

[CreateAssetMenu(fileName = "ClickerSO", menuName = "Scriptable Objects/ClickerSO")]
public class ClickerSO : ScriptableObject
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private int _points;
    [SerializeField] private int _lifeReduction;
    [SerializeField] private float _timeToDespawn;
    [SerializeField] private float _speed;

    public Sprite Sprite { get { return _sprite; } }
    public int Points { get { return _points; } }
    public int LifeReduction { get { return _lifeReduction; } }
    public float TimeToDespawn { get { return _timeToDespawn; } }
    public float Speed { get { return _speed; } }
}
