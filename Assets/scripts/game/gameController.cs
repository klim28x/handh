using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameController : MonoBehaviour
{
    //World
    [SerializeField] public World world;
    [SerializeField] private Light light;
    [SerializeField] private GameObject[] objs;
    private InputAction switchH;
    //WAVE
    [Header ("Wave")]
    [SerializeField] private NetPatterns np;
    [SerializeField] private int waveQuanity = 5;
    [SerializeField] private bool spawnFlag = false;
    private Vector3[,] netPoints;
    //Asteroid
    [Header("Asteroid")]
    [SerializeField] private float reloadAsteroid = 2f;
    GameObject[,] asteroidOnScene = new GameObject[5, 5];
    private float timerAsteroid;
    //WAVE
    private int[,,] patterns = new int[10,5,5];
    private List<GameObject> waveSquad;
    private int[] waveOrder;
    private int waveCounter;
    
    

    
   
    void Start()
    {
        netPoints = MakeMainPoint();
        waveSquad = new List<GameObject>();
        switchH = InputSystem.actions.FindAction("switchH");
        patterns = np.GeneratePatterns();
        waveOrder = waveGenerator();
        timerAsteroid = reloadAsteroid;
        waveCounter = 0;
        
    }

    
    void Update()
    {
        //Check Win
        if (waveCounter == waveQuanity)
        {
            Debug.Log("WIN");
        }
        //Hell
        if (world == World.Hell)
        {
            ColorUtility.TryParseHtmlString("#200200", out Color color);
            Camera.main.backgroundColor = color;

            light.intensity = 0.8f;
            light.color = color;
        }
        //Heaven
        if(world == World.Heaven)
        {
            ColorUtility.TryParseHtmlString("#010013", out Color color);
            Camera.main.backgroundColor = color;

            light.intensity = 1.5f;
            light.color = color;
        }
        //Switch world
        if (switchH.WasPressedThisFrame())
        {
            if (world == World.Hell) world = World.Heaven;
            else world = World.Hell;
        }
        //Wave
        if (spawnFlag)
        {
            waveSquad = SpawnPattern(waveOrder[waveCounter]);
            spawnFlag = false;
            waveCounter++;
        }
        else waveCheck();
        //Asteroid
        if(timerAsteroid <= 0)
        {
                 spawnAsteroids();
            timerAsteroid = reloadAsteroid;
        }
        else
        {
            timerAsteroid -= Time.deltaTime;
        }

    }
    //
    public Vector3[,] MakeMainPoint()
    {
        Vector3[,] mainPoint = new Vector3[5, 5];
        float xStep = 2.46f;
        float yStep = 1.38f;
        float z = 7.5f;
        int width = 0;
        int height = 0;
        for (int i = -2; i < 3; i++)
        {
            for (int j = -2; j < 3; j++)
            {
                mainPoint[height, width] = new Vector3(xStep * j, yStep * i, z);
                width++;
            }
            height++;
            width = 0;
        }
        return mainPoint;
    }
    //SPAWN
    public GameObject Spawn(GameObject obj, Vector3 position = new Vector3())
    {
        return Instantiate(obj, position, Quaternion.identity);
    }

    public List<GameObject> SpawnPattern(int num)
    {
        List<GameObject> patternSquad = new List<GameObject>();
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (patterns[num, i, j] == 1)
                {
                    GameObject obj = Spawn(objs[0], netPoints[i, j]);
                    obj.GetComponent<SwitchColor>().gc = GetComponent<GameController>();
                    obj.GetComponent<Enemy>().gc = GetComponent<GameController>();
                    patternSquad.Add(obj);
                }
            }
        }
        //----------------------------------
        for (int i = 0; i < 5; i++)
        { 
            int posMove = Random.Range(0, 5);
            while (posMove == 2)
            {
                posMove = Random.Range(0, 5);
            }
            if (patterns[num,0,i] == 2)
            {
                GameObject obj = Spawn(objs[1], netPoints[posMove, i]);
                obj.GetComponent<SwitchColor>().gc = GetComponent<GameController>();
                obj.GetComponent<Enemy>().gc = GetComponent<GameController>();
                patternSquad.Add(obj);
            }
        }
        //-----------------------------------------
        Debug.Log(
    $"{patterns[num, 0, 0]} {patterns[num, 0, 1]} {patterns[num, 0, 2]} {patterns[num, 0, 3]} {patterns[num, 0, 4]}\n" +
    $"{patterns[num, 1, 0]} {patterns[num, 1, 1]} {patterns[num, 1, 2]} {patterns[num, 1, 3]} {patterns[num, 1, 4]}\n" +
    $"{patterns[num, 2, 0]} {patterns[num, 2, 1]} {patterns[num, 2, 2]} {patterns[num, 2, 3]} {patterns[num, 2, 4]}\n" +
    $"{patterns[num, 3, 0]} {patterns[num, 3, 1]} {patterns[num, 3, 2]} {patterns[num, 3, 3]} {patterns[num, 3, 4]}\n" +
    $"{patterns[num, 4, 0]} {patterns[num, 4, 1]} {patterns[num, 4, 2]} {patterns[num, 4, 3]} {patterns[num, 4, 4]}"
);
        return patternSquad;    
    }
        //Generate wave order
        int[] waveGenerator()
    {
        int len = patterns.GetLength(0);
        int[] waveOrder = new int[waveQuanity];
        for (int i = 0; i < waveQuanity; i++)
        {
            waveOrder[i] = Random.Range(0, len);
            if (i != 0)
            {
                while (waveOrder[i] == waveOrder[i - 1])
                {
                    waveOrder[i] = Random.Range(0, len);
                }
            }
        }
        return waveOrder;
    }
    
    void waveCheck()
    {   
        waveSquad.RemoveAll(x => x == null);
        if (waveSquad.Count == 0 && waveCounter != 0)
        {
            spawnFlag = true;
        }
    }
    ///////////////////////

    void spawnAsteroid()
    {
        int[] position = GeneratePosNet();
        GameObject asteroid = Spawn(objs[3], new Vector3(position[0] * 2.46f, position[1] * 1.38f, 100f));
        asteroidOnScene[position[0] + 2, position[1] + 2] = asteroidOnScene[position[1] + 2, position[0] + 2] == null ? asteroid : null ;
    }

    void spawnAsteroids()
    {
        {
            int quanity = Random.Range(1, 3);
            for (int i = 0; i < quanity; i++)
            {
                int[] position = GeneratePosNet();
                Collider[] colliders = Physics.OverlapSphere(new Vector3(position[0] * 2.46f, position[1] * 1.38f, 7.5f), 0.5f);
                if (colliders.Length == 0 && asteroidOnScene[position[1] + 2, position[0] + 2] == null)
                {
                    GameObject asteroid = Spawn(objs[3], new Vector3(position[0] * 2.46f, position[1] * 1.38f, 100f));
                    asteroidOnScene[position[1] + 2, position[0] + 2] = asteroidOnScene[position[1] + 2, position[0] + 2] == null ? asteroid : null;//wrong working

                }




            }
            
        }
    }
    int[] GeneratePosNet()
    {
        return new int[] {Random.Range(-2, 3), Random.Range(-2, 3)};
    }

}

public enum World { Hell, Heaven };


//public void SpawnWhorse(GameObject obj)
//{
//    for (int i = 0; i < 5; i++)
//    {
//        for (int j = 0; j < 5; j++)
//        {
//            Spawn(obj, pointNet[i, j]);
//        }
//    }
//}