using UnityEngine;
using UnityEngine.InputSystem;

public class Fight_Stance : MonoBehaviour
{

    InputAction stanceAction;
  
    Animator animator;

    
    bool notInStance;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stanceAction = InputSystem.actions.FindAction("Stance");
     
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (stanceAction.WasPressedThisFrame())
        {
            notInStance = !notInStance;
            animator.SetBool("Stance", notInStance);
        }
    }

}
