using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] int tankMoveSpeed;
    [SerializeField] bool roming;
    [SerializeField] bool gettingSnathed;
    [SerializeField] bool snathed;
    [SerializeField] MonoBehaviour EnemySnacher;
    Rigidbody2D tankRb;
    private void Awake()
    {
        tankRb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if (roming)
        {
             tankRb.linearVelocityX = transform.right.x * tankMoveSpeed;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Snather"))
        {     

            if (collision.gameObject.GetComponent<EnemySnatcher>().isSnatching)
            {
               roming = false;         
               gettingSnathed = true;
            }
            //gettingSnathed = false;
            //snathed = true;
        }
    }
}
