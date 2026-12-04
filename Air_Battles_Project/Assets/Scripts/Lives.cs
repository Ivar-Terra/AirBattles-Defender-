using TMPro;
using UnityEngine;

public class HP : MonoBehaviour
{
    [SerializeField] int playerHealth = 15;
    [SerializeField] int maxHealth = 15;
    [SerializeField] TextMeshProUGUI lives;


    void Start()
    {
        playerHealth = 15;
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision collision)
    {
       if(collision.collider.CompareTag("EnemyProjectile"))
        {
            playerHealth -= 5;
        }

        
    }


    void Update()
    {
        if (playerHealth > 15)
        {
            playerHealth = 15;
        }
        if (playerHealth == 15)
        {
            lives.text = "Lives: 3";
        }
        if (playerHealth == 10)
        {
            lives.text = "Lives: 2";
        }

        if (playerHealth == 5)
        {
            lives.text = "Lives: 1";
        }

        if (playerHealth == 0)
        {
            lives.text = "Lives: 0";
            Destroy(gameObject);
        }

       
    }
}
