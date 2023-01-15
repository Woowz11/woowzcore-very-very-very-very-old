using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    #region Options
    [Header("Настройки")]
    [Tooltip("Ограничение поворота головы (Минимум, Максимум)")]
    public Vector2 ClampHeadRotation;
    [Tooltip("Скорость вращения камеры (X,Y)")]
    public Vector2 SensMouse;
    [Tooltip("Скорость игрока (Когда крадётся, Когда идёт, Когда бежит)")]
    public Vector3 PlayerSpeed;
    [Tooltip("Сила прыжка")]
    public float PlayerJumpPower;
    [Tooltip("Возможная высота при которой игрок будет забираться без проблем, к примеру на ступеньку")]
    public float PlayerStepHeight;
    [Tooltip("Максимальный угол на который может забраться человек")]
    public float PlayerMaxAngle;
    [Tooltip("Радиус сферы которая проверяет на наличие земли что-бы применить переменную 'InGround'")]
    public float InGround_SphereDetectRadius;
    [Tooltip("Радиус сферы которая генерирует мир")]
    public float Generate_Distance = 0;
    [Tooltip("Значение клавиш (Бег, Красться, Прыгать)")]
    public KeyCode KeyCode_Run, KeyCode_Sneak, KeyCode_Jump;
    [Space]
    #endregion

    [Header("Переменные скрипта (Нужно заполнить!)")]
    [Tooltip("Скрипт 'Basa' в игроке")]
    public Basa basa;
    [Tooltip("Тело игрока, Голова игрока, Камера")]
    public Transform PlayerBody, PlayerHead, PlayerCamera;
    [Tooltip("Точка где будет детектиться земля")]
    public GameObject GroundDetector;
    [Tooltip("Слой который отвечает за землю")]
    public LayerMask GroundLayer;
    [Tooltip("Скрипт 'CharacterController' в игроке")]
    public CharacterController Controller;

    [Space]
    [Header("Переменные скрипта")]
    [Tooltip("Поворот")]
    public Vector2 Rotation;
    [Tooltip("Скорость применяемая CharacterController.Move")]
    public Vector2 Velocity;
    [Tooltip("Игрок находится на земле?")]
    public bool InGround;

    public void Start()
    {
        LockCursor(true);

        Controller.stepOffset = PlayerStepHeight;
        Controller.slopeLimit = PlayerMaxAngle;
    }

    public void LockCursor(bool locked)
    {
        Cursor.visible = !locked;
        CursorLockMode CLM = CursorLockMode.None;
        if (locked) { CLM = CursorLockMode.Locked; }
        Cursor.lockState = CLM;

    }

    public void Update()
    {
        UpdateCameraMove();
        UpdatePlayerMove();
    }

    public void UpdateCameraMove()
    {
        float mX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * SensMouse.x;
        float mY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * SensMouse.y;

        Rotation.y += mX;
        Rotation.x -= mY;
        Rotation.x = Mathf.Clamp(Rotation.x, ClampHeadRotation.x, ClampHeadRotation.y);

        PlayerBody.rotation = Quaternion.Euler(0, Rotation.y, 0);
        PlayerHead.localRotation = Quaternion.Euler(Rotation.x, 0, 0);

    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(GroundDetector.transform.position, InGround_SphereDetectRadius);

        Gizmos.color = new Color32(128, 128, 0, 30);
        Gizmos.DrawSphere(PlayerBody.position, Generate_Distance);
    }

    public void UpdatePlayerMove()
    {
        InGround = Physics.CheckSphere(GroundDetector.transform.position, InGround_SphereDetectRadius, GroundLayer);

        if (InGround && Velocity.y < 0) { Velocity.y = -2f; }

        float x, z;
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        Vector3 move = PlayerBody.right * x + PlayerBody.forward * z;
        float MultiplySpeed = PlayerSpeed.y;
        if (Input.GetKey(KeyCode_Sneak)) { MultiplySpeed = PlayerSpeed.x; }
        else
        {
            if (Input.GetKey(KeyCode_Run)) { MultiplySpeed = PlayerSpeed.z; }
        }
        Controller.Move(move * MultiplySpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode_Jump) && InGround)
        {
            Velocity.y = Mathf.Sqrt(PlayerJumpPower * -2f * Physics.gravity.y);
        }

        Velocity.y += Physics.gravity.y * Time.deltaTime;
        Controller.Move(Velocity * Time.deltaTime);
    }
}
