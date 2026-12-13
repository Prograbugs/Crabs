using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIMarioManager : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _pointsText;
    [SerializeField] private TextMeshProUGUI _lifeText;

    [Header("Counters")]
    private int _points;

    private void Awake()
    {
        _points = 0;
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
        _pointsText.text = _points.ToString();
    }

    private void ChangeLife(int damage)
    {

    }
}
