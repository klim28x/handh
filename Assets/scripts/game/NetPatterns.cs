using UnityEngine;

public class NetPatterns : MonoBehaviour
{
    public int[,,] patterns = new int[10, 5, 5];
    int modifier = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GeneratePatterns();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int[,,] GeneratePatterns()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                for (int k = 0; k < 5; k++)
                {
                    int flag = Random.Range(0, 2 + modifier);
                    patterns[i, j, k] = flag == 0 ? 0 : 1;
                }
            }
        }
        return patterns;
    }

}
//public int[,,] patterns =
//{
//    {
//        { 1, 0, 1, 0, 1 },
//        { 0, 0, 0, 0, 0 },
//        { 1, 0, 0, 0, 1 },
//        { 0, 0, 0, 0, 0 },
//        { 1, 0, 1, 0, 1 }
//    },

//    {
//        { 0, 0, 1, 0, 0 },
//        { 0, 0, 0, 0, 0 },
//        { 1, 0, 0, 0, 1 },
//        { 0, 0, 0, 0, 0 },
//        { 0, 0, 1, 0, 0 }
//    },

//    {
//        { 0, 0, 0, 0, 0 },
//        { 0, 1, 0, 1, 0 },
//        { 0, 0, 0, 0, 0 },
//        { 0, 1, 0, 1, 0 },
//        { 0, 0, 0, 0, 0 }
//    },

//};