using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Vector2 moveVector;
    [SerializeField] float movespeed;
    Rigidbody2D PlayerRB;
   
    void Start()
    {
        PlayerRB = GetComponent<Rigidbody2D>();

        transform.Rotate(180, 0, 0);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        PlayerRB.linearVelocity = moveVector * movespeed;
    }
}
