using UnityEngine;
using System.Collections;

public class EnemySnatcher : MonoBehaviour
{
    [SerializeField] float enemyMoveSpeed;
    [SerializeField] float snatchTime;
    [SerializeField] bool isSnatching;
    [SerializeField] bool holdingTank;
    [SerializeField] bool aggressive;
    [SerializeField] Transform tankTransform;
    Rigidbody2D enemyRb;
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if (!isSnatching)
        {
            Vector2 direction = tankTransform.position - transform.position;
            transform.up = direction;
            enemyRb.linearVelocity = transform.up * enemyMoveSpeed;
        }
    }
    IEnumerator SnatchTank()
    {
        isSnatching = true;
        yield return new WaitForSeconds(snatchTime);

        isSnatching = false;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Tank"))
        {
            StartCoroutine(SnatchTank());
        }
    }
}
