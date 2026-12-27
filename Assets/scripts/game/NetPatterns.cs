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
                    int flag = Random.Range(0, 101);
                    patterns[i, j, k] = flag <= 30 + modifier && k != 2 ? 1 : 0;

                }
            }

            int posMove = Random.Range(0, 5);
            int direction = 1;//Random.Range(0, 2);
            while (posMove == 2)
            {
                posMove = Random.Range(0, 5);
            }

            if (direction == 1)
            {
                int[] flag = new int[5];
                int quanity = Random.Range(2, 4);
                int count = 0;

                while (count < quanity)
                {
                    int pos = Random.Range(0, 5);

                    if (pos == 2 || flag[pos] == 1)
                        continue;

                    flag[pos] = 1;
                    count++;
                }
                for (int f = 0; f < 5; f++)
                {
                    for (int o = 0; o < 5; o++)
                    {
                        if (flag[f] == 1)
                        patterns[i, o, f] = 2;
                    }
                }
                
            }
            else
            {
                for (int o = 0; o < 5; o++)
                {
                    patterns[i, o, posMove] = 3;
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