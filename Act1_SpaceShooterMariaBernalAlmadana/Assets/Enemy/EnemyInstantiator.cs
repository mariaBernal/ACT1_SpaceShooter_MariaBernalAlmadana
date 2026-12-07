using UnityEngine;
using System.Collections;

public class EnemyInstantiator : MonoBehaviour
{

    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    [SerializeField] float timeToInstantiateEnemy = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        // Instanciar enemigos cada timeToInstantiateEnemy segundos
        while (true)
        {
            yield return new WaitForSeconds(timeToInstantiateEnemy);

            float randx = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randy = Random.Range(bottomRight.position.y, topLeft.position.y);
            
            Vector3 instantiationPosition = new Vector3(randx, randy, 0f);

            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
