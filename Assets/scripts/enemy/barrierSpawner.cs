using System.Linq;
using System.Threading;
using System.Timers;
using UnityEngine;
using UnityEngine.UIElements;

public class barrierSpawner : MonoBehaviour
{
    [SerializeField] private float spawnReload = 100f;
    [SerializeField] private GameObject barrier;
    [SerializeField] private bool ramdomSpawn;
    [SerializeField] private GameObject[] patterns;
    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = spawnReload;
    }

    // Update is called once per frame
    void Update()
    {
        if (timer >= 0)
        {
            timer -= Time.deltaTime;
        }
        else if (ramdomSpawn)
        {
            timer = spawnReload;
            Vector3[] listBar = GenListBarier();
            Spawner(listBar);
        }
        else
        {
            timer = spawnReload;
            PatternSpawn();
        }

    }

     Vector3 GenerationPos()
    {
        float yPos = Random.Range(-3, 7) * 0.5f;
        float xPos = Random.Range(-5, 11) * 0.5f;
        if(Random.Range(0, 2) == 1)
        {
            return new Vector3(0, yPos, 50);
        }
        else
        {
            return new Vector3(xPos, 0, 50);
        }
        
    }

    Vector3[] GenListBarier()
    {
        int quanity = Random.Range(1, 5);
        Vector3[] listBar = new Vector3[quanity];
        //listBar[0] = GenerationPos();
        for (int i = 0; i < quanity; i++)
        {
            Vector3 position = GenerationPos();
            while(listBar.Contains(position))
            {
                position = GenerationPos();
            }
            listBar[i] = position;
        }
        return listBar;
    }

    void Spawner(Vector3[] spawnList)
    {
        for(int i = 0; i < spawnList.Length; i++)
        {
            if (spawnList[i].y == 0)
            {
                Instantiate(barrier, spawnList[i], Quaternion.Euler(0, 0, 0));
                
            }
            else
            {
                Instantiate(barrier, spawnList[i], Quaternion.Euler(0, 0, 90));
            }
            
        }
    }

    void PatternSpawn()
    {
        int len = patterns.Length;
        int randomPattern = Random.Range(0, len);
        Instantiate(patterns[randomPattern], new Vector3(0, 0, 50), Quaternion.identity);
    }
}
