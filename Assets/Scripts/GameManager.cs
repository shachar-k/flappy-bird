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
     private GameStateEnum gameState = GameStateEnum.Start;   
     
     #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.bird.GetComponent<Bird>().GameManager = this;   
    }

    // Update is called once per frame
    void Update()
    {
        this.CheckStart();
    }

    public bool IsRunning()
    {
        return this.gameState == GameStateEnum.Running;
    }

    private void CheckStart()
    {
        if (this.gameState == GameStateEnum.Start && Input.GetKeyDown(KeyCode.Space))
        {
            this.gameState = GameStateEnum.Running;
            this.bird.GetComponent<Bird>().SetGravity();
        }
    }

    
}
