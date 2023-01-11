using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerMove : MonoBehaviour
{
    public float mouseSensetivity = 800;
    public float PlayerSpeed = 8;
    public float PlayerSpeed_Sprint = 15;
    public float PlayerSpeed_Sneak = 2;
    public float jumpHeinght = 2;
    public Transform PlayerBody, Head;
    public CharacterController controller;
    public Basa WC;

    public Animator anim;
    public GameObject Ragdoll;
    public bool IsRagdoll = false;

    public KeyCode KC_Jump, KC_Sprint, KC_Sneak;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    float xRotate = 0;
    float yRotate = 0;
    float gravity = -9.81f;
    Vector3 velocity;
    bool isGrounded;

    private void Start()
    {
        // MakeRagdoll(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void LateUpdate()
    {
        UpdateCameraMove();
    }

    /*  void Update()
      {
          UpdatePlayerMove();
      }*/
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
        xRotate = Mathf.Clamp(xRotate, -110f, 37f);

        yRotate -= mouseX;
        yRotate = Mathf.Clamp(yRotate, -90, 90);

        Head.localRotation = Quaternion.Euler(yRotate, 0, -xRotate);
        //PlayerBody.Rotate(Vector3.up * mouseX);
    }

    public void MakeRagdoll(bool make)
    {
        List<GameObject> AllObjects = WC.GetAllChildrensToObject(Ragdoll);
        for (int x = 0; x < AllObjects.Count; x++)
        {
            GameObject obj_ = AllObjects[x];
            for (int i = 0; i < obj_.transform.childCount; i++)
            {
                GameObject obj = obj_.transform.GetChild(i).gameObject;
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
        }
        IsRagdoll = make;
    }
}
