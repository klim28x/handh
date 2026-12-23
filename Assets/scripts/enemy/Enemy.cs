using UnityEngine;

public class Enemy : MonoBehaviour
{
    private enum World {Hell, Heaven }

    [SerializeField] float maxHp = 50f;
    [SerializeField] float damage = 5f;
    [SerializeField] float reloadTime = 5f;
    [SerializeField] float speed = 5f;//Maybe
    [SerializeField] World world;
    private float hp ;
    private float attackTimer ;

    void Awake()
    {
        hp = maxHp;
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (hp <= 0) Die();
    }


    Vector3[,] MakeMainPoint()
    {
        Vector3[,] mainPoint= new Vector3[4,4];
        float xStep = 2.83f ;
        float yStep = 1.54f;
        float z = 20;
        for (int i = 1; i < 5; i++)
        {
            for (int j = 1; j < 5; j++)
            {
                mainPoint[i-1,j-1] = new Vector3(xStep * j, yStep * i, z);
            }
        }
        return mainPoint;
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        Debug.Log($"{hp}/{maxHp}");
    }

    public void Heal(float heal)
    {
        hp += heal;
        if (hp > maxHp)
        {
            hp = maxHp;
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    public void Attack()//GARBAGE
    {
        if (attackTimer <= 0)
        {
            
        }
        
    }

}
//private Vector3 spawnPoint;
    // =
    //{
    //    { },
    //    { },
    //    { },
    //    { }
    //}