using UnityEngine;

public class GameNet : MonoBehaviour
{
    [SerializeField] private GameObject stuff;
    [SerializeField] private NetPatterns np;
    private Vector3[,] pointNet;
    private int[,,] patterns;

    void Start()
    {
        pointNet = MakeMainPoint();
        patterns = np.patterns;
        SpawnPattern(1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Vector3[,] MakeMainPoint()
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

    void Spawn(GameObject obj, Vector3 position = new Vector3())
    {
        Instantiate(obj, position, Quaternion.identity);
    }

    void SpawnWhorse(GameObject obj)
    {
        for (int i = 0; i < 5; i++)
            {
            for (int j = 0; j < 5; j++)
                {
                Spawn(obj, pointNet[i,j]);
                }
            }
    }

    void SpawnPattern(int num)
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (patterns[num,i,j] == 1)
                {
                    Spawn(stuff, pointNet[i, j]);
                }
            }
        }
    }
}
