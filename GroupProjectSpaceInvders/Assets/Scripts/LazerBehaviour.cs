using UnityEngine;

public class LazerBehaviour : MonoBehaviour
{
    public float speed = 10f;
    public Rigidbody2D lazerRb;
    public int dmgAmount = 1;


    private void Start()
    {
        lazerRb = GetComponent<Rigidbody2D>();
        lazerRb.linearVelocity = transform.right * speed;
    }



}
