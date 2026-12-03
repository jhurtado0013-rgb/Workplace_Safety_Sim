using Unity.XR.OpenVR;
using UnityEngine;
using UnityEngine.InputSystem;

public class fpsmovment : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float crounchSpeed = 2f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private InputActionReference moveAction;

    private CharacterController _characterController;
    private Vector2 _moveInput;
    AudioSource m_AudioSource;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        m_AudioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        moveAction.action.performed += StoreMovementInput;
        moveAction.action.canceled += StoreMovementInput;
    }

    private void OnDisable()
    {
        moveAction.action.performed -= StoreMovementInput;
        moveAction.action.canceled -= StoreMovementInput;
        moveAction.action.Disable();
    }

    private void Update()
    {
        HandleMovement();
    }

    private void StoreMovementInput(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void HandleMovement()
    {
        var move = cameraTransform.TransformDirection(new Vector3(_moveInput.x, 0, _moveInput.y));
        move.y = 0f;
        move = move.normalized;

        var currentSpeed = walkSpeed; // here we'll add speed variations later
        var finalMove = move * currentSpeed;
        _characterController.Move(finalMove * Time.deltaTime);

        bool isWalking = _moveInput.magnitude > 0.1f;

        if (isWalking)
        {
            if (!m_AudioSource.isPlaying)
            {
                m_AudioSource.Play();
            }
        }
        else
        {
            m_AudioSource.Stop();
        }
    }
}
