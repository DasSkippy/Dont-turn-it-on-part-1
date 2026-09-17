using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool freeze;

    CharacterController myController;

    public GameObject myCamera;

    public float walkSpeed;
    public float sprintSpeed;
    private bool isSprinting = false;
    public float gravity = -22f;
    public float jumpHeight;

    Vector3 velocity;

    private bool isCrouching = false;
    private bool isWalking = false;
    public float crouchSpeed;
    Vector3 crouch;

    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    bool isGrounded = true;

    public bool gamePaused;

    public bool canCrouch = true, canSprint = true, canJump = true;

    private float standHeight;
    private Vector3 standCenter;
    private Vector3 standCameraLocalPos;

    // Start is called before the first frame update
    void Start()
    {
        myController = GetComponent<CharacterController>();

        standHeight = myController.height;
        standCenter = myController.center;
        if (myCamera != null)
            standCameraLocalPos = myCamera.transform.localPosition;
    }


    // Update is called once per frame
    void Update()
    {
        if (!gamePaused && !freeze)
        {
            Gravity();
            MyInput();
            if (Input.GetKeyDown(KeyBindings.Jump) && isGrounded && canJump)
            {
                Jump();
            }

            //Check if Sprinting
            if (Input.GetKeyDown(KeyBindings.Sprint) && canSprint)
                isSprinting = true;
            else if (Input.GetKeyUp(KeyBindings.Sprint) && canSprint)
                isSprinting = false;

            //Check if Crouching
            if (Input.GetKeyDown(KeyBindings.Crouch) && canCrouch)
            {
                isCrouching = true;
                Crouch();
            }
            else if (Input.GetKeyUp(KeyBindings.Crouch) && canCrouch)
            {
                isCrouching = false;
                Crouch();
            }
        }
    }

    private void Crouch()
    {
        float crouchHeight = standHeight / 2f;
        float heightDelta = standHeight - crouchHeight;

        if (isCrouching)
        {
            myController.height = crouchHeight;
            myController.center = standCenter - new Vector3(0f, heightDelta / 2f, 0f);

            if (myCamera != null)
                myCamera.transform.localPosition = standCameraLocalPos - new Vector3(0f, heightDelta / 2f, 0f);
        }
        else
        {
            myController.height = standHeight;
            myController.center = standCenter;

            if (myCamera != null)
                myCamera.transform.localPosition = standCameraLocalPos;
        }
    }

    private void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void Gravity()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }

        velocity.y += gravity * Time.deltaTime;

        myController.Move(velocity * Time.deltaTime);
    }

    private void MyInput()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f);

        if (move.magnitude == 0f)
        {
            isWalking = false;
        }

        if (isSprinting && !isCrouching)
        {
            myController.Move(move * sprintSpeed * Time.deltaTime);
        }
        else if (!isSprinting && !isCrouching)
        {
            myController.Move(move * walkSpeed * Time.deltaTime);
            if (move.magnitude > 0f)
                isWalking = true;
        }
        else if (isCrouching)
        {
            myController.Move(move * crouchSpeed * Time.deltaTime);
        }
    }

}
