using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float mouseSensetivity = 800;
    public float PlayerSpeed = 8;
    public float PlayerSpeed_Sprint = 15;
    public float PlayerSpeed_Sneak = 2;
    public float jumpHeinght = 2;
    public Transform PlayerBody, Head;
    public CharacterController controller;

    public Animator anim;
    public GameObject Ragdoll;
    public bool IsRagdoll = false;

    public KeyCode KC_Jump, KC_Sprint, KC_Sneak;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    float xRotate = 0;
    float gravity = -9.81f;
    Vector3 velocity;
    bool isGrounded;

    private void Start()
    {
        MakeRagdoll(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        UpdateCameraMove();
        UpdatePlayerMove();
    }
    void UpdatePlayerMove()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0) { velocity.y = -2f; }

        float x, z;
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        Vector3 move = PlayerBody.right * x + PlayerBody.forward * z;
        float MultiplySpeed = PlayerSpeed;
        if (Input.GetKey(KC_Sneak)) { MultiplySpeed = PlayerSpeed_Sneak; }
        else
        {
            if (Input.GetKey(KC_Sprint)) { MultiplySpeed = PlayerSpeed_Sprint; }
        }
        controller.Move(move * MultiplySpeed * Time.deltaTime);

        if (Input.GetKeyDown(KC_Jump) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeinght * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    void UpdateCameraMove()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensetivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensetivity * Time.deltaTime;

        xRotate -= mouseY;
        xRotate = Mathf.Clamp(xRotate, -90f, 90f);


        Head.localRotation = Quaternion.Euler(xRotate, 0, 0);
        PlayerBody.Rotate(Vector3.up * mouseX);
    }

    public void MakeRagdoll(bool make)
    {
        for (int i = 0; i < Ragdoll.transform.childCount; i++)
        {
            GameObject obj = Ragdoll.transform.GetChild(i).gameObject;
            Debug.Log("Hello");
            Rigidbody[] rb = obj.GetComponents<Rigidbody>();
            foreach (Rigidbody rb_ in rb)
            {
                rb_.isKinematic = !make;
                Debug.Log(rb_.isKinematic);
            }
            Collider[] col = obj.GetComponents<Collider>();
            foreach (Collider col_ in col)
            {
                col_.enabled = make;
            }
        }
        IsRagdoll = make;
    }
}
