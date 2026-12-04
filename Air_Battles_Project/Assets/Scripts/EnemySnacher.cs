using UnityEngine;

public class EnemySnatcher : MonoBehaviour
{
    [SerializeField] float enemyMoveSpeed;
    [SerializeField] Transform tankTransform;
    Rigidbody2D enemyRb
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 direction = tankTransform.position - transform.position;
        transform.up = direction;
        enemyRb.linearVelocity = transform.up * enemyMoveSpeed;
    }
   
}
