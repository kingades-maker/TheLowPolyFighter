using UnityEngine;

public class Enemy_Punches : MonoBehaviour
{
    [SerializeField] Collider jabHitBox;
    [SerializeField] GameObject Player;
    [SerializeField] float sightRange;
    [SerializeField] float punchRange;
    bool canAttack = true;
    Animator animator;
    [SerializeField] Animator playerAnimator;
    public float moveSpeed;
    public float defaultSpeed;
    Rigidbody rb;
   
    void Awake()
    {
        if (jabHitBox == null) jabHitBox = GetComponent<Collider>();
        jabHitBox.enabled = false; // off until the punch starts

      

    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        defaultSpeed = moveSpeed;
    }

    private void Update()
    {
        Vector3 toPlayer = Player.transform.position - transform.position;
        float distanceToPlayer = toPlayer.magnitude;
        if(distanceToPlayer <= sightRange)
        {
            animator.SetBool("Alerted", true);
            
            rb.linearVelocity = toPlayer.normalized * moveSpeed;
            canAttack = true;

            if (distanceToPlayer < punchRange && canAttack)
            {
             
                animator.SetBool("canSwing", true);
               
            }
            else
            {
                animator.SetBool("canSwing", false);
            }
        }
        else
        {
            animator.SetBool("Alerted", false);
        }
    }

    public void EnableHitBox()
    {
        jabHitBox.enabled = true;
       
    }

    public void DisableHitBox()
    {
        jabHitBox.enabled = false;
      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerAnimator.SetTrigger("Hurt");
        }
    }
}
