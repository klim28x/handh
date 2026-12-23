using UnityEngine;

public class gameController : MonoBehaviour
{
    [SerializeField] private float winTime = 60f;
    private float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer >= winTime)
        {
            Debug.Log("Win!!!!!");
        }
        else
        {
            timer += Time.deltaTime;
        }
    }
}
