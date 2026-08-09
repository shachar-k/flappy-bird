using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
   #region DataMembers
     [SerializeField]
     public GameObject bird;
     [SerializeField]
     public GameObject pipePrefab;
     [SerializeField]
     public Camera camera;
     private List<GameObject> pipes;
     private float fallSpeed = 0.02f;
     private float jumpSpeed = 1;
     private GameStateEnum gameState = GameStateEnum.Start;   
     
     #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.CheckStart();
        this.Move();
    }

    private void CheckStart()
    {
        if (this.gameState == GameStateEnum.Start && Input.GetKeyDown(KeyCode.Space))
        {
            this.gameState = GameStateEnum.Running;
        }
    }

    private void Move()
    {
        if (this.gameState != GameStateEnum.Running)
        {
            return;
        }

        Vector3 movement = this.GetMovement();
        this.bird.transform.position += movement;
        this.camera.transform.position += new Vector3(movement.x,0,0);
    }

    private Vector3 GetMovement()
    { 
        Vector3 movement =( Vector3.down + Vector3.right) * this.fallSpeed;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            movement += Vector3.up * jumpSpeed ;
        }
            Debug.Log(movement);
  
        return movement;
    }
}
