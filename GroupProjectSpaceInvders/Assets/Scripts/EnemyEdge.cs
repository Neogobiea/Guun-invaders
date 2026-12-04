
using UnityEngine;

public class EnemyEdge : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall"))
        {
            EnemyMovement[] enemies = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);

            foreach (EnemyMovement enemy in enemies)
            {
                enemy.ChangeDirection();
            }
        }
    }
}
