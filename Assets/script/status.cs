using UnityEngine;

public class status : MonoBehaviour
{
    public float baseSpd;
    public float speed;
    public float dmg;
    public float atkspd;
    public int vidaTiro;
    public int range;
    public float hp;
    public float maxHP;
    public int level;
    public float exp;
    public float bonusDmg;
    public float bonusAtkspd;
    public float bonusExp = 1;
    public int pierce = 0;

    void Start()
    {
        hp = maxHP;
        speed = baseSpd;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void death(){
        if(hp <= 0){
            GameObject.FindGameObjectWithTag("Player").GetComponent<status>().addExp(exp);
            Destroy(this.gameObject);
        }
    }
    public void tomaDano(float dano)
    {
        hp -= dano;
        death();

    }
    void addExp(float exp_)
    {
        exp += exp_ * bonusExp;
        if(exp > level * 100)
        {
            level++;
            Hud_manager.Instance.abrirMenuLvl();
            exp = 0;

        }
    }
}
