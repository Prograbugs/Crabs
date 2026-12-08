using UnityEngine;

public class ClickerSnivy : Clicker
{
    private Vector2 _diagonalDirection = (Vector2.up + Vector2.right).normalized;

    protected override void Movement()
    {
        Vector2 newPosition = _rectTransform.anchoredPosition + _diagonalDirection * (Time.deltaTime * _clicker.Speed);
        newPosition = new Vector2(Mathf.Clamp(newPosition.x, -_xLimit, _xLimit), Mathf.Clamp(newPosition.y, -_yLimit, _yLimit));
        _rectTransform.anchoredPosition = newPosition;
    }
}
