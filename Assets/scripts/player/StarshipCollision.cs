using UnityEngine;

public class StarshipCollision : MonoBehaviour
{
    [SerializeField] private int health = 3;
    [SerializeField] private float durationResistance = 2f;
    private float timer;
    private bool isResistance;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    //check starhip time resistance
        if (timer <= 0)
        {
            isResistance = false;
        }
        else
        {
            isResistance = true;
            timer -= Time.deltaTime;
            //Debug.Log("resistance");
        }

        if (health <= 0)
        {
            Debug.Log("GAME OVER");
        }
    }
    //check starship collision
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barrier") && timer <= 0)
        {
            //Debug.Log("Collision with: " + other.name);
            health--;
            Debug.Log(health);
            timer = durationResistance;
        }
    }
}
