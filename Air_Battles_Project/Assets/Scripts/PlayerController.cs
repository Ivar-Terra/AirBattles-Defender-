using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Vector2 moveVector;
    [SerializeField] int movespeed;
    Rigidbody2D PlayerRB;
   
    void Start()
    {
        PlayerRB = GetComponent<Rigidbody2D>();

        transform.rotation = Quaternion.Euler(0, 0, 90);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        PlayerRB.linearVelocity = moveVector * movespeed;


        if (moveVector.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }
        else if (moveVector.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }

       
    }

    public void OnBoost(InputAction.CallbackContext context)
    {
       if(context.performed)
        {
            movespeed = 20;
        }
        if (context.canceled)
        {
            movespeed = 10;
        }
    }


}
