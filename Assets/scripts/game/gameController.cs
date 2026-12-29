using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    //World
    [SerializeField] public World world;
    [SerializeField] private Light light;
    [SerializeField] private GameObject[] objs;
    private InputAction switchH;

    [SerializeField] private Image reloadBar;

    private int points = 0;

    [SerializeField] private float reloadSwitchWorld;
    [SerializeField] private float durationSwitchWorld;

    private float timerReloadW;
    private float timerDurationW;

    [SerializeField] private TMPro.TMP_Text scoreText;

    //WAVE
    [Header("Wave")]
    [SerializeField] private NetPatterns np;
    [SerializeField] private int waveQuanity = 5;
    [SerializeField] private bool spawnFlag = false;
    private Vector3[,] netPoints;

    //Asteroid
    [Header("Asteroid")]
    [SerializeField] private float speedAsteroid = 10f;
    [SerializeField] private float reloadAsteroid = 2f;
    private float timerAsteroid;
    private GameObject[,] asteroidOnScene = new GameObject[5, 5];
    [SerializeField] private float durationAsteroidAttack = 25f;
    private float timerAsteroidAttack;
    private bool isAsteroidAtteack = false;

    //WAVE
    private int[,,] patterns = new int[10, 5, 5];
    private List<GameObject> waveSquad;
    private int[] waveOrder;
    private int waveCounter;
    private int lastAsteroidWave = 0;

    //BarrierAttack
    [SerializeField] private GameObject barrier;
    [SerializeField] private float speedBarrier;
    [SerializeField] private float reloadBarrier;
    private float timerdBarrier;
    private bool isBarrierAttack = false;
    private int lastBarrierAttack = 0;
    int pattern;
    int count;
    private List<GameObject> barriers;
    Dictionary<string, Vector3> positionBarriers = new Dictionary<string, Vector3>
    {
        {"Left", new Vector3(-11,0,100)},
        {"Right", new Vector3(0,0,100)},
        {"Up", new Vector3(0,0,100)},
        {"Down", new Vector3(0,-11,100)},
    };
    Dictionary<string, Quaternion> rotationBarriers = new Dictionary<string, Quaternion>
    {
        { "Vertical", Quaternion.Euler(0, 0, 0) },
        { "Horizontal", Quaternion.Euler(0, 0, 90) }
    };
    private string[][] orderPosition = new string[][]
    {
        new string[] {"Left", "Right", "Up", "Down", "Left", "Right", "Up", "Down", "Left", "Right"},
        new string[] {"Left", "Right", "Left", "Up", "Down","Up", "Left", "Right", "Left", "Up", "Down","Up"},
        new string[] {"Left", "Up", "Down", "Left", "Right", "Up", "Left", "Right", "Left", "Up", "Down", "Left", },
    };
    private string[][] orderRotation = new string[][]
    {
        new string[] {"Vertical", "Vertical", "Horizontal", "Horizontal", "Vertical", "Vertical", "Horizontal", "Horizontal", "Vertical", "Vertical"},
        new string[] {"Vertical", "Vertical", "Vertical", "Horizontal", "Horizontal","Horizontal", "Vertical", "Vertical", "Vertical", "Horizontal", "Horizontal","Horizontal"},
        new string[] {"Vertical", "Horizontal", "Horizontal", "Vertical", "Vertical", "Horizontal", "Vertical", "Vertical", "Vertical", "Horizontal", "Horizontal", "Vertical", },
    };





    void Start()
    {
        netPoints = MakeMainPoint();
        waveSquad = new List<GameObject>();
        barriers = new List<GameObject>();
        switchH = InputSystem.actions.FindAction("switchH");
        patterns = np.GeneratePatterns();
        waveOrder = waveGenerator();
        timerAsteroid = reloadAsteroid;
        waveCounter = 0;
        
    }
    private void FixedUpdate()
    {
        points += 1;
        scoreText.text = "SCORE: " + points;
        //Debug.Log(points);
    }

    void Update()
    {
        if (timerReloadW / reloadSwitchWorld <= 0) reloadBar.fillAmount = 1;
        else reloadBar.fillAmount = timerReloadW / reloadSwitchWorld ;

        //check asteroid attack
        if (waveCounter % 2 == 0 && 
            waveCounter % 4 != 0 && 
            waveCounter != 0 && 
            waveSquad.Count == 0 && 
            !isAsteroidAtteack  && 
            lastAsteroidWave != waveCounter)
        {
            isAsteroidAtteack = true;
            timerAsteroidAttack = durationAsteroidAttack;
            lastAsteroidWave = waveCounter;

        }
        if (isAsteroidAtteack)
        {
            if (timerAsteroid <= 0)
            {
                spawnAsteroids(7, speedAsteroid * 1.5f);
                timerAsteroid = reloadAsteroid;
            }
            else timerAsteroid -= Time.deltaTime;
            
            timerAsteroidAttack -= Time.deltaTime;
            if (timerAsteroidAttack <= 0) isAsteroidAtteack = false;
        }

        //check barrier attack
        if (waveCounter % 4 == 0 &&
            waveCounter != 0 &&
            waveSquad.Count == 0 &&
            !isBarrierAttack &&
            lastBarrierAttack != waveCounter)
        {
            count = 0;
            pattern = Random.Range(0, 3);
            isBarrierAttack = true;
            lastBarrierAttack = waveCounter;
        }

        if (isBarrierAttack)
        {
            barriers.RemoveAll(x => x == null);

            if (count < orderPosition[pattern].Length)
            {
                BarrierAttack(speedBarrier, pattern);
            }
            else if (barriers.Count == 0)
            {
                isBarrierAttack = false;
            }
        }
        //Check Win
        if (waveCounter == waveQuanity)
        {
            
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
        if (timerDurationW <= 0) world = World.Heaven;
        if(world == World.Heaven)
        {
            ColorUtility.TryParseHtmlString("#010013", out Color color);
            Camera.main.backgroundColor = color;

            light.intensity = 1.5f;
            light.color = color;
            timerDurationW = durationSwitchWorld;
        }
        //Switch world
        if (switchH.WasPressedThisFrame() && world == World.Heaven && timerReloadW <= 0)
        {
            world = World.Hell;
            timerReloadW = reloadSwitchWorld;
        }
        else timerReloadW -= Time.deltaTime;
        timerDurationW -= Time.deltaTime;
        //Wave
        if (spawnFlag && !isAsteroidAtteack && !isBarrierAttack)
        {
            waveSquad = SpawnPattern(waveOrder[waveCounter]);
            spawnFlag = false;
            waveCounter++;
        }
        else waveCheck();
        //Asteroid
        
        if(timerAsteroid <= 0 && !isAsteroidAtteack && !isBarrierAttack)
        {
            spawnAsteroids(2, speedAsteroid);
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
    ///------------------------------
    void spawnAsteroid()
    {
        int[] position = GeneratePosNet();
        GameObject asteroid = Spawn(objs[3], new Vector3(position[0] * 2.46f, position[1] * 1.38f, 100f));
        asteroidOnScene[position[0] + 2, position[1] + 2] = asteroidOnScene[position[1] + 2, position[0] + 2] == null ? asteroid : null ;
    }

    void spawnAsteroids(int quanity, float speed)
    {
        {
            quanity = Random.Range(quanity - 1, quanity + 2);
            for (int i = 0; i < quanity; i++)
            {
                int[] position = GeneratePosNet();
                Collider[] colliders = Physics.OverlapSphere(new Vector3(position[0] * 2.46f, position[1] * 1.38f, 7.5f), 0.5f);

                if (colliders.Length == 0 && asteroidOnScene[position[0] + 2, position[1] + 2] == null)
                {
                    GameObject asteroid = Spawn(objs[3], new Vector3(position[0] * 2.46f, position[1] * 1.38f, 100f));
                    asteroid.GetComponent<barrierMovement>().ChangeSpeed(speed);
                    asteroidOnScene[position[0] + 2, position[1] + 2] = asteroid;
                }
            }

        }
    }

    int[] GeneratePosNet()
    {
        return new int[] {Random.Range(-2, 3), Random.Range(-2, 3)};
    }

    public void PointsIncrease(int increase)
    {
        points += increase;
    }

    //-------BarrierAttack------
    void BarrierAttack(float speedBarier,int pattern)
    {
        timerdBarrier -= Time.deltaTime;
        if(timerdBarrier <= 0)
        {
            timerdBarrier = reloadBarrier;
            barriers.Add(Instantiate(barrier, positionBarriers[orderPosition[pattern][count]], rotationBarriers[orderRotation[pattern][count]]));
            count++;
        }
        
    }
}



public enum World { Hell, Heaven };

