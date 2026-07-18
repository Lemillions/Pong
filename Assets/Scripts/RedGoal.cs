using UnityEngine;

public class RedGoal : MonoBehaviour
{
    [SerializeField] private bool leftGoal;
    [SerializeField] private GameMaster gm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        gm.GoalRight();
    }
}
