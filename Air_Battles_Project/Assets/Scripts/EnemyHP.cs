using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    [SerializeField] int enemyHealth;



    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("PlayerProjectile"))
        {
            //enemyHealth -= collision.gameObject.GetComponent<PlayerBullet>().DamageAmunt;
        }


    }
}

