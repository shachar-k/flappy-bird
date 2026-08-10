using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Consts

    private const int PIPE_DISTANCE = 8;
    private const float PIPE_HEIGHT = 4f;

    #endregion

    #region DataMembers
    [SerializeField]
    public GameObject bird;
    [SerializeField]
    public GameObject pipePrefab;
    [SerializeField]
    public Camera camera;
    private List<GameObject> pipes = new List<GameObject>();

    #endregion

    #region Properties

    private int Score { get; set; } = 0;
    private int HighScore { get; set; } = 0;
    private GameStateEnum GameState { get; set; } = GameStateEnum.Start;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.bird.GetComponent<BirdController>().GameManager = this;
    }

    // Update is called once per frame
    void Update()
    {
        this.CheckStart();
    }

    void FixedUpdate()
    {
        Vector3 prevPos = this.camera.transform.position;
        Vector3 newPos = new(this.bird.transform.position.x, prevPos.y, prevPos.z);
        this.camera.transform.position = newPos;
    }

    public bool IsRunning()
    {
        return this.GameState == GameStateEnum.Running;
    }

    public Bounds GetCameraBounds(float zDepth)
    {
        if (this.camera == null)
        {
            return new Bounds();
        }

        if (this.camera.orthographic)
        {
            float height = 2f * this.camera.orthographicSize;
            float width = height * this.camera.aspect;
            Vector3 center = this.camera.transform.position;
            return new Bounds(center, new Vector3(width, height, 1000f));
        }

        float distance = zDepth - this.camera.transform.position.z;
        Vector3 bottomLeft = this.camera.ViewportToWorldPoint(new Vector3(0f, 0f, distance));
        Vector3 topRight = this.camera.ViewportToWorldPoint(new Vector3(1f, 1f, distance));
        return new Bounds((bottomLeft + topRight) * 0.5f, topRight - bottomLeft);
    }

    public void GameOver()
    {
        this.GameState = GameStateEnum.End;
        this.bird.GetComponent<BirdController>().Reset();
        this.pipes.ForEach(pipe => Destroy(pipe));
        this.pipes.Clear();
        this.bird.SetActive(false);
        this.HighScore = Mathf.Max(this.HighScore, this.Score);
        this.Score = 0;
    }

    public void AddScore()
    {
        this.Score++;
        Debug.Log($"Score: {this.Score}, High Score: {this.HighScore}");
        this.SpawnPipe(this.pipes.Count);

        if (this.Score > 5)
        {
            Destroy(this.pipes[0]);
            this.pipes.RemoveAt(0);
        }
    }

    private void CheckStart()
    {
        if (this.GameState == GameStateEnum.Start && Input.GetKeyDown(KeyCode.Space))
        {
            this.SpawnPipes();
            this.bird.SetActive(true);
            this.GameState = GameStateEnum.Running;
            this.bird.GetComponent<BirdController>().SetGravity();
        }
    }

    private void SpawnPipes()
    {
        for (int i = 0; i < 5; i++)
        {
            SpawnPipe(i);
        }
    }

    private void SpawnPipe(int i)
    {
        GameObject pipe = Instantiate(this.pipePrefab, new Vector3(this.bird.GetComponent<BirdController>().initailPosition.x + 5 + (i * PIPE_DISTANCE), Random.Range(-PIPE_HEIGHT, PIPE_HEIGHT), 0), Quaternion.identity);
        this.pipes.Add(pipe);
    }
}
