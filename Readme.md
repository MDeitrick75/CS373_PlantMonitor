# Plant Monitor Simulator

> One-sentence description of the project

**Course:** CS 373/573 Machine Learning II  
**Team Members:**
- markus.deitrick@digipen.edu
- javier.carballoflor@digipen.edu
- andres.trujillo@digipen.edu

---

# Project Overview

## Problem Definition

Describe the problem your project aims to solve.

**Example:**
> This project trains an AI agent in Unity to navigate a procedurally generated maze and reach a goal while avoiding obstacles.

## Motivation

Why is this problem interesting or important?

- Reason 1
- Reason 2
- Reason 3

## Objectives

- Objective 1
- Objective 2
- Objective 3

---

# Project Demo

## Video

Demo Video: [Link Here]()

## Screenshots

### Training Environment

![Training Environment](images/training_environment.png)

### Agent in Action

![Agent Gameplay](images/agent_action.png)

---

# Machine Learning Methodology

## ML Topic

- [ ] Reinforcement Learning
- [ ] Multi-Armed Bandits
- [ ] Recommender Systems

## Algorithms Used

### Primary Method

Describe the main algorithm.

**Example:**
- PPO (Proximal Policy Optimization)

### Baseline Method

Describe what the project is compared against.

**Examples:**
- Random Agent
- Heuristic Agent
- Rule-Based Agent

## Why These Methods?

Explain why you selected these approaches.

---

# Unity Environment

## Software Versions

```text
Unity Version:
ML-Agents Version:
Python Version:
PyTorch Version:
```

## Environment Description

Describe the environment in Unity.

### State Space

What observations does the agent receive?

- Observation 1
- Observation 2
- Observation 3

### Action Space

What actions can the agent take?

- Action 1
- Action 2
- Action 3

### Reward Function

| Event | Reward |
|---------|---------|
| Goal Reached | +1.0 |
| Collision | -1.0 |
| Time Step | -0.001 |

Explain any reward shaping choices.

---

# Dataset (If Applicable)

## Data Source

Describe where the data came from.

**Source:**
- Dataset Name
- URL

## Preprocessing

Describe:

- Data cleaning
- Feature engineering
- Normalization
- Train/test split

---

# Project Structure

```text
ProjectRoot/
│
├── Assets/
│   ├── Scripts/
│   ├── Scenes/
│   ├── Prefabs/
│   └── MLAgents/
│
├── Training/
│   ├── configs/
│   ├── results/
│   └── models/
│
├── Documentation/
│
├── requirements.txt
│
└── README.md
```

---

# Installation

## Prerequisites

- Unity
- Python
- ML-Agents
- PyTorch

## Clone Repository

```bash
git clone <repository-url>
cd <repository-name>
```

## Install Dependencies

```bash
pip install -r requirements.txt
```

## Open Project

1. Launch Unity Hub.
2. Open the project folder.
3. Load the main scene.

---

# Training

## Training Command

```bash
mlagents-learn config/trainer.yaml --run-id=experiment_1
```

## Hyperparameters

| Parameter | Value |
|------------|---------|
| Learning Rate | |
| Batch Size | |
| Gamma | |
| Max Steps | |
| Buffer Size | |

Provide a short explanation of any important tuning decisions.

---

# Evaluation

## Metrics

List the metrics used.

- Average Reward
- Success Rate
- Completion Time
- Episode Length
- Custom Metric

## Baseline Comparison

| Method | Success Rate | Average Reward | Notes |
|----------|-------------|---------------|--------|
| Baseline | | | |
| ML Model | | | |

---

# Results

## Training Performance

Insert plots and graphs.

### Reward vs. Episode

![Reward Curve](results/reward_curve.png)

### Success Rate vs. Episode

![Success Rate](results/success_rate.png)

## Findings

Summarize key observations:

1. Observation 1
2. Observation 2
3. Observation 3

---

# Discussion

## What Worked Well?

- Item 1
- Item 2

## Challenges Encountered

- Challenge 1
- Challenge 2

## Limitations

- Limitation 1
- Limitation 2
- Limitation 3

---

# Future Work

Possible improvements:

- Improvement 1
- Improvement 2
- Improvement 3

---

# Team Contributions

| Team Member | Contributions |
|------------|--------------|
| Name | Tasks Completed |
| Name | Tasks Completed |
| Name | Tasks Completed |
| Name | Tasks Completed |

---

# References

## Documentation

- Unity Documentation
- ML-Agents Documentation

## Datasets

- Dataset 1
- Dataset 2

---

# License

Specify license information.

```text
MIT License
```