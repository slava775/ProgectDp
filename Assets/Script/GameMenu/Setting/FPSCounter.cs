using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
    public Text _fpsText;
    private float deltaTime = 0f;

    void Start()
    {
        if (_fpsText != null)
            _fpsText.gameObject.SetActive(false);
    }

    void Update()
    {
        bool showFPS = PlayerPrefs.GetInt("ShowFPS", 0) == 1;

        _fpsText.gameObject.SetActive(showFPS);

        if (showFPS)
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            float fps = 1.0f / deltaTime;

            _fpsText.text = "FPS: " + Mathf.Ceil(fps).ToString();
        }
    }
}
