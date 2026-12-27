using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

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
    private Transform pivot;
    // dash parameters
    private float nowDashSpeedMultiple;
    private float dashSpeedMultiple;
    private float dashDuration;
    private float dashReload;
    private bool isDashing;
    private float dashTimer;
    private float dashReloadTimer;

    private void Awake()
    {
        speed = gameObject.GetComponent<Starship>().speed;
        nowDashSpeedMultiple = gameObject.GetComponent<Starship>().nowDashSpeedMultiple;
        dashSpeedMultiple = gameObject.GetComponent<Starship>().dashSpeedMultiple;
        dashDuration = gameObject.GetComponent<Starship>().dashDuration;
        dashReload = gameObject.GetComponent<Starship>().dashReload;
        pivot = transform.Find("pivotStarship");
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
        if (dashInput.WasPressedThisFrame() && dashReloadTimer <= 0)
        {
            dashTimer = dashDuration;
            dashReloadTimer = dashReload;
            StartCoroutine(RotateDash());
        }
        dashReloadTimer -= Time.deltaTime;
        IsDashing();
        
        //movement
        //if (!isDashing)
        //{
        directionMove = moveInput.ReadValue<Vector2>();
        //}
        //else
        //{
        //    directionMove = oldDirection;
        //}
        Vector3 move = new Vector3(directionMove.x * speed, directionMove.y * speed, 0);
        controler.Move(move * Time.deltaTime * nowDashSpeedMultiple);
        PositionLimit();
        moveDirectionForEngine = directionMove;
        oldDirection = directionMove;
        if (!isDashing) miniRoation();

    }

   public bool IsDashing()
    {
        if (dashTimer >= 0)
        {
            dashTimer -= Time.deltaTime;
            nowDashSpeedMultiple = dashSpeedMultiple;
            isDashing = true;
            return true;
        }
        else
        {
            isDashing = false;
            nowDashSpeedMultiple = 1;
            return false;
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
        position.y = Mathf.Clamp(position.y, leftLimit.y + 1, rightLimit.y - 1f);
        position.z = 0;
        transform.position = position;
        //Debug.Log("1,1:" + rightLimit);
        //Debug.Log("0,0:" + leftLimit);
    }

    void miniRoation()
    {
        Quaternion rotation = Quaternion.Euler(new Vector3(moveDirectionForEngine.y * -4f, moveDirectionForEngine.x * 5f, moveDirectionForEngine.x * 10f));
        pivot.transform.rotation = Quaternion.Slerp(pivot.transform.rotation, rotation, 5f * Time.deltaTime);
    }

    IEnumerator RotateDash()
    {
        float elapsed = 0f;
        while( elapsed < dashDuration)
        {
            float progress = elapsed / dashDuration;
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            elapsed += Time.deltaTime;
            pivot.transform.localRotation = Quaternion.Euler(0, 0, 360 * smoothProgress);
            yield return null;
        }
        pivot.transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}
