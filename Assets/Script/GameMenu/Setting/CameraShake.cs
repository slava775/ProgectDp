using UnityEngine;
using UnityEngine.InputSystem;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float shakeAmount = 0.05f; // УВЕЛИЧЬТЕ для теста!
    [SerializeField] private float shakeSpeed = 8f;

    private Vector3 startPosition;
    private Keyboard keyboard;
    private bool isShakeEnabled = true;

    void Start()
    {
        startPosition = transform.localPosition;
        keyboard = Keyboard.current;

        Debug.Log("CameraShake запущен");
    }

    void Update()
    {
        // ПРОВЕРЯЕМ в реальном времени, не кэшируем
        isShakeEnabled = PlayerPrefs.GetInt("CameraShake", 1) == 1;

        if (!isShakeEnabled)
        {
            transform.localPosition = startPosition;
            return;
        }

        ApplyShakeWithInput();
    }

    void ApplyShakeWithInput()
    {
        bool isMoving = false;

        if (keyboard != null)
        {
            // Проверяем WASD и стрелки
            bool w = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
            bool a = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            bool s = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
            bool d = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

            isMoving = w || a || s || d;
        }

        if (isMoving)
        {
            float x = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
            float y = Mathf.Cos(Time.time * shakeSpeed * 0.7f) * shakeAmount;

            transform.localPosition = startPosition + new Vector3(x, y, 0);

            // ДЛЯ ТЕСТА - раскомментируйте:
            // Debug.Log($"Тряска! Включена: {isShakeEnabled}, Позиция: {transform.localPosition}");
        }
        else
        {
            transform.localPosition = startPosition;
        }
    }

    // Метод для принудительной тряски (для теста)
    public void TestShake()
    {
        float x = Mathf.Sin(Time.time * shakeSpeed) * 0.3f;
        float y = Mathf.Cos(Time.time * shakeSpeed * 0.7f) * 0.3f;
        transform.localPosition = startPosition + new Vector3(x, y, 0);
    }
}
