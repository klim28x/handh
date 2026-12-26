using UnityEngine;

public class Bullet : MonoBehaviour
{

    private float speed;
    private float damage;
    private Starship starship;
    private GameController gc;
    private Rigidbody rigidbody;
    int layerMask;


    private void Awake()
    {
        
    }

    void Start()
    {
        GetComponent<SwitchColor>().gc = gc;
        rigidbody = GetComponent<Rigidbody>();
        speed = starship.speedBullet;
        damage = starship.damage;
        layerMask = ~(1 << LayerMask.NameToLayer("Bullet"));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Vector3 futurePosition = rigidbody.position + Vector3.forward * speed * Time.fixedDeltaTime;
        
        if (rigidbody.position.z >= 50) Destroy(gameObject);

        RaycastHit hit;
        Ray raycast = new Ray(transform.position, Vector3.forward);
        
        if(Physics.SphereCast(raycast, 0.4f, out hit, futurePosition.z - transform.position.z, layerMask))
        {
            GameObject obj = hit.collider.gameObject;
            if (obj.CompareTag("Enemy"))
            {
                obj.GetComponent<Enemy>().TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (obj.CompareTag("Coin"))
            {
                obj.GetComponent<Coin>().Die();
                Destroy(gameObject);
            }
        }
        rigidbody.MovePosition(futurePosition);
    }

    

    public void Initialize(Starship ship, GameController Gc)
    {
        starship = ship;
        gc = Gc;
    }
}

//private void OnCollisionEnter(Collision collision)
//{
//    if (collision.gameObject.CompareTag("Enemy"))
//    {

//        collision.gameObject.GetComponent<Enemy>().TakeDamage(damage);
//        Debug.Log("damn");
//        Destroy(gameObject);
//    }
//}