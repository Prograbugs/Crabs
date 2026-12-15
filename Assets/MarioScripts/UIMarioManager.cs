using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIMarioManager : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _pointsText;
    [SerializeField] private TextMeshProUGUI _lifeText;

    [Header("References")]
    private int _maxLife;

    [Header("Counters")]
    private int _life;
    private int _points;

    private void Awake()
    {
        _points = 0;
        _maxLife = GameManager.Instance.MaxHealth;
        _life = _maxLife;
    }

    private void OnEnable()
    {
        EventsBus.OnGetPoints += ChangePoints;
    }

    private void OnDisable()
    {
        EventsBus.OnGetPoints -= ChangePoints;
    }

    private void ChangePoints(int points)
    {
        _points += points;
        _pointsText.text = "Points: " + _points.ToString();
    }

    private void ChangeLife(int damage)
    {
        _life -= damage;
        _life = Mathf.Clamp(_life, 0, _maxLife);
        _lifeText.text = "Life: " + _life.ToString() + "/" + _maxLife.ToString();
    }
}
