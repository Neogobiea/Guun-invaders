using NUnit.Framework.Internal;
using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class EnemyAttack : MonoBehaviour
{
    [Header("stats")]
    [SerializeField] float timer;
    [SerializeField] GameObject LaserEnemy;
    [SerializeField] float moveDown;
    [SerializeField] float test;

    [SerializeField] GameObject Rigidbody2D;
    public void Attack()
    {
        
    }

    private void FixedUpdate()
    {
        timer += Time.deltaTime;
        if (timer > 3)
        {
            timer = 0;
            if (Random.Range(1, 11) == 1)
            {
                Instantiate(LaserEnemy);
            }
            transform.position += Vector3.down * moveDown;
           
        }

    }
}
