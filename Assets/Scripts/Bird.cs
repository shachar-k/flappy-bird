using UnityEngine;

public class Bird : MonoBehaviour
{
    #region DataMember

    private float fallSpeed = 0.02f;
    private float jumpSpeed = 2;

    #endregion

    public GameManager GameManager { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        this.Move();
    }

    private void Move()
    {
        if (!this.GameManager.IsRunning())
        {
            return;
        }

        Vector3 movement = this.GetMovement();
        this.transform.position += movement;
        this.GameManager.camera.transform.position += new Vector3(movement.x, 0, 0);
    }

    private Vector3 GetMovement()
    {
        Vector3 movement = (Vector3.down + Vector3.right) * this.fallSpeed;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            movement += Vector3.up * jumpSpeed;
        }
        Debug.Log(movement);

        return movement;
    }
}
