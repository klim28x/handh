using UnityEngine;
using UnityEngine.LightTransport;

public class SwitchColor : MonoBehaviour
{
    [SerializeField] public GameController gc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

            if (gc.world == World.Hell)
        {
            if (GetComponent<Light>() != null)
            {
                ColorUtility.TryParseHtmlString("#BC2218", out Color color);
                Light light = GetComponent<Light>();
                light.color = color;
                light.intensity = 2;

            }
            else if (GetComponent<StarshipShooting>() != null)
            {
                ColorUtility.TryParseHtmlString("#BC2218", out Color color);
                StarshipShooting obj = GetComponent<StarshipShooting>();
                obj.beamMaterial.SetColor("_EmissionColor", color);

            }
            else if (GetComponent<Bullet>() != null)
            {
                ColorUtility.TryParseHtmlString("#BC2218", out Color color);
                Renderer obj = GetComponent<Renderer>();
                Light light = GetComponentInChildren<Light>();
                obj.material.SetColor("_EmissionColor", color);
                light.color = color;
            }
            
            
          
        }
        else
        {
            if (GetComponent<Light>() != null)
            {
                ColorUtility.TryParseHtmlString("#147CB4", out Color color);
                Light light = GetComponent<Light>();
                light.color = color;
                light.intensity = 1;
            }
            else if (GetComponent<StarshipShooting>() != null)
            {
                ColorUtility.TryParseHtmlString("#147CB4", out Color color);
                StarshipShooting obj = GetComponent<StarshipShooting>();
                obj.beamMaterial.SetColor("_EmissionColor", color);

            }
            else if (GetComponent<Bullet>() != null)
            {
                ColorUtility.TryParseHtmlString("#147CB4", out Color color);
                Renderer obj = GetComponent<Renderer>();
                Light light = GetComponentInChildren<Light>();
                obj.material.SetColor("_EmissionColor", color);
                light.color = color;
            }
            

        }

        if(GetComponent<Enemy>() != null)
        {
            if(GetComponent<Enemy>().world == World.Hell)
            {
                ColorUtility.TryParseHtmlString("#BC2218", out Color color);

                Light[] lights = GetComponentsInChildren<Light>();
                foreach (Light light in lights)
                {
                    light.color = color;
                    light.intensity = 2;
                }
            }
            else
            {
                ColorUtility.TryParseHtmlString("#147CB4", out Color color);
                Light[] lights = GetComponentsInChildren<Light>();
                foreach (Light light in lights)
                {
                    light.color = color;
                    light.intensity = 2;
                }
            }
        }
        if (CompareTag("Laser"))
        {
            
            if (gc.world == World.Hell && !gameObject.name.StartsWith("laserVert"))
            {
                ColorUtility.TryParseHtmlString("#BC2218", out Color color);
                Transform beam = transform.Find("beam");
                ParticleSystemRenderer obj = beam.GetComponent<ParticleSystemRenderer>();
                obj.material.SetColor("_EmissionColor", color);
                
            }
            else
            {
                ColorUtility.TryParseHtmlString("#147CB4", out Color color);
                Transform beam = transform.Find("beam");
                ParticleSystemRenderer obj = beam.GetComponent<ParticleSystemRenderer>();
                if(gameObject.name.StartsWith("laserVert")) obj.material.SetColor("_EmissionColor", color * 5f);
                else obj.material.SetColor("_EmissionColor", color);
            }
        }
    }
}
