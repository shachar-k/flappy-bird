using System;
using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class BirdController : MonoBehaviour
{
    #region Consts
    private const float JUMP_DURATION = 0.4f;
    private const string PIPE_TAG = "Pipe";
    private const string SCORE_TAG = "score";

    private const float MAX_ROTATION = 0.5F;
    #endregion

    #region DataMember 
    [SerializeField]
    public Vector3 initailPosition = new Vector3(-5, 0, 0);
    [SerializeField]
    private float fallSpeed = 6;
    [SerializeField]
    private float jumpSpeed = 6;
    [SerializeField]
    private int rightSpeed = 6;
    private bool isJumping = false;
    private Rigidbody rigidBody;

    #endregion

    #region Properties

    public GameManager GameManager { get; set; }
    private AudioManager AudioManager { get; set; }
    private float JumpStartTime { get; set; } = 0;
    private float FallStartTime { get; set; } = 0;
    private float lastScoreTime { get; set; } = 0;
    #endregion


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.AudioManager = this.GetComponentInParent<AudioManager>();
        this.Init();
    }

    void Awake()
    {
        this.Init();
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

    public void Reset()
    {
        this.rigidBody.useGravity = false;
        this.transform.position = this.initailPosition;
    }

    private void Move()
    {
        if (!this.GameManager.IsRunning())
        {
            return;
        }

        Bounds cameraBounds = this.GameManager.GetCameraBounds(this.transform.position.z);
        Bounds birdBounds = this.GetComponent<Collider>().bounds;
        Vector3 right = Vector3.right * rightSpeed;
        Vector3 velocity = right;

        if (birdBounds.min.y > cameraBounds.max.y)
        {
            velocity += FallCalc();
        }
        else if (birdBounds.max.y < cameraBounds.min.y)
        {
            this.GameOver();
        }
        else if(isJumping)
        {
            this.AudioManager.PlayOnce(this.AudioManager.jumpAudio, JUMP_DURATION);
            velocity += Vector3.up * CalculateTimeSpeedJump() * this.jumpSpeed;
        }
        else
        {
            velocity += FallCalc();
        }

        this.rigidBody.linearVelocity = velocity;
        this.rigidBody.MoveRotation(Quaternion.Euler(0, 0, Mathf.Clamp(velocity.y * MAX_ROTATION * 0.1f, -MAX_ROTATION, MAX_ROTATION) * Mathf.Rad2Deg));
    }

    private void GameOver()
    {
        this.GameManager.GameOver();
    }

    private Vector3 FallCalc()
    {
        return Vector3.down * CalculateTimeSpeedFall() * this.fallSpeed;
    }

    private float CalculateTimeSpeedFall()
    {
        return Mathf.Pow(Mathf.Min(Time.time - this.FallStartTime, 1f), 2);
    }

    private float CalculateTimeSpeedJump()
    {
        return Mathf.Sin((Time.time - this.JumpStartTime) * 10) * 3;
    }

    private void CheckMovement()
    {
        if (Input.GetKeyDown(KeyCode.Space) || GameManager.CheckTouch())
        {
            this.isJumping = true;
            this.JumpStartTime = Time.time;
        }
        else if (Time.time - this.JumpStartTime > JUMP_DURATION)
        {
            this.isJumping = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.tag);

        if (other.gameObject.CompareTag(PIPE_TAG)) // Hit pipe
        {
            this.GameOver();
        }
        else if (other.gameObject.CompareTag(SCORE_TAG) && Time.time - this.lastScoreTime > 1f) // after pipe
        {
            this.lastScoreTime = Time.time;
            this.GameManager.AddScore();
        }
    }

    private void Init()
    {
        this.rigidBody = this.GetComponent<Rigidbody>();
        this.rigidBody.useGravity = false;
        this.Reset();
    }
}
