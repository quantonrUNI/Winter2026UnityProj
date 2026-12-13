using UnityEngine;

public class LowerFloorTeleporterScript : MonoBehaviour
{
    private float teleportDistance = -5.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")) //if its the player teleport them to the same place but just on the lower floor so it looks like they went up to the same floor
        {
            Vector3 pos = other.gameObject.transform.position;
            other.gameObject.transform.position = new Vector3(pos.x, pos.y + teleportDistance, pos.z);
        }
    }
}
