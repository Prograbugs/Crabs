using UnityEngine;

public class ClickerBulbasaur : Clicker
{
    protected override void Movement()
    {
        Vector2 newPosition = _rectTransform.anchoredPosition + Vector2.right * (Time.deltaTime * _clicker.Speed);
        newPosition = new Vector2(Mathf.Clamp(newPosition.x, -_xLimit, _xLimit), Mathf.Clamp(newPosition.y, -_yLimit, _yLimit));
        _rectTransform.anchoredPosition = newPosition;
    }
}
