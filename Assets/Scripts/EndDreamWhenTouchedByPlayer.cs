using UnityEngine;

public class EndDreamWhenTouchedByPlayer : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManagerScript.sceneManagerInstance.LoadRandomDreamScene();
        }
    }
}
