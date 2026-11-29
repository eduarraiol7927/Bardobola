using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class FeatureScript : MonoBehaviour
{
    public Slider skillBar;
    public GameObject raio;
    Rigidbody2D rb;
    private GameObject Player;
    private LootboxScript lootScript;
    private int kills = 0;
    public bool timeStopped = false;
    private int usedKills = 0;
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        lootScript = Player.GetComponent<LootboxScript>();

        rb = GetComponent<Rigidbody2D>();
        raio.SetActive(false);

        skillBar.minValue = 0;
        skillBar.maxValue = 30;
    }

    void Update()
    {
        kills = lootScript.count - usedKills;
        //para que as kills sejam resetadas a cada 30 inimigos, foi adicionada a usedKills
        //ex: count é 35, usedKills é 0, como as kills são maiores que 30, entra na logica do metodo abaixo e executa o timestop, 
        // e em seguida a variável usedKills aumenta 30, o que tira da condição do if, e posteriormente volta ao matar 30 inimigos denovo.
    
        skillBar.value = kills;
    }

    public void OnTimeStop(InputValue value)
    {
        if (value.isPressed && kills >= 30)
        {
            Debug.Log("Timestop executado");
            usedKills += 30;
            StartCoroutine(TimeStop());
        }
    }

    IEnumerator TimeStop()
    {   
        timeStopped = true;
        raio.SetActive(true);
        yield return new WaitForSeconds(5f);
        timeStopped = false;
        raio.SetActive(false);
    }
}
