using UnityEngine;

public class spawnerSomething : MonoBehaviour
{
    [SerializeField] private GameObject stuff;
    [SerializeField] private float reload = 10f;
    [SerializeField] private float zPos = 50f;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0)
        {
            //float yPos = Random.Range(-3, 7) * 0.5f;
            //float xPos = Random.Range(-5, 11) * 0.5f;
            float yPos = Random.Range(-2, 3) * 1;
            float xPos = Random.Range(-4, 5) * 1;
            Instantiate(stuff, new Vector3(xPos, yPos, zPos), Quaternion.identity);
            timer = reload;
        }
        else
        {
            timer -= Time.deltaTime;
        }
        
        
    }
}
