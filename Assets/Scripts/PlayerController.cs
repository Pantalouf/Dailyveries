using Unity.VisualScripting;
using UnityEditor.Build;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private int currentLane;
    [SerializeField] private float horizontalSpeed;
    private M_InputActions inputs;
    private CharacterController controller;
    private float targetXPos;
    [SerializeField] private int gravity;
    [SerializeField] private float jumpForce;
    [SerializeField] private LaneConfig laneConfig;
    private float verticalVelocity;
    private float fixedZ;

    [SerializeField] private float sideNormalThreshold = 0.8f;
    [SerializeField] private float roofNormalThreshold = 0.7f;
    [SerializeField] private float bounceLockTime = 0.15f;
    private float bounceLockTimer;

    private PlayerHealth playerHealth;
    
    private void Awake()
    {
        inputs = new M_InputActions();
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    void Start()
    {
        currentLane = 1;
        targetXPos = laneConfig.LaneToPosition(currentLane);
        fixedZ = transform.position.z;
    }

    void Update()
    {
        int direction = 0;
        Vector3 movement = Vector3.zero;
        float xNewPos = 0;

        //Inputs bloqués juste après un rebond
        if (bounceLockTimer > 0.0f)
            bounceLockTimer -= Time.deltaTime;
        else
        {
            //Définit la lane cible lors des inputs du joueur        
            if (inputs.Gameplay.MoveLeft.WasPressedThisFrame())
                direction = -1;
            if (inputs.Gameplay.MoveRight.WasPressedThisFrame())
                direction = 1;
        }

        //Calcul de l'endroit où le joueur doit aller
        if (direction != 0)
        {
            currentLane = Mathf.Clamp(currentLane + direction, 0, laneConfig._laneCount - 1);
            targetXPos = laneConfig.LaneToPosition(currentLane);
        }

        //Gestion du saut
        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2;

        if (inputs.Gameplay.Jump.WasPressedThisFrame() && controller.isGrounded)
            verticalVelocity = jumpForce;

        verticalVelocity += gravity * Time.deltaTime;

        //Déplacement du joueur
        float currentX = transform.position.x;
        xNewPos = Mathf.MoveTowards(currentX, targetXPos, horizontalSpeed * Time.deltaTime);

        //Empêche le joueur de se faire repousser quand il se prend une voiture
        float zCorrection = fixedZ - transform.position.z;

        //Application des mouvements
        movement = new Vector3(xNewPos - currentX, verticalVelocity * Time.deltaTime, zCorrection);
        controller.Move(movement);
    }

    //Appelé à chaque contact entre le CharacterController et un collider solide
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.GetComponentInParent<CarController>() == null) return;

        //Pas de dégâts pris sur le toit des voitures
        if (hit.normal.y >= roofNormalThreshold) return;

        playerHealth.TakeHit();
        
        if (bounceLockTimer > 0.0f) return;

        if (Mathf.Abs(hit.normal.x) < sideNormalThreshold) return;

        //Contact de côté : le joueur est repoussé sur la voie d'où il vient
        float pushSide = hit.normal.x > 0.0f ? 1.0f : 0.0f;
        currentLane = LaneTowards(transform.position.x, pushSide);
        targetXPos = laneConfig.LaneToPosition(currentLane);
        bounceLockTimer = bounceLockTime;
    }

    //Voie la plus proche du côté indiqué
    private int LaneTowards(float x, float pushSide)
    {
        if (pushSide > 0.0f)
        {
            for (int i = 0; i < laneConfig._laneCount; i++)
            {
                if (laneConfig.LaneToPosition(i) >= x)
                    return i;
            }
            return laneConfig._laneCount - 1;
        }

        for (int i = laneConfig._laneCount -1; i >= 0; i--)
        {
            if (laneConfig.LaneToPosition(i) <= x)
                return i;
        }
        return 0;
    }
}
