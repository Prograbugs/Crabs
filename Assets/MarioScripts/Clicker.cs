using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

public abstract class Clicker : MonoBehaviour
{
    [Header("Components")]
    protected RectTransform _rectTransform;
    [SerializeField] private Button _button;

    [Header("References")]
    public int QuantityToSpawn {  get; private set; }
    [SerializeField] private float _padding = 0;
    private RectTransform _canvasParent;

    [Header("ScriptableObject")]
    [SerializeField] protected ClickerSO _clicker;

    [Header("Controllers")]
    private float _timer;
    protected float _xLimit;
    protected float _yLimit;
    [SerializeField] internal float _waitTime;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasParent = GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        _xLimit = (_canvasParent.rect.width / 2) - _padding;
        _yLimit = (_canvasParent.rect.height / 2) - _padding;

        if( _clicker != null )
        {
            Image buttonImage = GetComponent<Image>();
            buttonImage.sprite = _clicker.Sprite;
            _button.image = buttonImage;
        }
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

        Movement();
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
