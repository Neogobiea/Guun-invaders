using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] float  moveSpeed;
    [SerializeField] int playerHp;
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] Vector2 moveVector;


    private void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        playerRb.linearVelocityX = moveVector.x * moveSpeed;
    }






}
