using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddTorque(Random.Range(10, 50), Random.Range(10, 50), Random.Range(10, 50));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
