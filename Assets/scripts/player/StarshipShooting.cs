using UnityEngine;
using UnityEngine.InputSystem;

public class StarshipShooting : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField]private Starship starship;
    [SerializeField]public Material beamMaterial;
    [SerializeField] private GameController gc;
    private float reload;
    private AudioSource audio;
    private GameObject newBullet;
    private InputAction shoot;
    LineRenderer beam;
    int layerMask;
    RaycastHit hit;
    float targetBeam;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audio = GetComponent<AudioSource>();
        reload = starship.reload;
        beam = gameObject.AddComponent<LineRenderer>();
        beam.startWidth = 0.01f;
        beam.positionCount = 2;
        beam.material = beamMaterial;
        //beam.startColor = (Color.red);
        //beam.endColor = Color.red;

        shoot = InputSystem.actions.FindAction("Shoot");
        //bullet.GetComponent<bulletMove>().Initialize(starship);
    }

    // Update is called once per frame
    void Update()
    {
        if (shoot.WasPerformedThisFrame() && reload <= 0)
        {
            Vector3 gunPos = transform.position;
            gunPos.z += 0.1f;
            newBullet = Instantiate(bullet, gunPos , Quaternion.Euler(90, 0, 0));
            newBullet.GetComponent <Bullet>().Initialize(starship,gc);

            reload = starship.reload;

            if (audio != null)
            {
                audio.Play();
            }
        }
        reload -= Time.deltaTime;

        RaycastHit hit;
        layerMask = ~(1 << LayerMask.NameToLayer("Bullet") | LayerMask.NameToLayer("Starship"));
        Ray ray = new Ray(transform.position, Vector3.forward);
        if (Physics.Raycast(ray, out hit, 50, layerMask))
        {
            if (hit.collider != null)
            {
                targetBeam = hit.collider.transform.position.z - transform.position.z;
            }
        }
        else  targetBeam = 50f; ;

        beam.SetPosition(0, transform.position);
        beam.SetPosition(1, new Vector3(transform.position.x, transform.position.y, transform.position.z + targetBeam));
        //Ray beam = new Ray(transform.position, Vector3.forward);
         
    }

}
