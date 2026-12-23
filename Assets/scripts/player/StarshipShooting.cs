using UnityEngine;
using UnityEngine.InputSystem;

public class StarshipShooting : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    private InputAction shoot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shoot = InputSystem.actions.FindAction("Shoot");
    }

    // Update is called once per frame
    void Update()
    {
        if (shoot.WasPressedThisFrame())
        {
            Vector3 gunPos = transform.position;
            gunPos.z += 0.1f;
            Instantiate(bullet, gunPos , Quaternion.Euler(90, 0, 0));
        }
    }
}
