using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    public static SceneManagerScript sceneManagerInstance { get; private set; } //allows scene switching trigger to access it without searching for it

    [SerializeField] List<string> dreamSceneNames; //make sure to add scenes to build profiles as well
    readonly List<string> unvisited = new List<string>(); //readonly means itll always point at the unvisited list you cant set it equal to a different list or sumthin

    private void Awake()
    {
        if(sceneManagerInstance != null) //because scenemanagerinstance is static it will persist throughout scene switches. basically only the first time the scenemanager exists will this code run (hopefully) even if the object exists in other scenes or the first scene is reloaded
        {
            Destroy(gameObject); 
            return;
        }
        sceneManagerInstance = this;
        DontDestroyOnLoad(gameObject); //dont kill this when going to next scene
        RefillPool(); //fills pool of scenes back up incase i dont have time to make an ending scene i can just loop the scenes once theyve seen all of them
    }

    void RefillPool()
    {
        unvisited.Clear();
        unvisited.AddRange(dreamSceneNames);
    }

    public void LoadRandomDreamScene() //to call from another script just write SceneManagerScript.sceneManagerInstance.LoadRandomDreamScene();
    {
        if (unvisited.Count == 0)
        {
            RefillPool(); //todo: change to final scene if I get an idea for it (maybe waking up from dreams?)
        }

        int i = Random.Range(0, unvisited.Count); //this counts as the random thing for mark scheme!! gets a random number between 0 and the amount of scenes left - 1
        string next = unvisited[i]; //get the name of the next scene
        unvisited.RemoveAt(i);

        SceneManager.LoadScene(next);
    }
}
