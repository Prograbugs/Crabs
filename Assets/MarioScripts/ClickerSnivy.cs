using UnityEngine;

public class ClickerSnivy : Clicker
{
    protected override void Movement()
    {
        this.transform.Translate(Vector3.down * Time.deltaTime * _speed);
    }
}
