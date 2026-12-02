using System.Collections.Generic;
using UnityEngine;

public class powerup_factory : MonoBehaviour
{
    public List<powerup> powerupList;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public List<powerup>  SortearPowerUps()
    {
        List<powerup> powerupsSorteados = new List<powerup>();
        List<powerup> powerupsDisponiveis = new List<powerup>(powerupList);

        for(int i = 0; i < 3; i++)
        {
            if (powerupsDisponiveis.Count == 0)
                break;

            int indexSorteado = Random.Range(0, powerupsDisponiveis.Count);
            powerupsSorteados.Add(powerupsDisponiveis[indexSorteado]);
            powerupsDisponiveis.RemoveAt(indexSorteado);
        }
        return powerupsSorteados;
    }
}
