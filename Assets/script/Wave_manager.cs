using System.Collections.Generic;
using UnityEngine;

public class Wave_manager : MonoBehaviour
{
    public static Wave_manager Instance { get; private set; }
    public List<GameObject> spawnpoints;
    public List<GameObject> inimigos;
    private float proximaExecucao = 5f;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        spawnEnemy();
    }
    void spawnEnemy()
    {
        if(Hud_manager.Instance.tempo >= proximaExecucao)
        {
            foreach(GameObject si in spawnpoints)
            {
                int rando_inimigo = Random.Range(0, 4);
                GameObject newInimigo = Instantiate(inimigos[rando_inimigo], si.transform.position, Quaternion.identity);
            }
            proximaExecucao += 3;
        }
    }
}
