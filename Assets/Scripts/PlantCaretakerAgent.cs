using Google.Protobuf.WellKnownTypes;
using System;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
//using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class PlantCaretakerAgent : Agent
{
    // number of days to run an episode
    [SerializeField] private int duration;

    private int numberOfWaters = 0;
    private int numberOfRepots = 0;

    [Header("Visuals")]
    [SerializeField] private PlantInstance plantVisual;

    [SerializeField] GameObject PlantSimulator;
    private PlantSimulatorController SimRef;

    [SerializeField] GameObject Overlord;
    private AgentOverlord OverlordRef;

    PlantBehavior testPlant = new PlantBehavior();

    float savedH = 0.0f;

    protected override void Awake()
    {
        base.Awake();

        if (plantVisual == null)
        {
            plantVisual = GetComponentInChildren<PlantInstance>();
        }
    }

    public override void Initialize()
    {
        SimRef = PlantSimulator.GetComponent<PlantSimulatorController>();

        OverlordRef = Overlord.GetComponent<AgentOverlord>();
    }


    public float ResetEpisode()
    {
        isWaiting = false;

        succeed = false;

        failed = false;

        EndEpisode();

        return savedH;
    }
    public override void OnEpisodeBegin()
    {
        testPlant = new PlantBehavior();
        SimRef.ResetSimulator(ref testPlant, plantVisual);
        plantVisual.ResetState();

        // Reset counters
        dayCount = 0;
        numberOfWaters = 0;
        numberOfRepots = 0;
}

    private void NuturePlant(ActionSegment<int> act)
    {
        var action = act[0];

        switch (action)
        {
            case 0:
                // Do nothing
                break;
            case 1:
                SimRef.Water(ref testPlant, plantVisual);
                numberOfWaters++;
                break;
            case 2:
                float nutrients = testPlant.state.currSoilNutrients;

                if (nutrients > 0.7f)
                {
                    AddReward(-0.5f);
                }
                else
                {
                    AddReward(0.5f);
                }

                SimRef.Repot(ref testPlant, plantVisual);
                numberOfRepots++;

                break;
        }

        // set direct or indirect light
        if (act[1] == 0)
        {
            SimRef.environment.bIndirectLight = false;
        }
        else if (act[1] == 1)
        {
            SimRef.environment.bIndirectLight = true;
        }
    }

    private const float MIN_TEMP = 32.0f;
    private const float MAX_TEMP = 100.0f;
    private void AdjustEnvironment(ActionSegment<float> act)
    {
        var action = act;

        // Adjust light intensity
        SimRef.environment.lightIntensity = Mathf.Clamp01((action[0] + 1.0f) * 0.5f);

        // Adjust tempurature
        SimRef.environment.tempurature = Mathf.Lerp(MIN_TEMP, MAX_TEMP,
            Mathf.Clamp01((action[1] + 1.0f) * 0.5f));

        // Adjust Humidity
        SimRef.environment.humidity = Mathf.Clamp01((action[2] + 1.0f) * 0.5f);
    }

    private int dayCount = 0;

    private bool isWaiting = false;

    private bool succeed = false;
    private bool failed = false;

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (isWaiting == false)
        {
            // adjust the environment
            AdjustEnvironment(actions.ContinuousActions);

            // try and care for the plant
            NuturePlant(actions.DiscreteActions);

            // move on to the next day
            float healthDiff = SimRef.Tick(ref testPlant, plantVisual);

            AddReward(healthDiff * 10f);

            // small reward for maintaining surface health, test with and without it
            AddReward(testPlant.state.currSurfaceHealth * 0.01f);

            // Update counters
            dayCount += 1;

            if (testPlant.state.currSurfaceHealth <= 0.0f)
            {
                Debug.Log("we died");
                AddReward(-10f);
                plantVisual.Die();
                if (numberOfWaters > 0) SimRef.environment.waterFrequency = duration / numberOfWaters;
                if (numberOfRepots > 0) SimRef.environment.repotFrequency = duration / numberOfRepots;
                isWaiting = true;
                failed = true;
                OverlordRef.AgentIsDone();
                savedH = testPlant.state.currPlantHeight;
            }
            else if (dayCount >= duration)
            {
                Debug.Log("we made it");
                AddReward(testPlant.state.currSurfaceHealth * 10f);
                plantVisual.Succeed();
                if (numberOfWaters > 0) SimRef.environment.waterFrequency = duration / numberOfWaters;
                if (numberOfRepots > 0) SimRef.environment.repotFrequency = duration / numberOfRepots;
                isWaiting = true;
                succeed = true;
                OverlordRef.AgentIsDone();
                savedH = testPlant.state.currPlantHeight;
            }

            if (isWaiting == true)
            {
                Debug.Log("im waiting");
            }
        }

        if (succeed == true)
        {
            plantVisual.Succeed();
        }
        else if (failed == true)
        {
            plantVisual.Die();
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // we will give it the plants current health for it to obervb
        // this needs to be tested
        //sensor.AddObservation(10);
        sensor.AddObservation(testPlant.state.currSurfaceHealth);
        sensor.AddObservation(testPlant.state.currPlantHeight);

        sensor.AddObservation(testPlant.state.currSoilDryness);
        sensor.AddObservation(testPlant.state.currSoilNutrients);

        sensor.AddObservation(testPlant.state.currPlantWetness);
        sensor.AddObservation(testPlant.state.currStoredWater);

        var environment = SimRef.GetEnvironment();

        sensor.AddObservation(environment.lightIntensity);
        sensor.AddObservation(environment.bIndirectLight ? 1f : 0f);

        sensor.AddObservation(Mathf.InverseLerp(MIN_TEMP, MAX_TEMP, environment.tempurature)); // normalize the temp

        sensor.AddObservation(environment.humidity);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.DiscreteActions;

        // for manual testing
        if (Input.GetKey(KeyCode.W))
        {
            actions[0] = 1;
        }
        else if (Input.GetKey(KeyCode.R))
        {
            actions[0] = 2;
        }
        else
            actions[0] = 0;
    }
}
