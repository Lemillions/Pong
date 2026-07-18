using System.Collections;
using UnityEngine;

public class GameMaster : MonoBehaviour
{
    [SerializeField] private Ball ball;
    private int leftScore;
    private int rightScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartRound());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoalLeft()
    {
        leftScore++;
        StartCoroutine(StartRound());
    }

    public void GoalRight()
    {
        rightScore++;
        StartCoroutine(StartRound());
    }

    private IEnumerator StartRound()
    {
        ball.ResetBall();

        yield return new WaitForSeconds(0.5f);

        ball.Launch();
    }
}
