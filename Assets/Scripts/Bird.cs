using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Bird : MonoBehaviour
{
    #region DataMember

    private float fallSpeed = 0.02f;
    private float jumpSpeed = 2;
    private Rigidbody rb;

    #endregion

    public GameManager GameManager { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.rb = this.GetComponent<Rigidbody>();
        this.rb.useGravity = false;
        this.Reset();
    }

    // Update is called once per frame
    void Update()
    {
        this.Move();
    }

    public void SetGravity()
    {
        this.rb.useGravity = true;
    }

    private void Reset()
    {
        this.rb.useGravity = false;
        this.transform.position = new Vector3(-5, 0, 0);
    }

    private void Move()
    {
        if (!this.GameManager.IsRunning())
        {
            return;
        }

        Vector3 movement = this.GetMovement();
        Vector3 newPosition = this.transform.position + movement;
        this.rb.MovePosition(newPosition);
        this.GameManager.camera.transform.position += new Vector3(movement.x, 0, 0);
    }

    private Vector3 GetMovement()
    {
        ///Vector3 movement = (Vector3.down + Vector3.right) * this.fallSpeed;
        Vector3 movement = ( Vector3.right) * this.fallSpeed;


        if (Input.GetKeyDown(KeyCode.Space))
        {
            movement += Vector3.up * jumpSpeed;
        }

        return movement;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.tag);
    }
}
