using UnityEngine;

public class Freeze : PickUp
{
    public int freezeTime = 10;
    public override void Picked()
    {
        GameManager.gameManager.FreezeTime(freezeTime);
        Destroy(this.gameObject);
    }

    void Update()
    {
        Rotation();
    }
}