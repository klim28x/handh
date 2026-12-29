using UnityEngine;
using UnityEngine.UI;

public class Starship : MonoBehaviour
{
    public World world;
    public float HP = 50f;
    public float speed = 5f;
    public float durationResistance = 2;
    public GameController gc;
    public Image hpBar;

    [Header("GUN")]
    public float damage;
    public float reload;
    public float speedBullet;

    [Header ("DASH")]
    public float dashSpeedMultiple = 2f;
    public float nowDashSpeedMultiple = 2f;
    public float dashDuration = 0.5f;
    public float dashReload = 2f;

    private float maxHP;
    private float timerResistance;
    
    
    private void Awake()
    {
        maxHP = HP;
        timerResistance = durationResistance;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hpBar.fillAmount = HP / maxHP;

        world = gc.world;

        if (timerResistance >= 0) timerResistance -= Time.deltaTime;
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barrier") && timerResistance <= 0)
        {
            //Debug.Log("Collision with: " + other.name);
            TakeDamage(10);
            timerResistance = durationResistance;
        }
    }

    public void TakeDamage(float damage)
    {
        if(timerResistance <= 0)
        {
            timerResistance = durationResistance;
            HP -= damage;
            if (HP <= 0) Die();
            Debug.Log($"{HP}/{maxHP}");
        }
        

    }

    public void Heal(float heal)
    {
        HP += heal;
        if (HP > maxHP)
        {
            HP = maxHP;
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
