using UnityEngine;
using System.Collections.Generic;

public class lvl_manager : MonoBehaviour
{
    public static lvl_manager Instance { get; private set; }
     public List<powerup> powerupList;
     public GameObject slotPrefab;
     public GameObject fundoLvl;
     status playerStatus;

    private void Awake()
    { 

    if(Instance != null && Instance != this) 

    { 

        Destroy(this); 

    } 

    else 

    { 

        Instance = this; 

    } 
    }    
    void Start()
    {
       playerStatus = GameObject.FindGameObjectWithTag("Player").GetComponent<status>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SortearPowerUps()
    {
        // Exclui os slots da seleção anterior
        foreach (Transform filho in fundoLvl.transform)
        {
            Destroy(filho.gameObject);
        }

        List<powerup> powerupsDisponiveis = new List<powerup>(powerupList);

        for (int i = 0; i < 3; i++)
        {
            if (powerupsDisponiveis.Count == 0)
                break;

            int random_index = Random.Range(0, powerupsDisponiveis.Count);

            GameObject slot_instance = Instantiate(slotPrefab, fundoLvl.transform);

            slot_instance.GetComponent<slot_powerup>().p_ = powerupsDisponiveis[random_index];
            slot_instance.GetComponent<slot_powerup>().Setup(powerupsDisponiveis[random_index]);

            powerupsDisponiveis.RemoveAt(random_index);
        }
}
    public void AplicarPowerUp(powerup powerup)
    {
        if(powerup.powerupName == "Botas de velocidade")
        {
            Debug.Log("Speed antes: " + playerStatus.speed);
            playerStatus.speed += powerup.powerupvalue;
            Debug.Log("Speed depois: " + playerStatus.speed);
        }
        if(powerup.powerupName == "Boca de arma")
        {
            playerStatus.bonusDmg += powerup.powerupvalue;
        }
        if(powerup.powerupName == "Carregador extendido")
        {
            playerStatus.bonusAtkspd += powerup.powerupvalue;
        }
        if(powerup.powerupName == "Colete balistico")
        {
            playerStatus.maxHP += powerup.powerupvalue;
            playerStatus.hp += powerup.powerupvalue;
        }
        if(powerup.powerupName == "Tatuagem paranormal")
        {
            playerStatus.bonusExp += powerup.powerupvalue;
        }
        if(powerup.powerupName == "Cano alongado")
        {
            Debug.Log("Pierce antes: " + playerStatus.pierce);
            playerStatus.pierce += (int)powerup.powerupvalue;
            Debug.Log("Pierce depois: " + playerStatus.pierce);
        }
        fundoLvl.SetActive(false);
        Time.timeScale = 1;
    }
}
