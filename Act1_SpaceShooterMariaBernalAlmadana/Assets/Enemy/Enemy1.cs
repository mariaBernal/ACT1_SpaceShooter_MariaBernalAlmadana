using UnityEngine;

public class Enemy1 : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifitime = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifitime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
      
       Destroy(gameObject);
        
    }
}
