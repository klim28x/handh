using UnityEngine;

public class engineRotation : MonoBehaviour
{
    [SerializeField] private GameObject starship;
    [SerializeField] private float speedRotation = 3f;
    private StarshipControl starshipCtrl;
    private Vector3 starshipDirection;
    private Quaternion targetRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        starshipCtrl = starship.GetComponent<StarshipControl>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!starshipCtrl.IsDashing())
        {
            starshipDirection = starshipCtrl.moveDirectionForEngine;

            targetRotation = Quaternion.Euler(
                starshipDirection.y * -15,
                starshipDirection.x * 20,
                0
            );
        }

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            speedRotation * Time.deltaTime
        );

    }
}
