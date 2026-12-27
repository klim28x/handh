using System.Collections;
using UnityEngine;

public class VerticalAttack : MonoBehaviour
{
    [SerializeField] private float reload = 5f;
    [SerializeField] private float durationAttack = 2f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float pos;
    [SerializeField] private GameObject attack;

    private float reloadTimer;
    private float timerAttack;
    private float damageTimer;

    private bool isAttack;
    private bool isSpawn;

    private GameObject warningObject;
    private GameObject attackObject;

    void Start()
    {
        reloadTimer = reload;
        GeneratePos();
    }

    void Update()
    {
        reloadTimer -= Time.deltaTime;

        // Предупреждение перед атакой
        if (reloadTimer <= 1f && reloadTimer > 0f && !isSpawn)
        {
            StartCoroutine(SpawnEffect());
        }

        // Начало атаки
        if (reloadTimer <= 0f)
        {
            StartAttack();
        }

        // Продолжительность атаки
        if (isAttack)
        {
            timerAttack -= Time.deltaTime;
            damageTimer -= Time.deltaTime;

            if (damageTimer <= 0f)
            {
                Attack();
                damageTimer = 0.2f;
            }

            if (timerAttack <= 0f)
            {
                EndAttack();
            }
        }
    }

    void GeneratePos()
    {
        pos = Random.Range(-1, 2) * 2f;
    }

    void StartAttack()
    {
        Attack();
        attackObject = Instantiate(
            attack,
            new Vector3(-5, pos, 0),
            Quaternion.Euler(0, 0, 90)
        );

        isAttack = true;
        timerAttack = durationAttack;
        damageTimer = 0.2f;

        reloadTimer = reload;
        isSpawn = false;
    }

    void Attack()
    {
        Ray ray = new Ray(new Vector3(-5, pos, 0), Vector3.right);

        if (Physics.SphereCast(ray, 1f, out RaycastHit hit))
        {
            GameObject obj = hit.collider.gameObject;

            if (obj.CompareTag("Starship"))
            {
                Starship ship = obj.GetComponent<Starship>();

                if (ship != null)
                    ship.TakeDamage(damage);
            }
        }
    }

    void EndAttack()
    {
        isAttack = false;

        if (attackObject != null)
            Destroy(attackObject);

        GeneratePos();
    }

    IEnumerator SpawnEffect()
    {
        isSpawn = true;

        warningObject = Instantiate(
            attack,
            new Vector3(-5, pos, 0),
            Quaternion.Euler(0, 0, 90)
        );

        yield return new WaitForSeconds(0.4f);

        if (warningObject != null)
            Destroy(warningObject);
    }
}