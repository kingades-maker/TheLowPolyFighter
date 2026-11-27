using UnityEngine;
using UnityEngine.InputSystem;

public class Punching : MonoBehaviour
{
    InputAction jabAction;
    InputAction crossAction;
    Animator animator;

    void Start()
    {
        jabAction = InputSystem.actions.FindAction("Jab");
        crossAction = InputSystem.actions.FindAction("Cross");
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Punches only work while in stance
        if (!animator.GetBool("Stance"))
            return;

        // Don't start a new punch while one is already playing
        if (animator.GetBool("Jab") || animator.GetBool("Cross"))
            return;

        if (jabAction.WasPressedThisFrame())
            animator.SetBool("Jab", true);

        if (crossAction.WasPressedThisFrame())
            animator.SetBool("Cross", true);
    }

    // Called by Animation Events on the last frame of each clip
    public void EndJab()
    {
        animator.SetBool("Jab", false);
    }
    public void EndCross() => animator.SetBool("Cross", false);
}