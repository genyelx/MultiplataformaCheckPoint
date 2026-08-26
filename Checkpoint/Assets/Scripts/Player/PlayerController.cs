using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public Rigidbody rb;
    public float moveSpeed = 6f;
    public float jumpForce = 7f;

    public Transform groundCheck;
    public LayerMask groundLayer;

    [HideInInspector] public float horizontal;
    [HideInInspector] public bool jumpPressed;

    public PlayerStateMachine machine { get; private set; }

    public IdleState idleState;
    public MoveState moveState;
    public JumpState jumpState;

    public PoolManager poolManager;
    public Transform groundSpawnPoint;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        machine = new PlayerStateMachine();
        idleState = new IdleState(this);
        moveState = new MoveState(this);
        jumpState = new JumpState(this);
    }

    void Start()
    {
        machine.ChangeState(idleState);
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
            jumpPressed = true;

        machine.Tick();
    }

    void FixedUpdate()
    {
        machine.FixedTick();
    }

    public void Move(float x)
    {
        Vector3 v = rb.linearVelocity;
        v.x = x * moveSpeed;
        v.z = 0f;
        rb.linearVelocity = v;
    }

    public void StopHorizontal()
    {
        Vector3 v = rb.linearVelocity;
        v.x = 0f;
        v.z = 0f;
        rb.linearVelocity = v;
    }

    public void Jump()
    {
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        jumpPressed = true;
    }

    public bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
    }

    void OnTriggerEnter(Collider other)
    {
        //SpawnarGround
        if(other.gameObject.tag == "Spawn")
        {
            var obj = poolManager.PooledGameObject();
            if (obj == null) return;

            obj.SetActive(true);
            obj.transform.SetParent(null);
            obj.transform.position = groundSpawnPoint.position;
            var ground = obj.GetComponent<Ground>();
        }
    }
    
    void OnColliderEnter(Collider collision)
    {
        //PlayerMorre
        if(collision.gameObject.tag == "Enemy")
        {
            print("Morreu");
        }
    }

}
