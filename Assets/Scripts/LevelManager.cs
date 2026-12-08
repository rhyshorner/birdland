using System.Collections;
using System.Collections.Generic;
using System.Linq;
//using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public string sceneToLoad;

    [SerializeField] private GameObject levelButton;
    [SerializeField] private Transform levelButtonParent;

    private void Start()
    {
        List<string> scenes = new List<string>{ "birdland", "witchland", "Car Race" };
        // get the names of each scene added to the build settings
        //List<string> scenes = UnityEditor.EditorBuildSettings.scenes
        //    .Where(scene => scene.enabled && !scene.path.Contains("MainMenu"))
        //    .Select(scene => System.IO.Path.GetFileNameWithoutExtension(scene.path))
        //    .ToList();

        // create a button for each scene found
        GameObject _newButton = new GameObject();
        foreach (var scene in scenes)
        {
            _newButton = Instantiate(levelButton, levelButtonParent);
            _newButton.AddComponent<Button>().onClick.AddListener(() => LoadLevel(scene));
            _newButton.GetComponentInChildren<Text>().text = scene;
        }

        // the way that Udemy tutorial showed
        //for (int i = 1; i < SceneManager.sceneCountInBuildSettings; i++)
        //{
        //    string sceneName = "Level " + i;

        //    GameObject newButton = Instantiate(levelButton, levelButtonParent);
        //    newButton.AddComponent<Button>().onClick.AddListener(() => LoadLevel(sceneName));
        //    newButton.GetComponentInChildren<Text>().text = sceneName;
        //}
    }


    public void LoadLevel(string sceneName) => SceneManager.LoadScene(sceneName);
    public void ExitGame() => Application.Quit();
}
