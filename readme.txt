The following are the instructions for setting up and running the agents in Unity:

Setup:
Need to have installed: 
- Anaconda PowerShell Prompt
- the ml-agents source files from here: https://github.com/Unity-Technologies/ml-agents/releases/tag/release_23_tag
  (Just "Source code.zip" would need to be unzipped and moved to the source unity folder, but this is already in our project)


In a new Anaconda PowerShell terminal, run the following commands in this order:

# this creates a new Conda environment with Python 3.10.12
conda create -n mlagents python=3.10.12
# when prompted to proceed enter: y


# this activate the environment
conda activate mlagents

# Install NumPy
conda install numpy=1.23.5

# Install PyTorch with CPU-only support (without CUDA)
pip3 install torch~=2.2.1 --index-url https://download.pytorch.org/whl/cpu

# Change directory to the source unity folder
cd "folder path goes here in quotations"

# Install ML-Agents from the local source files
python -m pip install ./ml-agents-envs
python -m pip install ./ml-agents

# Start a training session for the agents
mlagents-learn config/plant_caretaker.yaml --run-id=PlantCaretaker_01
# This command can only be run once

# After that, using resume will continue their training
mlagents-learn config/plant_caretaker.yaml --run-id=PlantCaretaker_01 --resume

# Or using force will overwrite their training
mlagents-learn config/plant_caretaker.yaml --run-id=PlantCaretaker_01 --force

# Then hit play in the Unity editor and watch the agents run!



