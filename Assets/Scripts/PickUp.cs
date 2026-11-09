using UnityEngine;

public class PickUp : MonoBehaviour
{
    public virtual void Picked()
    {
        Debug.Log("Podniosłem");
        Destroy(this.gameObject);
    }
}