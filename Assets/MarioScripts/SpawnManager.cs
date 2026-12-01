using NUnit.Framework.Constraints;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEditor.Build.Content;
using System.Security.Cryptography;

public class SpawnManager : MonoBehaviour
{
    [Header("Instance")]
    public static SpawnManager Instance;

    [Header("Spawn Positions")]
    [SerializeField] private float _padding = 50f;
    private float _mitadX;
    private float _mitadY;
    private PositionGeneration _enemySpawnPoint;

    [Header("Prefabs")]
    [SerializeField] private GameObject _easyEnemyPrefab;
    [SerializeField] private GameObject _mediumEnemyPrefab;
    [SerializeField] private GameObject _difficultEnemyPrefab;

    [Header("Enemy To Spawn")]
    private int _easyEnemiesQuantity = 10;
    private int _mediumEnemiesQuantity = 5;
    private int _difficultEnemiesQuantity = 2;

    [Header("Canvas")]
    [SerializeField] private RectTransform _canvas;

    private List<GameObject> _enemies = new List<GameObject>();

    [Header("References")]
    private bool _canSpawn = true;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        DontDestroyOnLoad(gameObject);
        for (int i = 0; i < _easyEnemiesQuantity; i++) 
        {
            GameObject enemy = Instantiate(_easyEnemyPrefab, _canvas);
            enemy.SetActive(false);
            _enemies.Add(enemy); 
        }
        for (int i = 0; i < _mediumEnemiesQuantity; i++) 
        {
            GameObject enemy = Instantiate(_mediumEnemyPrefab, _canvas);
            enemy.SetActive(false);
            _enemies.Add(enemy); 
        }
        for (int i = 0; i < _difficultEnemiesQuantity; i++) 
        {
            GameObject enemy = Instantiate(_difficultEnemyPrefab, _canvas);
            enemy.SetActive(false);
            _enemies.Add(enemy); 
        }

        _mitadX = (_canvas.rect.width / 2) - _padding;
        _mitadY = (_canvas.rect.height / 2) - _padding;

        _enemySpawnPoint = new PositionGeneration(_mitadY, -_mitadY, _mitadX, -_mitadX);
    }

    public void SpawnEnemy()
    {
        if(GameManager.Instance.Health > 0)
        {
            int index = Random.Range(0, _enemies.Count - 1);
            if (_enemies[index].activeInHierarchy) return; 
            Vector2 position = _enemySpawnPoint.GetPosition();
            _enemies[index].SetActive(true);
            RectTransform rectTransform = _enemies[index].GetComponent<RectTransform>();
            rectTransform.anchoredPosition = position;
            Clicker enemyClicker = _enemies[index].GetComponent<Clicker>();
        }
    }
}
