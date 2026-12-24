using UnityEngine;
using UnityEngine.InputSystem;

public class GameController : MonoBehaviour
{
    [SerializeField] private World world;
    [SerializeField] private Light light;
    private InputAction switchH;
   
    void Start()
    {
        switchH = InputSystem.actions.FindAction("switchH");
    }

    
    void Update()
    {
        if(world == World.Hell)
        {
            ColorUtility.TryParseHtmlString("#8E1523", out Color color);
            Camera.main.backgroundColor = color;

            light.intensity = 0.8f;
            light.color = color;
        }

        if(world == World.Heaven)
        {
            ColorUtility.TryParseHtmlString("#8CC0EB", out Color color);
            Camera.main.backgroundColor = color;

            light.intensity = 1.5f;
            light.color = color;
        }

        if (switchH.WasPressedThisFrame())
        {
            if (world == World.Hell) world = World.Heaven;
            else world = World.Hell;


        }
    }
}

public enum World { Hell, Heaven };