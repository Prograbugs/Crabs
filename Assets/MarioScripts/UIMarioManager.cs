using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIMarioManager : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _pointsText;
    [SerializeField] private TextMeshProUGUI _healthText;

    [Header("Buttons")]
    [SerializeField] private Button _pauseButton;

    [Header("References")]
    private int _maxHealth;

    [Header("Counters")]
    private int _health;
    private int _points;

    private void Awake()
    {
        _points = 0;
        _maxHealth = GameManager.Instance.MaxHealth;
        _health = _maxHealth;

        _pointsText.text = "Points: 0";
        _healthText.text = "Health: " + _health.ToString() + "/" + _maxHealth.ToString();
    }

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(PauseGame);

        EventsBus.OnGetPoints += ChangePoints;
        EventsBus.OnReceiveDamage += ChangeHealth;
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(PauseGame);
        EventsBus.OnGetPoints -= ChangePoints;
        EventsBus.OnReceiveDamage -= ChangeHealth;
    }

    private void ChangePoints(int points)
    {
        _points += points;
        _pointsText.text = "Points: " + _points.ToString();
    }

    private void ChangeHealth(int damage)
    {
        _health -= damage;
        _health = Mathf.Clamp(_health, 0, _maxHealth);
        _healthText.text = "Health: " + _health.ToString() + "/" + _maxHealth.ToString();
    }

    private void PauseGame()
    {
        EventsBus.GamePause();
    }
}
