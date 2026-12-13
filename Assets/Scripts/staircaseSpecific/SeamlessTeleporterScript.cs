using UnityEngine;

public class SeamlessTeleporterScript : MonoBehaviour
{
    /*
        a problem i encountered trying to program this was how to make it go both ways, because making a teleporter one way is simple, but having the same script go both ways is
        more efficient, but more of a challenge, so i guess i could put this as optimisation too. basically, i got this working by adding two bools, justTeleported and 
        readyToDispelJustTeleported. just teleported is toggled on right after a teleport, and it is a static variable, which means both objects share it and if it changes for one
        it changes for the other. this means that once the player is teleported and the object toggles it on, the next object knows, oh this object was just teleported, even though
        it is in my trigger, I am not going to teleport it. readyToDispelJustTeleported now needs to exist individually on each object to manage the reassignment of justTeleported.
        for example, originally i had justTeleported set to false as soon as OnTriggerExit was called, assuming that once the player teleports to inside the next teleporter, as
        soon as they leave that next teleporter they will set justTeleported back to false. however, this logic is also called once the player leaves the original teleporter,
        which is why readyToDispel is necessary, as it only toggles on when the player teleports to a teleporter, allowing for correct assignment of justTeleported back to false.

        I also had a really frustrating bug programming this code, that being the first teleport there worked fine, but going back was very buggy and triggered the teleport
        over and over. I solved this bug by making a trace table and discovered that i just never set readyToDispel back to false.

        After writing this i encountered an annoying problem where if the collider was inside the teleporter and moved back towards the way it came from it would go back without
        teleporting back. This is hard to explain without showing it but I hope whoever is reading this understands. after a while of bug fixing i figured out to fix it i would 
        have to ditch all this logic i spent ages planning and just space the teleporters apart by double the width of the camera collider. at least i got it working but it is now 
        much less impressive code which is frustrating. I have left the old logic in, commented out because it is still useful logic I might need later.
     */

    //static bool justTeleported = false;
    /// <summary>
    /// Determines whether teleportation targets the Weird Steps area.bool readyToDispelJustTeleported = false;
    /// </summary>
    [SerializeField] bool toWeirdSteps = true; //going to the next steps or not
    [SerializeField] GameObject player;
    [SerializeField] float teleportDistanceX = 0f;
    [SerializeField] float teleportDistanceY = 0f;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.tag);
        if (other.CompareTag("MainCamera")) // && !justTeleported)
        {
            Vector3 pos = player.gameObject.transform.position;
            //justTeleported = true;
            if (toWeirdSteps)
            {
                Debug.Log(teleportDistanceX);
                player.gameObject.transform.position = new Vector3(pos.x + teleportDistanceX, pos.y, pos.z);
            }
            else
            {
                player.gameObject.transform.position = new Vector3(pos.x - teleportDistanceX, pos.y, pos.z); //if the player goes back this should teleport them back
            }

            
            //Debug.Log("justTeleported set to true on " + gameObject.name);
        }
        /*
        else if(other.tag == "MainCamera") //if the player has entered it from teleporting allow this OnTriggerExit to work
        {
            readyToDispelJustTeleported = true;
            Debug.Log("ready to dispel");
        }
         */

    }

    
    private void OnTriggerExit(Collider other)
    {

        /*
            if (readyToDispelJustTeleported){
            justTeleported = false;
            readyToDispelJustTeleported = false;
            Debug.Log("justTeleported set to false on " + gameObject.name);
        }
        else
        {

        }
         */
    }
    
}
