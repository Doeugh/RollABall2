using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DalgonaShapeTransporter : MonoBehaviour
{
    public PlayableDirector dalgonaCutscene;

    public string circleScene;
    public string triangleScene;
    public string starScene;

    public GameObject cutsceneCamera;
    public GameObject skipPrompt;

    private bool cutsceneStarted = false;
    private bool cutsceneFinished = false;

    private string selectedScene;

    private void Start()
    {
        if (cutsceneCamera != null)
        {
            cutsceneCamera.SetActive(false);
        }

        if (skipPrompt != null)
        {
            skipPrompt.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (cutsceneStarted)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            StartCutscene();
        }
    }

    private void StartCutscene()
    {
        cutsceneStarted = true;

        if (dalgonaCutscene == null)
        {
            Debug.LogError("Dalgona cutscene is missing!");
            ChooseRandomScene();
            LoadDestinationScene();
            return;
        }

        if (cutsceneCamera != null)
        {
            cutsceneCamera.SetActive(true);
        }

        if (skipPrompt != null)
        {
            skipPrompt.SetActive(true);
        }

        dalgonaCutscene.stopped += OnTimelineFinished;
        dalgonaCutscene.Play();
    }

    private void Update()
    {
        if (!cutsceneStarted || cutsceneFinished)
        {
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SkipCutscene();
        }
    }

    private void SkipCutscene()
    {
        if (dalgonaCutscene != null)
        {
            dalgonaCutscene.Stop();
        }

        EndCutscene();
    }

    private void OnTimelineFinished(PlayableDirector director)
    {
        EndCutscene();
    }

    private void EndCutscene()
    {
        if (cutsceneFinished)
        {
            return;
        }

        cutsceneFinished = true;

        if (dalgonaCutscene != null)
        {
            dalgonaCutscene.stopped -= OnTimelineFinished;
        }

        if (skipPrompt != null)
        {
            skipPrompt.SetActive(false);
        }

        ChooseRandomScene();
        LoadDestinationScene();
    }


    private void ChooseRandomScene()
    {
        string[] scenes = { circleScene, triangleScene, starScene };

        selectedScene = scenes[Random.Range(0, scenes.Length)];

        Debug.Log("Randomly selected destination: " + selectedScene);
    }

    private void LoadDestinationScene()
    {
        if (!string.IsNullOrEmpty(selectedScene))
        {
            SceneManager.LoadScene(selectedScene);
        }
        else
        {
            Debug.LogError("No destination scene was selected or assigned!");
        }
    }

    private void OnDestroy()
    {
        if (dalgonaCutscene != null)
        {
            dalgonaCutscene.stopped -= OnTimelineFinished;
        }
    }
}
