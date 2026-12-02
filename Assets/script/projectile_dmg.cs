using UnityEngine;

public class projectile_dmg : MonoBehaviour
{
    public float projectile_dano;
    public float vidaProjetil = 1;
    public int pierce = 0;
    int pierceCount = 0;
    public bool isPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, vidaProjetil);
        pierceCount = pierce;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D colission)
    {
        if((colission.gameObject.tag == "Enemy" && isPlayer == true) || ((colission.gameObject.tag == "Player" && isPlayer == false)))
        {
            colission.gameObject.GetComponent<status>().tomaDano(projectile_dano);
            if(pierceCount > 0)
            {
                pierceCount--;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
        if(colission.gameObject.tag == "wall")
        {
            Destroy(this.gameObject);
        }
    }
}
