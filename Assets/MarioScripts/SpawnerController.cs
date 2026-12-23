using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    private float _timer = 0;
    [SerializeField] private float _timeToWait;
    private void Update()
    {
        if (SpawnManager.Instance == null) return;

        _timer += Time.deltaTime;
        if(_timer >= _timeToWait)
        {
            SpawnManager.Instance.SpawnEnemy();
            _timer = 0;
        }
    }
}
