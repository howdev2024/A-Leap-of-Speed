using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;

public class SceneFader : MonoBehaviour
{
    public Image FadingImage;
    private bool IsFading;
    public float FadingTime = 1f;

    private void Awake()
    {
        IsFading = false;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float t = FadingTime;

        while (t > 0)
        {
            t -= Time.deltaTime;
            Color imageColor = FadingImage.color;
            imageColor.a = t / FadingTime;
            FadingImage.color = imageColor;
            yield return null;
        }
    }

    IEnumerator FadeOut(string SceneToLoad)
    {
        float t = 0f;

        while (t < FadingTime)
        {
            t += Time.deltaTime;
            Color imageColor = FadingImage.color;
            imageColor.a = t / FadingTime;
            FadingImage.color = imageColor;
            yield return null;
        }

        SceneManager.LoadScene(SceneToLoad);
    }

    public void FadeTo(string SceneToLoad)
    {
        if (IsFading)
        {
            return;
        }

        IsFading = true;
        FadingImage.color = Color.black;
        StartCoroutine(FadeOut(SceneToLoad));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Pause()
    {
        Time.timeScale = 0;
    }

    public void Resume()
    {
        Time.timeScale = 1;
    }

    public void Restart()
    {
        FadeTo(SceneManager.GetActiveScene().name);
    }

    public void SwitchMusic(string music)
    {
        SoundManager.instance.SwitchMusic(music);
    }
}
