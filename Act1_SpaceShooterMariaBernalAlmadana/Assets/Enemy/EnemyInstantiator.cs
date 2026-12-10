using UnityEngine;
using System.Collections;

public class EnemyInstantiator : MonoBehaviour
{

    [SerializeField] GameObject[] enemyPrefab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    [SerializeField] float timeToInstantiateEnemy = 5f;
    [SerializeField] float timeMinToInstantiateEnemy = 0.5f;
    [SerializeField] float difficultIncrement = 0.01f;
    private float spawnTime = 0f;
    private float elapsedTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTime = timeToInstantiateEnemy;
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        // Instanciar enemigos cada timeToInstantiateEnemy segundos
        while (true)
        {
            yield return new WaitForSeconds(spawnTime);

            //aumentamos números de enemigos cada 20 segundos
            int enemiesToSpawn = 1 + Mathf.FloorToInt(elapsedTime / 30);
            //max de enemigos permitidos
            if (enemiesToSpawn > 5)
            {

                enemiesToSpawn = 5;
            }
            for (int j = 0; j < enemyPrefab.Length; j++) 
            {
                for (int i = 0; i < enemiesToSpawn; i++)
                {
                    float randx = Random.Range(topLeft.position.x, bottomRight.position.x);
                    float randy = Random.Range(bottomRight.position.y, topLeft.position.y);

                    Vector3 instantiationPosition = new Vector3(randx, randy, 0f);

                    Instantiate(enemyPrefab[j], instantiationPosition, Quaternion.identity);
                }


            }


                
        
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        //reducir el tiempo de espera progresivamente segun pasa el tiempo
        if (spawnTime > timeMinToInstantiateEnemy)
        {
            spawnTime -= difficultIncrement * Time.deltaTime;

            //asegurar que no sea menor al limite establecido
            spawnTime = Mathf.Max(spawnTime, timeMinToInstantiateEnemy);
        }
        elapsedTime += Time.deltaTime;

    }
}
