using UnityEngine;
using UnityEngine.InputSystem;

public class StarshipControl : MonoBehaviour
{
    // movement parameters
    private float speed;
    private CharacterController controler;
    private Camera camera;
    private InputAction moveInput;
    private InputAction dashInput;
    private Vector2 directionMove;
    private Vector2 oldDirection;
    public Vector3 moveDirectionForEngine;
    // dash parameters
    private float dashSpeedMultiple;
    private float dashDuration;
    private bool isDashing;
    private float dashTimer;

    private void Awake()
    {
        speed = gameObject.GetComponent<Starship>().speed;
        dashSpeedMultiple = gameObject.GetComponent<Starship>().dashSpeedMultiple;
        dashDuration = gameObject.GetComponent<Starship>().dashDuration;
    }

    void Start()
    {
        controler = GetComponent<CharacterController>();
        moveInput = InputSystem.actions.FindAction("Move");
        dashInput = InputSystem.actions.FindAction("Dash");
        camera = Camera.main;
    }

    void Update()
    {
        // check dash
        if (dashInput.WasPressedThisFrame())
        {
            dashTimer = dashDuration;
        }
        IsDashing();
        //movement
        if (!isDashing)
        {
            directionMove = moveInput.ReadValue<Vector2>();
        }
        else
        {
            directionMove = oldDirection;
        }
        Vector3 move = new Vector3(directionMove.x * speed, directionMove.y * speed, 0);
        controler.Move(move * Time.deltaTime * dashSpeedMultiple);
        PositionLimit();
        moveDirectionForEngine = directionMove;
        miniRoation();
        oldDirection = directionMove;

    }

    void IsDashing()
    {
        if (dashTimer >= 0)
        {
            dashTimer -= Time.deltaTime;
            dashSpeedMultiple = 2;
            isDashing = true;
        }
        else
        {
            isDashing = false;
            dashSpeedMultiple = 1;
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


        position.x = Mathf.Clamp(position.x, leftLimit.x + 2, rightLimit.x - 2);
        position.y = Mathf.Clamp(position.y, leftLimit.y + 1, rightLimit.y - 1);
        position.z = 0;
        transform.position = position;
        //Debug.Log("1,1:" + rightLimit);
        //Debug.Log("0,0:" + leftLimit);
    }

    void miniRoation()
    {
        Quaternion rotation = Quaternion.Euler(new Vector3(moveDirectionForEngine.y * -4f, moveDirectionForEngine.x * 5f, moveDirectionForEngine.x * 10f));
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 5f* Time.deltaTime);
    }
}
