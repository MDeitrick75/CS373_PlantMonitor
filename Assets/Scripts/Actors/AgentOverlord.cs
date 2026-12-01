using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class AgentOverlord : MonoBehaviour
{
    [SerializeField] private PlantCaretakerAgent[] agents;

    private int AgentCount = 0;
    private int AgentsDone = 0;

    private int iteration = 0;

    List<float> heights = new List<float>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AgentCount = agents.Length;
        ogTimer = timer;
    }


    [SerializeField] private float timer = 1.0f;
    private float ogTimer;
    // Update is called once per frame
    void Update()
    {
        timer = timer - Time.deltaTime;

        if (AgentsDone == AgentCount && timer <= 0.0f) //if (AgentsDone == AgentCount && Input.GetKey(KeyCode.P))
        {
            // reset everyones episods
            timer = ogTimer;
            AgentsDone = 0;

            float tallestHeight = 0.0f;
            foreach(var agent in agents)
            {
                float h = agent.ResetEpisode();
                if (h > tallestHeight) tallestHeight = h;
            }

            iteration++;
            heights.Add(tallestHeight);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            String data = "";
            for (int i = 0; i < heights.Count; ++i)
            {
                data += heights[i] + ", ";
            }

            Debug.Log(data);
        }
    }

    public void AgentIsDone()
    {
        AgentsDone++;
    }
}
