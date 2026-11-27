using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    [SerializeField] Collider jabHitBox;
    [SerializeField] Collider crossHitBox;

    void Awake()
    {
        if (jabHitBox == null) jabHitBox = GetComponent<Collider>();
        jabHitBox.enabled = false; // off until the punch starts

        if(crossHitBox == null) crossHitBox = GetComponent<Collider>();
        crossHitBox.enabled = false;

    }

    public void EnableHitBox()
    {
        jabHitBox.enabled = true;
        crossHitBox.enabled= true;
    }

    public void DisableHitBox()
    {
        jabHitBox.enabled = false;
        crossHitBox.enabled = false;
    }
}