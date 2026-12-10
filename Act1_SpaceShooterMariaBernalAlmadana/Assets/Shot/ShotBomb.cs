using UnityEngine;

public class ShotBomb : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifitime = 5f;
    private Vector3 originalScale;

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


}
