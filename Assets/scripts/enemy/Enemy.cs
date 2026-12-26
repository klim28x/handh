using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float maxHp = 50f;
    public float speed = 5f;//Maybe
    [Header("Attack")]
    [SerializeField] private GameObject attackMesh;
    public float damage = 5f;
    public float durationAttack = 3f;
    public float reloadTime = 4f;

    private World world;
    private float hp ;
    private float reloadTimer;
    private float timerAttack;
    private bool isAttack;
    //private float zMain = 20 ;

    private GameObject attackContinou;
    private Ray attackZone;
    private int layerMask;
    private RaycastHit hit;

    void Start()
    {
        hp = maxHp;
        reloadTimer = reloadTime;

        layerMask = ~(1 << LayerMask.NameToLayer("Bullet"));
    }

    void Update()
    {
        //HP check
        if (hp <= 0) Die();
        //Time attack
        if (timerAttack > 0)
        {
            Attack();
            timerAttack -= Time.deltaTime;
        }
        else if (isAttack)
        {
            Destroy(attackContinou);
        }
        //Check reload
        if (reloadTimer <= 0)
        {
            Attack();
            AttackDetailing();
            isAttack = true;
            reloadTimer = reloadTime;
            timerAttack = durationAttack;
        }
        else reloadTimer -= Time.deltaTime;

        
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

    public void Attack()
    {
        attackZone = new Ray(transform.position, Vector3.back);
        if (Physics.SphereCast(attackZone, 1f,out hit , 25, layerMask))
        {
            GameObject obj = hit.collider.gameObject;
            if (obj.CompareTag("Starship"))
            {
                obj.GetComponent<Starship>().TakeDamage(damage);
            }
        }
    
    }
    void AttackDetailing()
    {
        attackContinou = Instantiate(attackMesh, new Vector3(transform.position.x, transform.position.y, transform.position.z - 12), Quaternion.Euler(90, 0, 0), transform);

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