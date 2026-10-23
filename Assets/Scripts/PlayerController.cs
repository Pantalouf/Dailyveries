using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private int currentLane;
    [SerializeField] private float laneWidth;
    [SerializeField] private int laneCount;
    [SerializeField] private float horizontalSpeed;
    [SerializeField] private float laneOffset;
    private M_InputActions inputs;
    private CharacterController controller;
    private float targetXPos;
    [SerializeField] private int gravity;
    [SerializeField] private float jumpForce;
    private float verticalVelocity;

    private void Awake()
    {
        inputs = new M_InputActions();
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLane = 1;
        targetXPos = LaneToPosition(currentLane);
    }

    // Update is called once per frame
    void Update()
    {
        int direction = 0;
        Vector3 movement = Vector3.zero;
        float xNewPos = 0;

        // Définit la lane cible lors des inputs du joueur        
        if (inputs.Gameplay.MoveLeft.WasPressedThisFrame())
        {
            direction = -1;

        }
        if (inputs.Gameplay.MoveRight.WasPressedThisFrame())
        {
            direction = 1;
        }

        // Calcul de l'endroit où le joueur doit aller
        if (direction != 0)
        {
            currentLane = Mathf.Clamp(currentLane + direction, 0, laneCount - 1);
            targetXPos = LaneToPosition(currentLane);
        }

        // Gestion du saut
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2;
        }

        if (inputs.Gameplay.Jump.WasPressedThisFrame() && controller.isGrounded)
        {
            verticalVelocity = jumpForce;            
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Déplacement du joueur
        float currentX = transform.position.x;
        xNewPos = Mathf.MoveTowards(currentX, targetXPos, horizontalSpeed * Time.deltaTime);

        // Application des mouvements
        movement = new Vector3(xNewPos - currentX, verticalVelocity * Time.deltaTime, 0f);
        controller.Move(movement);
    }

    private float LaneToPosition(int lane)
    {
        float xPos = lane * laneWidth + (laneWidth / 2) + laneOffset;
        return xPos;
    }
}
