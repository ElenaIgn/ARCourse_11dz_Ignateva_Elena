using UnityEngine;

public class BounceCoin : MonoBehaviour
{
    public float height = 0.5f; // амплитуда
    public float speed = 2f;    // скорость колебаний

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * speed) * height;
    }
}