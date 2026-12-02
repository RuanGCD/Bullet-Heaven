using UnityEngine;
using UnityEngine.UI;

public class Hud_manager : MonoBehaviour
{
    public static Hud_manager Instance { get; private set; }
    public Slider hp_bar;
    public Slider exp_bar;
    public Text tempo_text;
    public Text nivel_text;
    public float tempo;
    public GameObject fundo_lvl;
    private status player;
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
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<status>();
        
    }

    // Update is called once per frame
    void Update()
    {
        controlHud();
    }

    void controlHud()
    {
        exp_bar.value = player.exp;
        exp_bar.maxValue = player.level * 100;
        hp_bar.value = player.hp;
        hp_bar.maxValue = player.maxHP;
        tempo = Time.time;
        tempo_text.text = tempo.ToString("F0");
        nivel_text.text = player.level.ToString();
    }

    public void abrirMenuLvl()
    {
        fundo_lvl.SetActive(true);
        Time.timeScale = 0;
        lvl_manager.Instance.SortearPowerUps();
        
    }
}
