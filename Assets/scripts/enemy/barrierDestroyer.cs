using UnityEngine;

public class barrierDestroyer : MonoBehaviour
{
    [SerializeField] private float destroyDistance = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z - Camera.main.transform.position.z  <= destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}
