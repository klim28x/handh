using UnityEngine;
using UnityEngine.InputSystem;

public class StarshipShooting : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    private GameObject newBullet;
    private InputAction shoot;
    [SerializeField]private Starship starship;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
            newBullet.GetComponent <bulletMove>().Initialize(starship);
        }
    }
}
