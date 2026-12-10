using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifitime = 5f;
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
        float sizeMultiplier = 1.5f; // Multiplicar tamaño x1.25
        float newSize = Mathf.Pow(sizeMultiplier, powerLevel);
        transform.localScale = originalScale * newSize;

    }
}
