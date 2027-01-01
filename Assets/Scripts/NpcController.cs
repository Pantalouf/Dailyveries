using System.Collections.Generic;
using UnityEngine;

public class NpcController : MonoBehaviour
{
    public static readonly List<NpcController> ActivesNPC = new List<NpcController>();
    public static event System.Action<NpcController, bool> OnOrderAccepted;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private NpcController sourcePrefab;
    private bool isClient;
    private bool isRightSide;

    //Animation de marche
    [SerializeField] private float walkSpeed = 3.0f;
    private Animator animator;
    private bool isLeaving;

    //Animation de montre
    private float watchDelay = 45f;
    private float watchTimer;

    private bool used = false;
    public bool _used => used;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        ActivesNPC.Add(this);
    }

    private void OnDisable()
    {
        ActivesNPC.Remove(this);
    }

    public void Initialize(WorldScroller scroller, OrderManager manager, NpcController prefab, bool rightSide, bool client = false)
    {
        worldScroller = scroller;
        orderManager = manager;
        sourcePrefab = prefab;
        isRightSide = rightSide;
        isClient = client;
        if (isClient)
            watchTimer = watchDelay / worldScroller._worldSpeed;
    }

    void Update()
    {
        //Animation de montre sur les NPCs de livraison
        if (watchTimer > 0.0f)
        {
            watchTimer -= Time.deltaTime;

            if (watchTimer <= 0.0f)
            {
                animator.SetTrigger("CheckWatch");
            }
        }

        //Animation de départ pour les NPCs qui s'en vont
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed) * Time.deltaTime;

        if (isLeaving)
        {
            float side = isRightSide ? 1.0f : -1.0f;
            pos.x += side * walkSpeed * Time.deltaTime;
        }

        transform.position = pos;

        //Destruction des objets derrière la caméra
        if (transform.position.z < -20)
        {
            //Client raté = la livraison échoue
            if (isClient && !used && orderManager._currentState == OrderManager.OrderState.PickedUp)
                orderManager.Fail();

            Destroy(gameObject);
        }
    }

    //Contact entre le joueur et un NPC
    private void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (!other.CompareTag("Player")) return;

        used = true;
        //Livraison de la commande
        if (isClient)
        {
            orderManager.Deliver();
            return;
        }

        //Prise de la commande
        bool orderAvailable = (orderManager._currentState == OrderManager.OrderState.None);
        orderManager.AcceptOrder();
        if (orderAvailable)
            OnOrderAccepted?.Invoke(sourcePrefab, isRightSide);
    }

    //Les NPCs qui sont sur la route lorsqu'une commande est acceptée s'en vont
    public void Leave()
    {
        used = true;
        isLeaving = true;
        animator.SetTrigger("Walk");
        transform.Rotate(0.0f, 180.0f, 0.0f);
        Destroy(gameObject, 2.0f);
    }
}
