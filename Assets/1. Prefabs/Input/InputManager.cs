
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, Actions.IQuizActions
{
    private Actions actions;
    public delegate void InputDelegate(InputAction.CallbackContext obj);
    public event InputDelegate Submit_Performed;
    public event InputDelegate Submit_Cancelled;
    public event InputDelegate Exit_Performed;
    public event InputDelegate Exit_Cancelled;

    public event InputDelegate Left_Performed;
    public event InputDelegate Left_Cancelled;

    public event InputDelegate Forward_Performed;
    public event InputDelegate Forward_Cancelled;

    public event InputDelegate Right_Performed;
    public event InputDelegate Right_Cancelled;

    private void Awake()
    {
       actions = new Actions();
       actions.Quiz.SetCallbacks(this);
       actions.Enable();
    }

    public void OnExit(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Exit_Performed?.Invoke(context);
        }

        if (context.canceled)
        {
            Exit_Cancelled?.Invoke(context);
        }
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Submit_Performed?.Invoke(context);
        }

        if (context.canceled)
        {
            Submit_Cancelled?.Invoke(context);
        }
    }

    public void OnLeft(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Left_Performed?.Invoke(context);
        }

        if (context.canceled)
        {
            Left_Cancelled?.Invoke(context);
        }
    }

    public void OnRight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Right_Performed?.Invoke(context);
        }

        if (context.canceled)
        {
            Right_Cancelled?.Invoke(context);
        }
    }

    public void OnForward(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Forward_Performed?.Invoke(context);
        }

        if (context.canceled)
        {
            Forward_Cancelled?.Invoke(context);
        }
    }
}
