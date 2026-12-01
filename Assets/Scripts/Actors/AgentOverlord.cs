using UnityEngine;

public class AgentOverlord : MonoBehaviour
{
    [SerializeField] private PlantCaretakerAgent[] agents;

    private int AgentCount = 0;
    private int AgentsDone = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AgentCount = agents.Length;
    }


    [SerializeField] private float timer = 1.0f;
    // Update is called once per frame
    void Update()
    {
        timer = timer - Time.deltaTime;

        if (AgentsDone == AgentCount && timer <= 0.0f) //if (AgentsDone == AgentCount && Input.GetKey(KeyCode.P))
        {
            // reset everyones episods
            timer = 1.0f;
            AgentsDone = 0;

            foreach(var agent in agents)
            {
                agent.ResetEpisode();
            }
        }
    }

    public void AgentIsDone()
    {
        AgentsDone++;
    }
}
