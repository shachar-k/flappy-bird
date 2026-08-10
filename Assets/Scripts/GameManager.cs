using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const int PIPE_DISTANCE = 10;
    private const float PIPE_HEIGHT = 4f;
    #region DataMembers
    [SerializeField]
     public GameObject bird;
     [SerializeField]
     public GameObject pipePrefab;
     [SerializeField]
     public Camera camera;
     private List<GameObject> pipes = new List<GameObject>();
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
            this.SpawnPipes();
            this.bird.SetActive(true);
            this.gameState = GameStateEnum.Running;
            this.bird.GetComponent<Bird>().SetGravity();
        }
    }

    private void SpawnPipes()
    {
        for(int i = 0; i < 5; i++)
        {
            SpawnPipe(i);
        }
    }

    private void SpawnPipe(int i)
    {
        GameObject pipe = Instantiate(this.pipePrefab, new Vector3(this.bird.transform.position.x+ 5 + (i * PIPE_DISTANCE), Random.Range(-PIPE_HEIGHT, PIPE_HEIGHT), 0), Quaternion.identity);
        this.pipes.Add(pipe);
    }
}
