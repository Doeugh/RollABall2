using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DalgonaShapeTransporter : MonoBehaviour
{
    public PlayableDirector dalgonaCircle;
    public PlayableDirector dalgonaTriangle;
    public PlayableDirector dalgonaStar;

    public string circleScene;
    public string triangleScene;
    public string starScene;

    public GameObject cutsceneCamera;
    public GameObject skipPrompt;

    private PlayableDirector selectedCutscene;
    private string selectedScene;

    private bool cutsceneStarted = false;
    private bool cutsceneFinished = false;

    private void Start()
    {
        cutsceneCamera.SetActive(false);

        skipPrompt.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (cutsceneStarted)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            RandomizeCutscene();
        }
    }

    private void RandomizeCutscene()
    {
        int randomShape = Random.Range(0, 3);

        switch (randomShape)
        {
            case 0:
                selectedCutscene = dalgonaCircle;
                selectedScene = circleScene;
                Debug.Log("Selected Dalgona Circle!");
                break;

            case 1:
                selectedCutscene = dalgonaTriangle;
                selectedScene = triangleScene;
                Debug.Log("Selected Dalgona Triangle!");
                break;

            case 2:
                selectedCutscene = dalgonaStar;
                selectedScene = starScene;
                Debug.Log("Selected Dalgona Star!");
                break;
        }

        StartCutscene();
    }

    private void StartCutscene()
    {
        cutsceneStarted = true;

        if (selectedCutscene == null)
        {
            Debug.LogError("Selected Dalgona cutscene is missing!");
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

        selectedCutscene.stopped += OnTimelineFinished;
        selectedCutscene.Play();
    }

    private void Update()
    {
        if (!cutsceneStarted || cutsceneFinished)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SkipCutscene();
        }
    }

    private void SkipCutscene()
    {
        if (selectedCutscene != null)
        {
            selectedCutscene.time = selectedCutscene.duration;
            selectedCutscene.Evaluate();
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

        if (selectedCutscene != null)
        {
            selectedCutscene.stopped -= OnTimelineFinished;

            if (selectedCutscene.state == PlayState.Playing)
            {
                selectedCutscene.Stop();
            }
        }

        if (skipPrompt != null)
        {
            skipPrompt.SetActive(false);
        }

        if (cutsceneCamera != null)
        {
            cutsceneCamera.SetActive(false);
        }

        LoadDestinationScene();
    }

    private void LoadDestinationScene()
    {
        if (!string.IsNullOrEmpty(selectedScene))
        {
            SceneManager.LoadScene(selectedScene);
        }
        else
        {
            Debug.LogError("No destination scene assigned for the selected Dalgona shape!");
        }
    }

    private void OnDestroy()
    {
        if (selectedCutscene != null)
        {
            selectedCutscene.stopped -= OnTimelineFinished;
        }
    }
}
