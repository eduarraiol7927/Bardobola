using UnityEngine;
using System.Collections;

public class EnemySpawn : MonoBehaviour
//esse script fica dentro do Player pro spawn ser relativo a posição do player
{
    public GameObject minionPrefab;
    //ao arrastar o prefab, é importante que voce arraste o prefab dos assets, nao da hierarchy, pq se for da hierarchy,
    //quando o inimigo morre, o prefab também morre
    public Transform spawnPosition;   
    public LootboxScript lootscript;
    private int numEnemy = 1;

    void Start()
    {
        StartCoroutine(SpawnEnemy());
        
        GameObject Player = GameObject.FindGameObjectWithTag("Player");
        LootboxScript lootscript = GetComponent<LootboxScript>();
    }

    public void IncreaseEnemyNumber()
    {
        numEnemy++;
        //o numero de inimigos que são spawnados aumenta 1
    }
    
    IEnumerator SpawnEnemy()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);

            for (int i = 0; i < numEnemy; i++)
            // um loop que spawna os inimigos, de acordo com o numero de inimigos a serem spawnados, que é definido na variavel
            // numEnemy, sendo que esse numero aumenta a cada meta do lootboxscript.
            {
                Vector2 spawnPosition = Random.insideUnitCircle * 10f;
                Instantiate(minionPrefab, spawnPosition, Quaternion.identity);
            }
        }
    }

}