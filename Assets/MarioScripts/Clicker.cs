using UnityEngine;
using UnityEngine.UI;

public abstract class Clicker : MonoBehaviour
{
    [SerializeField] ClickerSO _clicker;

    [SerializeField] internal float _waitTime;
    private float _timer;

    [SerializeField] protected float _speed = 5;

    [SerializeField] private Button _button;

    private void Awake()
    {
        Image buttonImage = GetComponent<Image>();
        buttonImage.sprite = _clicker.Sprite;
        _button.image = buttonImage;
    }

    private void OnEnable()
    {
        _timer = 0f;
        _button.onClick.AddListener(Clicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(Clicked);
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if(_timer >= _clicker.TimeToDespawn) { NotClicked(); }
    }

    private void NotClicked()
    {
        GameManager.Instance.ReduceHealth(_clicker.LifeReduction);
        EventsBus.ClickerGoesInactive();
        this.gameObject.SetActive(false);
    }

    private void Clicked()
    {
        EventsBus.GetPoints(_clicker.Points);
        EventsBus.ClickerGoesInactive();
        this.gameObject.SetActive(false);
    }

    protected virtual void Movement()
    {

    }
}
