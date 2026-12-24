using UnityEngine;
using UnityEngine.InputSystem;

public class StarshipShooting : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField]private Starship starship;
    [SerializeField]private Material beamMaterial;
    private GameObject newBullet;
    private InputAction shoot;
    LineRenderer beam;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        beam = gameObject.AddComponent<LineRenderer>();
        beam.startWidth = 0.02f;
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
        if (shoot.WasPerformedThisFrame())
        {
            Vector3 gunPos = transform.position;
            gunPos.z += 0.1f;
            newBullet = Instantiate(bullet, gunPos , Quaternion.Euler(90, 0, 0));
            newBullet.GetComponent <Bullet>().Initialize(starship);
        }

        beam.SetPosition(0, transform.position);
        beam.SetPosition(1, new Vector3(transform.position.x, transform.position.y, 20));
        //Ray beam = new Ray(transform.position, Vector3.forward);
         
    }

}
