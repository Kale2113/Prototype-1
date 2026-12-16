using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using System.Collections;



public class PlayerController : MonoBehaviour

{

    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    // NEW: Speed powerup settings
    [Header("Speed Powerup")]
    public float speedBoostAmount = 5f;
    public float speedBoostDuration = 5f;

    private Coroutine speedBoostCoroutine;


    // NEW
    private float normalMoveSpeed;
    private Rigidbody rb;

    private Vector2 moveInput;



    void Start()

    {

        rb = GetComponent<Rigidbody>();

    }



    void Update()

    {

        float horizontal = 0f;

        float vertical = 0f;



        if (Keyboard.current.aKey.isPressed)

            horizontal = -1f;



        if (Keyboard.current.dKey.isPressed)

            horizontal = 1f;



        if (Keyboard.current.sKey.isPressed)

            vertical = -1f;



        if (Keyboard.current.wKey.isPressed)

            vertical = 1f;



        moveInput = new Vector2(horizontal, vertical);

    }



    void FixedUpdate()

    {

        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);



        movement = movement.normalized;



        rb.MovePosition(

            rb.position +

            movement * moveSpeed * Time.fixedDeltaTime

        );

        if (movement.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            Quaternion smoothRotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

            rb.MoveRotation(smoothRotation);
        }

    }

}