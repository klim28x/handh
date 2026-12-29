
using System.Collections;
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
    public World world;
    private bool flagAttack;

    public GameController gc;
    private float hp;
    private float reloadTimer;
    private float timerAttack;
    private bool isAttack;
    //private float zMain = 20 ;

    private GameObject attackContinou;
    [Header("Shaking")]
    [SerializeField] private float freqency = 0.2f;
    [SerializeField] private float amplitude = 0.1f;
    private Ray attackZone;
    private int layerMask;
    private RaycastHit hit;
    private Vector3 startPostion;
    private float seedX;
    private float seedY;

    [Header("Movement")]
    public bool isMoveEnemy = true;
    public bool isVerticalMove = true;

    // SpawnEffect
    private bool isSpawn = false;
    private GameObject warningObject;

    void Start()
    {
        if (Random.Range(0, 2) == 0)
        {
            world = World.Hell;
        }
        else
        {
            world = World.Heaven;
        }

        startPostion = transform.position;
        hp = maxHp;
        reloadTimer = 1.5f;

        layerMask = ~(1 << LayerMask.NameToLayer("Bullet"));

        seedX = Random.Range(0f, 100f);
        seedY = Random.Range(0f, 100f);
    }

    void Update()
    {
        flagAttack = gc.world == world ? true : false;

        //HP check
        if (hp <= 0)
        {
            gc.PointsIncrease(100);
            Die();
        }
        //Time attack
        if (flagAttack)
        {
            if (timerAttack > 0)
            {
                Attack();
                timerAttack -= Time.deltaTime;
            }
            else if (isAttack)
            {
                if (attackContinou != null)
                {
                    Destroy(attackContinou);
                    attackContinou = null;
                }

                isAttack = false;
            }

            //Check reload
            if (!isAttack && reloadTimer <= 0)
            {
                isSpawn = false;
                Attack();
                AttackDetailing();
                isAttack = true;
                reloadTimer = reloadTime;
                timerAttack = durationAttack;
            }
        }
        else
        {
            if (attackContinou != null)
            {
                Destroy(attackContinou);
                attackContinou = null;
            }

            if (isAttack)
            {
                isAttack = false;
                timerAttack = 0;
            }

            if (warningObject != null)
            {
                Destroy(warningObject);
                warningObject = null;
            }
        }

        // SpawnEffect
        if (flagAttack && reloadTimer <= 1f && reloadTimer > 0f && !isSpawn)
        {
            StartCoroutine(SpawnEffect());
        }

        if (reloadTimer > 0)
            reloadTimer -= Time.deltaTime;

        if (isMoveEnemy)
        {
            EnemyMove(0, 0);
        }
        else
        {
            float x = (Mathf.PerlinNoise(Time.time * freqency + seedX, 0) - 0.5f) * 2;
            float y = (Mathf.PerlinNoise(0, Time.time * freqency + seedY) - 0.5f) * 2;
            transform.position = startPostion + new Vector3(x, y, 0) * amplitude;
        }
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
        if (Physics.SphereCast(attackZone, 1f, out hit, 25, layerMask))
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
        attackContinou = Instantiate(attackMesh, new Vector3(transform.position.x, transform.position.y, transform.localPosition.z - 16), Quaternion.Euler(0, 0, 0), transform);
        attackContinou.GetComponent<SwitchColor>().gc = gc;
    }

    // SpawnEffect
    IEnumerator SpawnEffect()
    {
        isSpawn = true;

        warningObject = Instantiate(
            attackMesh,
            new Vector3(transform.position.x, transform.position.y, transform.position.z - 16),
            Quaternion.Euler(0, 0, 0),
            transform
        );
        warningObject.GetComponent<SwitchColor>().gc = gc;

        yield return new WaitForSeconds(0.3f);

        if (warningObject != null)
            Destroy(warningObject);
    }

    void EnemyMove(float xPos, float yPos)
    {
        if (isVerticalMove)
        {
            Vector3 direction = Vector3.up;
            Vector3 position = transform.position;

            if (position.y >= 1.38f * 2 && speed > 0)
                speed = -speed;

            if (position.y <= 1.38f * -2 && speed < 0)
                speed = -speed;

            Vector3 movePosition = direction * speed * Time.deltaTime;
            position += movePosition;
            position.y = Mathf.Clamp(position.y, -1.38f * 2, 1.38f * 2);
            transform.position = position;
        }
        else
        {
            Vector3 direction = Vector3.left;
            Vector3 position = transform.position;

            position.y = Mathf.Clamp(position.y, 1.38f * -2, 1.38f * 2);

            if (position.x >= 2.46f * 2 && speed < 0)
                speed = -speed;

            if (position.x <= 2.46f * -2 && speed > 0)
                speed = -speed;

            Vector3 movePosition = direction * speed * Time.deltaTime;
            position += movePosition;
            position.x = Mathf.Clamp(position.x, -2.46f * 2, 2.46f * 2);
            transform.position = position;
        }
    }

    void Initilize(GameController GC)
    {
        gc = GC;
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
