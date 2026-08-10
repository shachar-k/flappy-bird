using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Bird : MonoBehaviour
{
private const float JUMP_DURATION = 0.4f;

    #region DataMember

    [SerializeField]
    private float fallSpeed = 5;
    [SerializeField]
    private float jumpSpeed = 4;
    private bool isJumping = false;
    private float jumpStartTime = 0;
    private Rigidbody rigidBody;

    #endregion

    public GameManager GameManager { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init();
    }

    void Awake()
    {
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        this.CheckMovement();
    }

    void FixedUpdate()
    {
        this.Move();
    }

    public void SetGravity()
    {
        this.rigidBody.useGravity = true;
    }

    private void Reset()
    {
        this.rigidBody.useGravity = false;
        this.transform.position = new Vector3(-5, 0, 0);
    }

    private void Move()
    {
        if (!this.GameManager.IsRunning())
        {
            return;
        }

        this.rigidBody.linearVelocity = Vector3.right + (this.isJumping ? Vector3.up * this.jumpSpeed : Vector3.down * this.fallSpeed);
        Vector3 prevPos =  this.GameManager.camera.transform.position ;
        this.GameManager.camera.transform.position = new Vector3(this.transform.position.x, prevPos.y, prevPos.z);
    }

    private void CheckMovement()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            this.isJumping = true;
            this.jumpStartTime = Time.time;
        }
        else if (Time.time - this.jumpStartTime > JUMP_DURATION)
        {
            this.isJumping = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.tag);
    }

    private void Init()
    {
        this.rigidBody = this.GetComponent<Rigidbody>();
        this.rigidBody.useGravity = false;
        this.Reset();
    }
}
