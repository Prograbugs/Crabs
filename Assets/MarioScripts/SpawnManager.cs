using NUnit.Framework.Constraints;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEditor.Build.Content;
using System.Security.Cryptography;
using UnityEngine.UIElements;
using System.Linq;

public class SpawnManager : MonoBehaviour
{
    [Header("Instance")]
    public static SpawnManager Instance;

    [Header("Spawn Positions")]
    [SerializeField] private float _padding = 50f;
    private float _mitadX;
    private float _mitadY;
    private PositionGeneration _enemySpawnPoint;

    [Header("Enemies Quantities To Spawn")]
    [SerializeField] private int _easyEnemiesQuantity = 10;
    [SerializeField] private int _mediumEnemiesQuantity = 7;
    [SerializeField] private int _hardEnemiesQuantity = 5;
    [SerializeField] private int _healingEnemyQuantity = 1;
    [SerializeField] private int _standingEnemiesQuantity = 3;
    [SerializeField] private int _fastEnemiesQuantity = 2;
    [SerializeField] private int _slowEnemiesQuantity = 6;
    [SerializeField] private int _deathliestEnemyQuantity = 1;
    [SerializeField] private int _bigPointsEnemiesQuantity = 1;

    [Header("Prefabs")]
    [SerializeField] private GameObject _easyEnemyPrefab;
    [SerializeField] private GameObject _mediumEnemyPrefab;
    [SerializeField] private GameObject _hardEnemyPrefab;
    [SerializeField] private GameObject _healingEnemyPrefab;
    [SerializeField] private GameObject _standingEnemyPrefab;
    [SerializeField] private GameObject _fastEnemyPrefab;
    [SerializeField] private GameObject __slowEnemyPrefab;
    [SerializeField] private GameObject _deathliestEnemyPrefab;
    [SerializeField] private GameObject _bigPointsEnemyPrefab;

    [Header("Canvas")]
    [SerializeField] private RectTransform _canvas;

    [Header("Lists")]
    private List<GameObject> _enemies = new List<GameObject>();
    private List<GameObject> _activeEnemies = new List<GameObject>();

    [Header("References")]
    private bool _isPlayerAlive = true;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        if (PlayerInfo.EasyEnemy == true) { InstantiateEnemy(_easyEnemyPrefab, _easyEnemiesQuantity); }
        if (PlayerInfo.MediumEnemy == true) { InstantiateEnemy(_mediumEnemyPrefab, _mediumEnemiesQuantity); }
        if (PlayerInfo.HardEnemy == true) { InstantiateEnemy(_hardEnemyPrefab, _hardEnemiesQuantity); }

        _mitadX = (_canvas.rect.width / 2) - _padding;
        _mitadY = (_canvas.rect.height / 2) - _padding;

        _enemySpawnPoint = new PositionGeneration(_mitadY, -_mitadY, _mitadX, -_mitadX);
    }

    private void OnEnable()
    {
        EventsBus.OnPlayerDeath += PlayerDeath;
        EventsBus.OnGamePause += GamePause;
    }

    private void OnDisable()
    {
        EventsBus.OnPlayerDeath -= PlayerDeath;
        EventsBus.OnGamePause -= GamePause;
    }

    public void SpawnEnemy()
    {
        if (_isPlayerAlive)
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

    private void PlayerDeath()
    {
        _isPlayerAlive = false;
        for (int i = 0; i < _enemies.Count; i ++)
        {
            if (_enemies[i].activeInHierarchy) { _enemies[i].SetActive(false); }
        }
    }

    private void InstantiateEnemy(GameObject prefab, int quantityToSpawn)
    {
        for (int i = 0; i < quantityToSpawn; i++)
        {
            GameObject enemy = Instantiate(prefab, _canvas);
            enemy.SetActive(false);
            _enemies.Add(enemy);
        }
    }

    private void GamePause()
    {
        for (int i = 0; i < _enemies.Count(); i++)
        {
            if (_enemies[i].activeInHierarchy)
            {
                _activeEnemies.Add(_enemies[i]);
                _enemies[i].SetActive(false);
            }
        }
    }

    private void GameContinue()
    {

    }
}
