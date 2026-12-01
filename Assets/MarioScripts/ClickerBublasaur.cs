using UnityEngine;

public class ClickerBulbasaur : Clicker
{
    protected override void Movement()
    {
        this.transform.Translate(Vector3.right * Time.deltaTime * 1);
    }
}
