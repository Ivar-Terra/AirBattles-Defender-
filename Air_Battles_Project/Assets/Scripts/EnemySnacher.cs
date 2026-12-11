using UnityEngine;
using System.Collections;

public class EnemySnatcher : MonoBehaviour
{
    [SerializeField] int enemyMoveSpeed;
    [SerializeField] float snatchTime;
    [SerializeField] bool isSearching;
    [SerializeField] public bool isSnatching;
    [SerializeField] public bool holdingTank;
    [SerializeField] bool aggressive;
    [SerializeField] Transform tankTransform;
    [SerializeField] Transform playerTransform;
    Rigidbody2D enemyRb;
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if (isSearching)
        {
            Vector2 direction = tankTransform.position - transform.position;
            transform.up = direction;
            enemyRb.linearVelocity = transform.up * enemyMoveSpeed;
        }
        if (holdingTank)
        {
            enemyRb.linearVelocityY = enemyMoveSpeed;
        }
        if (aggressive)
        {
            Vector2 direction = playerTransform.position - transform.position;
            transform.up = direction;
            enemyRb.linearVelocity = transform.up * enemyMoveSpeed;
        }
    }
    IEnumerator SnatchTank()
    {
        isSearching = false;
        isSnatching = true;
        yield return new WaitForSeconds(snatchTime);
        isSnatching = false;
        holdingTank = true;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Tank") && !isSnatching && !holdingTank)
        {
            StartCoroutine(SnatchTank());
        }
        if (collision.gameObject.CompareTag("SkyTrigger") && holdingTank)
        {
            holdingTank = false;
            aggressive = true;
        }
    }
}
