using UnityEngine;
using UnityEngine.UI;

public class slot_powerup : MonoBehaviour
{
    public Text item_nome_holder;
    public Text item_info_holder;
    public powerup p_;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Setup(powerup item)
    {
        p_ = item;
        item_nome_holder.text = item.powerupName;
        item_info_holder.text = "efeito: " + item.powerupDescription.ToString();
    }
    public void SelecionarPowerUp()
    {
        lvl_manager.Instance.AplicarPowerUp(p_);
    }
}
