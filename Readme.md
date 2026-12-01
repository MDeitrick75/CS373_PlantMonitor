# Learning Plant Care Bot

A reinforcement learning agent that learns how to care for different types of plants in a simulated Unity environment by making decisions about watering, sunlight exposure, nutrient management, and other plant-care actions.

**Course:** CS 373/573 Machine Learning II

**Team Members:**
- Andres Trujillo
- Javier Carballo Flor
- Markus Deitrick

---

# Project Overview

## Problem Definition

Many people own plants but struggle to determine whether they are providing proper care. Different plant species have different requirements for watering, sunlight, nutrients, and growth conditions, making plant care difficult for beginners.

This project aims to train a reinforcement learning agent that learns how to care for various plant species and maintain their health over time. By interacting with a simulated environment, the agent will discover optimal care strategies through trial and error.

## Motivation

- Plant care information can be difficult for beginners to interpret.
- Different plant species require different care routines.
- Reinforcement learning is well-suited for decision-making problems with long-term consequences.
- The project provides an interesting simulated environment where agents must balance multiple environmental factors simultaneously.

## Objectives

- Simulate realistic plant growth and health conditions.
- Train an RL agent to maintain plant health over time.
- Compare agent-generated care schedules against real-world plant care recommendations.
- Evaluate how well the agent adapts to plants with unusual care requirements.

---

# Machine Learning Methodology

## ML Topic

- [x] Reinforcement Learning
- [ ] Multi-Armed Bandits
- [ ] Recommender Systems

## Algorithms Used

### Primary Method

Currently planned:

- Value-Based Reinforcement Learning

The agent will interact with a simulated plant environment and learn through trial and error by maximizing rewards based on plant health and survival.

### Baseline Method

Potential baselines include:

- Fixed care schedule
- Random action selection
- Basic rule-based plant care system

## Why Reinforcement Learning?

Plant care is a sequential decision-making problem. Actions such as watering or changing sunlight exposure affect plant health over long periods of time. Reinforcement learning allows the agent to learn these long-term relationships by maximizing cumulative rewards.

---

# Dataset and Environment

## Dataset

**Plant Care Dataset & Botanical Knowledge Graph (Open Source)**

Source:
https://www.plantsolve.com/dataset/

License:
CC BY 4.0 (Creative Commons Attribution 4.0 International License)

## Dataset Usage

The dataset will be stored in a database and queried by the simulation to initialize plant-specific properties such as:

- Water requirements
- Sunlight requirements
- Growth rates
- Nutrient requirements

These properties allow the environment to generate realistic plant behavior for various species.

---

# Unity Environment

## Environment Description

The Unity simulation represents a virtual plant-care environment where the reinforcement learning agent makes decisions that affect plant health.

### State Space

Current planned observations include:

- Soil moisture level
- Sunlight exposure
- Growth stage
- Nutrient levels
- Overall plant health score

### Action Space

Current planned actions include:

- Water plant
- Repot plant
- Adjust sunlight conditions
- Modify environmental settings
- Add nutrients

### Reward Function

Planned reward structure:

| Event | Reward |
|---------|---------|
| Improve plant health | Positive |
| Maintain healthy plant | Positive |
| Plant survival over time | Positive |
| Plant stress | Negative |
| Plant death | Large Negative |

Exact reward values are still being researched and tuned.

---

# Project Architecture

## Components

### Plant Simulation

Responsible for:

- Modeling plant health
- Growth progression
- Environmental effects
- Species-specific parameters

### Reinforcement Learning Agent

Responsible for:

- Observing environment state
- Selecting care actions
- Learning optimal strategies
- Maximizing long-term plant health

### Unity Visualization

Responsible for:

- Visualizing plant growth
- Displaying environmental changes
- Showing agent behavior
- Demonstrating simulation results

---

# Project Structure

```text
ProjectRoot/
│
├── UnityProject/
│   ├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   └── Prefabs/
│
├── PythonBackend/
│   ├── agent/
│   ├── environment/
│   ├── dataset/
│   └── training/
│
├── Results/
│
└── README.md
```

---

# Evaluation

## Metrics

The model will be evaluated using:

- Plant survival time
- Overall plant health score
- Recovery from adverse conditions
- Accuracy compared to known plant care recommendations

## Stress Testing

The trained agent will be evaluated on plants with uncommon or nonstandard care requirements.

Performance will be measured by:

- How long the plant survives
- Health after a fixed period (e.g., 30 days)
- Ability to adapt to unfamiliar plant conditions

## Comparison to Real-World Care

The agent's learned decisions will be compared against documented care recommendations for real plant species, including:

- Watering frequency
- Sunlight exposure
- Repotting schedules
- Nutrient management

---

# Current Progress

## Completed

- Defined project scope
- Selected dataset
- Designed initial RL environment concept
- Defined preliminary state and action spaces

## In Progress

- Researching realistic plant health metrics
- Designing reward function
- Planning Unity environment implementation

---

# Team Contributions

| Member | Responsibilities |
|----------|-----------------|
| Andres Trujillo | Plant research, simulation design |
| Markus Deitrick | Plant research, simulation design |
| Javier Carballo Flor | Python backend and RL implementation research |
| All Members | Unity visualization and integration |

---

# Future Work

Potential extensions include:

- More plant species
- Seasonal environmental effects

---

# References

## Dataset

Plant Care Dataset & Botanical Knowledge Graph (Open Source)

https://www.plantsolve.com/dataset/
