using UnityEngine;

public class toggleLightTriggerScript : MonoBehaviour
{
    //had a bug here where the ontriggerenter debug line would print but the line wouldnt do anything
    //this was because the light was set as disabled in the main scene and i guess it meant it couldnt initially load into this script properly

    [SerializeField] Light light;
    [SerializeField] bool initiallyOn = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light.enabled = initiallyOn;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("player detected");
            light.enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("player leaving");
            light.enabled = false;
        }
    }
}
