using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Consts

    private const float PIPE_HEIGHT = 5f;
    private const int PIPE_COUNT = 3;
    private const string ENTER_GAME_TEXT = "Press space/ tap to Start";
    private const string BASE_SCORE_TEXT = "Score: 0";

    #endregion

    #region DataMembers
    [SerializeField]
    private int PIPE_DISTANCE = 13;
    [SerializeField]
    public GameObject bird;
    [SerializeField]
    public GameObject pipePrefab;
    [SerializeField]
    public Camera camera;
    [SerializeField]
    public GameObject scoreText;
    [SerializeField]
    public GameObject titleText;
    private List<GameObject> pipes = new List<GameObject>();

    #endregion

    #region Properties
    private AudioManager AudioManager{get;set;}

    private int Score { get; set; } = 0;
    private int HighScore { get; set; } = 0;
    private GameStateEnum GameState { get; set; } = GameStateEnum.Start;
    private float GameOverTime { get; set; } = 0;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.bird.GetComponent<BirdController>().GameManager = this;
        this.AudioManager = this.GetComponent<AudioManager>();
        PrepareForStart();  
    }

    // Update is called once per frame
    void Update()
    {
        this.CheckStart();
    }

    void FixedUpdate()
    {
        if (this.GameState == GameStateEnum.End && Time.time - this.GameOverTime > 3)
        {
            this.GameState = GameStateEnum.Start;
            this.bird.SetActive(false);
            PrepareForStart();
        }

        Vector3 prevPos = this.camera.transform.position;
        Vector3 newPos = new(this.bird.transform.position.x, prevPos.y, prevPos.z);
        this.camera.transform.position = newPos + new Vector3(5, 0, 0);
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
        this.AudioManager.PlayOnce(this.AudioManager.DeathAudio);
        this.GameState = GameStateEnum.End;
        this.bird.GetComponent<BirdController>().Reset();
        this.pipes.ForEach(pipe => Destroy(pipe));
        this.pipes.Clear();
        this.bird.SetActive(false);
        this.HighScore = Mathf.Max(this.HighScore, this.Score);
        this.Score = 0;
        this.GameOverTime = Time.time;
        this.scoreText.SetActive(false);
        this.titleText.SetActive(true);
        SetText(this.titleText, $"Game Over! High Score: {this.HighScore}");
    }

    public void AddScore()
    {
        this.Score++;
        Debug.Log($"Score: {this.Score}, High Score: {this.HighScore}");
        this.SpawnPipe(PIPE_COUNT + this.Score - 1);
        SetText(this.scoreText, $"Score: {this.Score}");

        if (this.Score > PIPE_COUNT)
        {
            Destroy(this.pipes[0]);
            this.pipes.RemoveAt(0);
        }
    }

    public static bool CheckTouch()
    {
        return Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began|| Input.GetMouseButtonDown(0);
    }
    
    private void CheckStart()
    {
        if (this.GameState == GameStateEnum.Start && (Input.GetKeyDown(KeyCode.Space) || CheckTouch()))
        {
            this.bird.SetActive(true);
            this.GameState = GameStateEnum.Running;
            this.bird.GetComponent<BirdController>().SetGravity();
            this.scoreText.SetActive(true);
            this.titleText.SetActive(false);
            SetText(this.scoreText, BASE_SCORE_TEXT);
            this.SpawnPipes();
        }
    }


    private void SpawnPipes()
    {
        for (int i = 0; i < PIPE_COUNT; i++)
        {
            SpawnPipe(i);
        }
    }

    private void SpawnPipe(int i)
    {
        Bounds bounds = this.GetCameraBounds(this.transform.position.z);
        GameObject pipe = Instantiate(this.pipePrefab, new Vector3(this.bird.GetComponent<BirdController>().initailPosition.x + 15 + (i * PIPE_DISTANCE), Random.Range(-PIPE_HEIGHT, PIPE_HEIGHT) -10, 0), Quaternion.identity);
        this.pipes.Add(pipe);
    }

    private static void SetText(GameObject textComponent, string text)
    {
        if (textComponent != null)
        {
            textComponent.GetComponent<TextMeshProUGUI>().text = text;
        }
    }

    private void PrepareForStart()
    {
        this.scoreText.SetActive(false);
        this.titleText.SetActive(true);
        SetText(this.titleText, ENTER_GAME_TEXT);
    }


}
