using UnityEngine;
using UnityEngine.InputSystem; // from inspector we can add the input system package to the project

public class AnimationHandController : MonoBehaviour
{
    public InputActionProperty triggerValue;
    public InputActionProperty grabValue;

    public Animator animator; //reference to the animator component


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //when we just press a button start
    void Start()
    {
        
    }

    // Update is called once per frame
    //when we make an action
    void Update()
    {
        float trigger = triggerValue.action.ReadValue<float>();//stores the value that comes from the user
        float grip = grabValue.action.ReadValue<float>();

        animator.SetFloat("Trigger", trigger); //sets the value of the trigger parameter in the animator
        animator.SetFloat("Grip", grip);
    }
}
