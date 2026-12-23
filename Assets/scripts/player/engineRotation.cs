using UnityEngine;

public class engineRotation : MonoBehaviour
{
    [SerializeField] private GameObject starship;
    [SerializeField] private float speedRotation = 3f;
    private StarshipControl starshipCtrl;
    private Vector3 starshipDirection;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        starshipCtrl = starship.GetComponent<StarshipControl>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
        starshipDirection = starshipCtrl.moveDirectionForEngine;
        Quaternion rotation = Quaternion.Euler(new Vector3(starshipDirection.y * -15, starshipDirection.x * 20, 0));
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation ,speedRotation * Time.deltaTime);
    }
}
