using UnityEngine;

public class Hurt : MonoBehaviour
{
    Animator animator;
    [SerializeField] AnimationClip hurt;
    [SerializeField] Collider swingCollider;
    private Enemy_Punches punches;

    void Awake()
    {
        animator = GetComponent<Animator>();
        punches = GetComponent<Enemy_Punches>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Punch"))
        {
            animator.SetTrigger("Hurt");
            swingCollider.enabled = false;
            punches.moveSpeed = 0;
            Invoke("RestoreSpeed", hurt.length);
        }
        else
        {
            swingCollider.enabled = true;

        }
    }

    private void RestoreSpeed()
    {
        punches.moveSpeed = punches.defaultSpeed;
    }
}