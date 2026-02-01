using System.Collections;

using TMPro;
using UnityEngine;
using UnityEngine.UI;

using PongGame;

public class GameManager : MonoBehaviour
{
    private static GameManager Instance;
    private bool hasPlayed = false;
    private int leftScore = 0;
    private int rightScore = 0;
    private GameState gameState = GameState.Menu;
    private TextMeshProUGUI dialogText;

    [SerializeField] private int startTimer = 3;
    [SerializeField] private int winScore = 3;
    [SerializeField] private int cameraShakeDuration = 2;
    [SerializeField] private float cameraShakeMagnitude = 10f;
    [SerializeField] private GoalZone leftGoal;
    [SerializeField] private GoalZone rightGoal;
    [SerializeField] private CameraMovement cam;
    [SerializeField] private BallMovement ball;
    [SerializeField] private PaddleMovement leftPaddle;
    [SerializeField] private PaddleMovement rightPaddle;
    [SerializeField] private TextMeshProUGUI leftScoreText;
    [SerializeField] private TextMeshProUGUI rightScoreText;
    [SerializeField] private TextMeshProUGUI centerText;
    [SerializeField] private Image dialogBox;

    public static GameManager GetInstance()
    {
        return Instance;
    }

    public static bool HasCountDownBegun()
    {
        return Instance.gameState == GameState.Countdown;
    }

    public static bool HasGameStarted()
    {
        return Instance.gameState == GameState.RoundStart;
    }

    public void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        foreach (Transform child in dialogBox.transform)
        {
            if (child.TryGetComponent(out TextMeshProUGUI tmp))
            {
                dialogText = tmp;
                break;
            }
        }
    }

    public void EnableMovement()
    {
        leftPaddle.SetMove(true);
        rightPaddle.SetMove(true);
    }

    public void DisableMovement()
    {
        ball.Stop();
        leftPaddle.SetMove(false);
        rightPaddle.SetMove(false);
    }

    public void ResetField()
    {
        leftScore = 0;
        rightScore = 0;

        ball.Reset(zoomIn: false);
        leftPaddle.Reset();
        rightPaddle.Reset();

        leftScoreText.text = "";
        rightScoreText.text = "";
        centerText.text = "";
    }

    public void StartGame()
    {
        if (gameState == GameState.Menu || gameState == GameState.RoundEnd)
        {
            if (hasPlayed)
            {
                ResetField();
            }

            hasPlayed = true;
            StartCoroutine(StartRoundSequence());
        }
    }

    IEnumerator StartRoundSequence()
    {
        gameState = GameState.Countdown;
        DisableMovement();

        centerText.gameObject.SetActive(true);

        int timer = startTimer;
        while (timer > 0)
        {
            centerText.text = timer.ToString();
            yield return new WaitForSeconds(0.5f);
            timer--;
        }

        centerText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        centerText.gameObject.SetActive(false);

        gameState = GameState.Playing;

        ball.Launch();
        EnableMovement();
    }

    public void UpdateScoreUI()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    public void Scored(bool left)
    {
        if (gameState != GameState.Playing)
            return;

        StartCoroutine(HandleRoundEnd(left));
    }

    IEnumerator HandleRoundEnd(bool left)
    {
        gameState = GameState.RoundEnd;
        DisableMovement();

        if (left)
        {
            leftScore++;
            rightGoal.Flash();
        }
        else
        {
            rightScore++;
            leftGoal.Flash();
        }

        StartCoroutine(cam.Shake(cameraShakeDuration, cameraShakeMagnitude));
        UpdateScoreUI();

        yield return new WaitForSeconds(cameraShakeDuration);

        if (leftScore == winScore)
        {
            dialogBox.gameObject.SetActive(true);
            dialogText.text = "Left Player Won!";
            yield break;
        }
        else if (rightScore == winScore)
        {
            dialogBox.gameObject.SetActive(true);
            dialogText.text = "Right Player Won!";
            yield break;
        }

        ball.Reset(zoomIn: true);
        StartCoroutine(StartRoundSequence());
    }

}