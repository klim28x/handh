using UnityEngine;

public class bulletMove : MonoBehaviour
{

    private float speed;
    private float damage;
    private Starship starship;

    private void Awake()
    {
        
    }

    void Start()
    {
        speed = starship.speedBullet;
        damage = starship.damage;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, 0, speed) * Time.deltaTime;
        if (transform.position.z > 50)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            
            collision.gameObject.GetComponent<Enemy>().TakeDamage(damage);
            Debug.Log("damn");
        }
    }

    public void Initialize(Starship ship)
    {
        starship = ship;
    }
}
