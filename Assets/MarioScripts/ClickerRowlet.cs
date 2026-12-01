using UnityEngine;

public class ClickerRowlet : Clicker
{
    protected override void Movement()
    {
        this.transform.Translate(Vector3.up * Time.deltaTime * (_speed - 1));
    }
}
