using UnityEngine;

public class ShotEnemy3 : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifitime = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (gameObject.CompareTag("ShotEnemy"))
        {
            Destroy(gameObject, lifitime);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.CompareTag("ShotBomb")) //desaparecen el enemigo y el disparo.
        {
            
            Destroy(gameObject);
            
        }

    }
    
}
