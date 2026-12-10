using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifitime = 1f;
    private Vector3 originalScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = transform.localScale;
        Destroy(gameObject, lifitime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;

        PowerUp();
    }

    void PowerUp()
    {
        int powerLevel = Mathf.FloorToInt(Time.timeSinceLevelLoad/ 60f); // Mejora o power up aplicado cada 60 segundos
        float sizeMultiplier = 0.5f; // SUMAR tamaño x0.5
        //float newSize = Mathf.Pow(sizeMultiplier, powerLevel);
        float newSize = sizeMultiplier + powerLevel;
        transform.localScale = originalScale * newSize;

    }
}
