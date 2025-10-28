using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FirstPersonMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5;

    [Header("Running")]
    public bool canRun = true;
    public bool IsRunning { get; private set; }
    public float runSpeed = 9;
    public KeyCode runningKey = KeyCode.LeftShift;

    [Header("Stamina")]
    public TMP_Text staminaInfo;
    public float maxStamina = 100f;
    private float currentStamina;
    public float staminaDrainPerSecond = 10f;    // Потеря в секунду при беге
    public float staminaDrainOnPress = 10f;       // Потеря при каждом нажатии Shift
    public float staminaRegenPerSecond = 15f;    // Восстановление в секунду
    private bool staminaDepleted = false;        // Флаг: выносливость закончилась

    private Rigidbody rigidbody;
    public List<System.Func<float>> speedOverrides = new List<System.Func<float>>();

    private bool shiftPressedLastFrame = false;

    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        currentStamina = maxStamina;
    }

    void FixedUpdate()
    {
        HandleRunningAndStamina();

        // Получаем скорость движения
        float targetSpeed = IsRunning ? runSpeed : speed;
        if (speedOverrides.Count > 0)
            targetSpeed = speedOverrides[speedOverrides.Count - 1]();

        // Получаем направление движения
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector3 velocity = transform.rotation * new Vector3(input.x * targetSpeed, rigidbody.linearVelocity.y, input.y * targetSpeed);

        rigidbody.linearVelocity = velocity;
    }

    void HandleRunningAndStamina()
    {
        bool shiftPressed = Input.GetKey(runningKey);
        bool shiftJustPressed = shiftPressed && !shiftPressedLastFrame;
        shiftPressedLastFrame = shiftPressed;

        // Если Shift только что был нажат — вычитаем мгновенные 5 единиц
        if (shiftJustPressed && canRun && !staminaDepleted)
        {
            currentStamina -= staminaDrainOnPress;
        }

        // Проверяем, можно ли бежать
        if (canRun && shiftPressed && !staminaDepleted)
        {
            IsRunning = true;
            currentStamina -= staminaDrainPerSecond * Time.fixedDeltaTime;

            if (currentStamina <= 0)
            {
                currentStamina = 0;
                staminaDepleted = true;
                IsRunning = false;
            }
        }
        else
        {
            IsRunning = false;
            // Восстанавливаем выносливость
            currentStamina += staminaRegenPerSecond * Time.fixedDeltaTime;
            if (currentStamina >= maxStamina)
            {
                currentStamina = maxStamina;
                staminaDepleted = false;
            }
        }

        // Обновляем текстовое поле
        if (staminaInfo != null)
        {
            staminaInfo.text = $"{currentStamina}/{maxStamina} st";
        }
    }
}