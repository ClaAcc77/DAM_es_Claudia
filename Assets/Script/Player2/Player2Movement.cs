using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

public class Player2Movement : MonoBehaviour
{
    float playerSpeed = 8f;
    float verticalMovement = 0f;
    float MaxUpRange = 3.13f;
    float MaxDownRange = -3.13f;

    public Rigidbody2D bodyPlayer;

    public void PlayerInput_Move(CallbackContext context)
    {
        //Debug.Log("Funziona");
        verticalMovement = context.ReadValue<Vector2>().y;
    }

    public void Update()
    {
        bodyPlayer.linearVelocityY = verticalMovement * playerSpeed;

        if (bodyPlayer.position.y > MaxUpRange)
        {
            Vector3 postion = transform.position;
            postion.y = MaxUpRange;
            transform.position = postion;

        }
        else if (bodyPlayer.position.y < MaxDownRange)
        {
            Vector3 postion = transform.position;
            postion.y = MaxDownRange;
            transform.position = postion;
        }




    }

}
