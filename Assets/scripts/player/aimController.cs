using UnityEngine;
using UnityEngine.InputSystem;

public class aimController : MonoBehaviour
{
    [SerializeField] private  bool isMouse;
    [SerializeField] private  bool isStarship;
    [SerializeField] private GameObject  starship;
    Camera camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = Camera.main;

    }

    // Update is called once per frame
    void Update()
    { if(isMouse)
        {
            Vector3 mousePos = Mouse.current.position.ReadValue();
            mousePos.z = 20;

            Vector3 positionAim = camera.ScreenToWorldPoint(mousePos);
            transform.position = positionAim;
            PositionLimit();
        }
    else if (isStarship)
        {
            Vector3 position = starship.transform.position;
            position.z = 20;
            transform.position = position;
        }
        
    }

    void PositionLimit()
    {
        Vector3 position = transform.position;

        Vector3 leftLimit = camera.ViewportToWorldPoint(new Vector3(
            0,
            0,
            Mathf.Abs(transform.position.z - camera.transform.position.z)));

        Vector3 rightLimit = camera.ViewportToWorldPoint(new Vector3(
            1,
            1,
            Mathf.Abs(transform.position.z - camera.transform.position.z)));


        position.x = Mathf.Clamp(position.x, leftLimit.x, rightLimit.x);
        position.y = Mathf.Clamp(position.y, leftLimit.y, rightLimit.y);
        transform.position = position;
    }
}
