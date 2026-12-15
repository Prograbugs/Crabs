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

    [Header("Prefabs")]
    [SerializeField] private GameObject _easyEnemyPrefab;
    [SerializeField] private GameObject _mediumEnemyPrefab;
    [SerializeField] private GameObject _difficultEnemyPrefab;

    [Header("Canvas")]
    [SerializeField] private RectTransform _canvas;

    [Header("Lists")]
    private List<GameObject> _enemies = new List<GameObject>();
    private List<GameObject> _enemiesToCreate = new List<GameObject>();

    [Header("References")]
    private bool _isPlayerAlive = true;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        //for (int i = 0; i < _easyEnemiesQuantity; i++)
        //{
        //    GameObject enemy = Instantiate(_easyEnemyPrefab, _canvas);
        //    enemy.SetActive(false);
        //    _enemies.Add(enemy);
        //}
        //for (int i = 0; i < _mediumEnemiesQuantity; i++)
        //{
        //    GameObject enemy = Instantiate(_mediumEnemyPrefab, _canvas);
        //    enemy.SetActive(false);
        //    _enemies.Add(enemy);
        //}
        //for (int i = 0; i < _difficultEnemiesQuantity; i++)
        //{
        //    GameObject enemy = Instantiate(_difficultEnemyPrefab, _canvas);
        //    enemy.SetActive(false);
        //    _enemies.Add(enemy);
        //}

        if (PlayerInfo.EasyEnemy == true) { _enemiesToCreate.Add(_easyEnemyPrefab); }
        if (PlayerInfo.MediumEnemy == true) { _enemiesToCreate.Add(_mediumEnemyPrefab); }
        if (PlayerInfo.HardEnemy == true) { _enemiesToCreate.Add(_difficultEnemyPrefab); }

        foreach (GameObject enemyToCreate in _enemiesToCreate)
        {
            Clicker clicker = GetComponent<Clicker>();
            if(clicker != null)
            {
                for (int i = 0; i < clicker._clicker._quantityToSpawn; i++)
                {
                    GameObject enemy = Instantiate(enemyToCreate, _canvas);
                    enemy.SetActive(false);
                    _enemies.Add(enemy);
                }
            }
        }

        _mitadX = (_canvas.rect.width / 2) - _padding;
        _mitadY = (_canvas.rect.height / 2) - _padding;

        _enemySpawnPoint = new PositionGeneration(_mitadY, -_mitadY, _mitadX, -_mitadX);
    }

    private void OnEnable()
    {
        EventsBus.OnPlayerDeath += PlayerDeath;
    }

    private void OnDisable()
    {
        EventsBus.OnPlayerDeath -= PlayerDeath;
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
}
