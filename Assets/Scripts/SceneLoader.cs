
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    public GameObject LoadingScreen;
    public TextMeshProUGUI loadingText;

public GameObject Fade;

    private float waitTime = 5f;

    void Start()
    {
        LoadingScreen.SetActive(false);
        Fade.SetActive(true);
    }

    public void PauseGame()
    {
        UnityEngine.Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        UnityEngine.Time.timeScale = 1f;
    }

    public void LoadNormal(int sceneIndex)
    {
        StartCoroutine(LoadAsynchronously(sceneIndex));
    }

    IEnumerator LoadAsynchronously(int sceneIndex)
    {
        LoadingScreen.SetActive(true);


        // Start loading text animation
        StartCoroutine(LoadingTextAnimation());

        yield return new WaitForSeconds(waitTime);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    IEnumerator LoadingTextAnimation()
    {
        while (true)
        {
            yield return FadeText("Loading", 0);
            yield return FadeText("Loading.", 1);
            yield return FadeText("Loading..", 2);
            yield return FadeText("Loading...", 3);
        }
    }

    IEnumerator FadeText(string text, int dots)
    {
        loadingText.text = text;

        // Fade IN
        float time = 0f;

        while (time < 0.3f)
        {
            time += UnityEngine.Time.deltaTime;

            float alpha = Mathf.SmoothStep(0f, 1f, time / 0.3f);

            Color color = loadingText.color;
            color.a = alpha;
            loadingText.color = color;

            yield return null;
        }

        // Stay visible
        yield return new WaitForSeconds(0.25f);

        // Fade OUT
        time = 0f;

        while (time < 0.3f)
        {
            time += UnityEngine.Time.deltaTime;

            float alpha = Mathf.SmoothStep(1f, 0f, time / 0.3f);

            Color color = loadingText.color;
            color.a = alpha;
            loadingText.color = color;

            yield return null;
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

public Camera targetCamera; 
public float maxSize = 7f; 
public float minSize = 5f; 
public float duration = 1f; 
private bool isAnimating = false; 

public void ZoomIn() 
{ 
    if (!isAnimating) 
    { 
        StartCoroutine(AnimateCameraSize()); 
        } 
        
        } 
        
        IEnumerator AnimateCameraSize() 
        { 
            isAnimating = true; 
            float startSize = targetCamera.orthographicSize; float time = 0f; while (time < duration) { time += Time.deltaTime; float t = time / duration; 
            // Ease In Out 
            t = Mathf.SmoothStep(0f, 1f, t); targetCamera.orthographicSize = Mathf.Lerp(startSize, minSize, t); yield return null; } 
            // Make sure it finishes exactly at min size 
            targetCamera.orthographicSize = minSize; isAnimating = false; 
            }

            
}
