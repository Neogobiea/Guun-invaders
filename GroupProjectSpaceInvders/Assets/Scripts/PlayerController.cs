using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] float  moveSpeed;
    [SerializeField] int playerHp;
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] Vector2 moveVector;
    [SerializeField] Rigidbody2D shootpoint;

    [Header("Player Attack")]

    [SerializeField] GameObject laserPrefab;

    public float speed = 5f;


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



    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Instantiate(laserPrefab, transform.position, transform.rotation);
        }
        

    }





}
