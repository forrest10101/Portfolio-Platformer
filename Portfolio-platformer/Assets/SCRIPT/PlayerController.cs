

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("MOVEMENT")]
    public float speed = 6f;
    public float jumpHeight = 1.2f;
    public float gravity = -25f;

    [Tooltip("1 if pressing right should move toward +Z, -1 for -Z. Depends on which side your camera is on.")]
    public int rightDirection = -1;

    [Header("MODEL")]
    [SerializeField] private Transform model;
    [SerializeField, Min(0f)] private float turnSpeed = 720f;
    [SerializeField] private float modelYawOffset;

    [Header("GROUND CHECK")]
    public LayerMask groundLayer = ~0;
    public float groundCheckDistance = 0.5f;



    private CharacterController _controller;
    private Vector3 _velocity;
    private bool _isGrounded;
    private float _lockedX;





    private int Cam = 2;
    // 1 = Front  2 = Side

    public GameObject FrontCam;
    public GameObject SideCam;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        _lockedX = transform.position.x;

        if (model == null)
            model = transform.Find("model");
    }

    private void Update()
    {
        CheckGround();
        HandleMovement();
        //LockXAxis();


        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            if (Cam == 1)
            {
                Cam = 2;
                FrontCam.SetActive(false);
                SideCam.SetActive(true);

                if (PerspectivePlats.Instance != null)
                {
                    PerspectivePlats.Instance.sideOnly();
                }




            }

            else if (Cam == 2)
            {
                Cam = 1;
                FrontCam.SetActive(true);
                SideCam.SetActive(false);

                if (PerspectivePlats.Instance != null)
                {
                    PerspectivePlats.Instance.frontOnly();
                }


            }
        }
    }

    private void CheckGround()
    {
        Vector3 origin = transform.position + Vector3.up * _controller.radius;
        bool hit = Physics.SphereCast(origin, _controller.radius * 0.8f, Vector3.down,
                                      out _, groundCheckDistance, groundLayer);
        _isGrounded = hit || _controller.isGrounded;

        if (_isGrounded && _velocity.y < 0f)
            _velocity.y = -5f;
    }

    private void HandleMovement()
    {

        if (Cam == 2)
        {
            float input = Input.GetAxis("Horizontal");          // A/D or * rightDirection
            float zMove = input * speed;

            if (Input.GetButtonDown("Jump") && _isGrounded)
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            _velocity.y += gravity * Time.deltaTime;

            // Only Z (sideways) and Y (jump/fall). X is never touched.
            Vector3 move = new Vector3(0, _velocity.y, zMove);
            _controller.Move(move * Time.deltaTime);
            FaceMovement(move);


        }


        if (Cam == 1)
        {
            // Reverted to Input.GetAxis for smooth built-in interpolation
            Vector3 moveInput = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
            if (moveInput.magnitude > 1f) moveInput.Normalize();

            if (Input.GetButtonDown("Jump") && _isGrounded)
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);



            _controller.Move(moveInput * speed * Time.deltaTime);
            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);
            FaceMovement(moveInput * speed);
        }
    }

    private void FaceMovement(Vector3 direction)
    {
        direction.y = 0f;

        if (model == null || model == transform || direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion target = Quaternion.LookRotation(direction, Vector3.up)
                            * Quaternion.Euler(0f, modelYawOffset, 0f);
        model.rotation = Quaternion.RotateTowards(model.rotation, target, turnSpeed * Time.deltaTime);
    }
}
