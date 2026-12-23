using UnityEngine;

public class destroyPattern : MonoBehaviour
{
    private float timer = 10f;
    void Update()
    {
        if (timer >= 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
