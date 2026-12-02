using Unity.VisualScripting;
using UnityEngine;

public class player_script : MonoBehaviour
{
    status player_status;
    public GameObject projectile_;
    bool can_atack = true;
    float cooldown_;
    public GameObject target_enemy;

    void Start()
    {
        player_status = gameObject.GetComponent<status>();
    }

    // Update is called once per frame
    void Update()
    {
        movimento();
        atirar();
        if (target_enemy == null)
        {
            target_enemy = FindNearestEnemy();
        }
    }

    void movimento()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        float velocidadeAtual = player_status.speed;

        gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(horizontal * velocidadeAtual * Time.deltaTime, vertical * velocidadeAtual * Time.deltaTime));
        if (horizontal != 0 && vertical != 0)
        {
            velocidadeAtual *= 0.66f;
        }
    }

    void atirar()
    {
        if(Input.GetMouseButton(0) && can_atack == true)
        {
            GameObject projectile_instance = Instantiate(projectile_, transform.position, Quaternion.identity);
            projectile_instance.GetComponent<projectile_dmg>().projectile_dano = player_status.dmg + player_status.bonusDmg;
            projectile_instance.GetComponent<projectile_dmg>().vidaProjetil = player_status.vidaTiro;
            projectile_instance.GetComponent<projectile_dmg>().pierce = player_status.pierce;

            Vector2 projectile_direction = target_enemy.transform.position - transform.position;
            projectile_instance.GetComponent<Rigidbody2D>().AddForce(projectile_direction.normalized * player_status.range, ForceMode2D.Impulse);
            can_atack = false;
            cooldown_ = 0;
        }
        recarga();
    }
    void recarga()
    {
        if(cooldown_ > (player_status.atkspd * ((100 - player_status.bonusAtkspd)) / 100) && can_atack == false)
        {
            can_atack = true;
            
        }
        else
        {
            cooldown_ += Time.deltaTime;
        }
    }
    GameObject FindNearestEnemy()
    {
        GameObject[] inimigos = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject inimigoMaisProximo = null;
        float menorDistancia = Mathf.Infinity;

        foreach (GameObject inimigo in inimigos)
        {
            float distancia = Vector3.Distance(transform.position, inimigo.transform.position);

            if (distancia < menorDistancia)
            {
            menorDistancia = distancia;
            inimigoMaisProximo = inimigo;
            }
        }

        return inimigoMaisProximo;
    }
}
