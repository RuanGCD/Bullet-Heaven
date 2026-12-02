using UnityEngine;

public class enemy_base : MonoBehaviour
{
    GameObject player;
    status enemy_status;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        enemy_status = gameObject.GetComponent<status>();
    }

    
    void Update()
    {
        seguirPLayer();
    }
    
    void seguirPLayer()
    {
         gameObject.GetComponent<Rigidbody2D>().MovePosition(Vector2.MoveTowards(transform.position, player.transform.position, enemy_status.baseSpd * Time.deltaTime));

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
             collision.gameObject.GetComponent<status>().tomaDano(enemy_status.dmg);
            this.gameObject.GetComponent<status>().tomaDano(enemy_status.maxHP + 1);
        }
    }
}
