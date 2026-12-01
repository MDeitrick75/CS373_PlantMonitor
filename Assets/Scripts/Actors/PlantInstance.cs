using UnityEngine;
using TMPro;

public class PlantInstance : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private Plant plantData;

    [Header("Renderers")]
    [SerializeField] private SpriteRenderer potRenderer;
    [SerializeField] private SpriteRenderer branchRenderer;
    [SerializeField] private SpriteRenderer soilRenderer;
    [SerializeField] private SpriteRenderer leafRenderer;

    [Header("Growth & Health Visuals")]
    [Tooltip("Assign a child Transform containing branchRenderer and leafRenderer so the pot and soil do not scale.")]
    [SerializeField] private Transform growthRoot;
    [SerializeField] private float minScale = 0.25f;
    [SerializeField] private float maxScale = 1.5f;
    [SerializeField] private Color unhealthyLeafColor = new Color(0.45f, 0.32f, 0.16f);
    [SerializeField] private TMP_Text statusText;

    private float currentPlantWater;
    private float currentSoilWater;
    private float currentHeight;
    private float currentSurfaceHealth = 0.5f;

    private void Awake()
    {
        if (growthRoot == null && branchRenderer != null)
        {
            growthRoot = branchRenderer.transform.parent != null ? branchRenderer.transform.parent : branchRenderer.transform;
        }
    }

    private void Start()
    {
        if (plantData != null)
        {
            InitializePlant(plantData);
        }
    }

    public void InitializePlant(Plant data)
    {
        plantData = data;
        currentPlantWater = data.plantWaterVolume;
        currentSoilWater = data.potVolume;
        currentHeight = 0f;
        currentSurfaceHealth = 0.5f;

        if (potRenderer != null && data.potSprite != null)
            potRenderer.sprite = data.potSprite;
        if (branchRenderer != null && data.branchSprite != null)
            branchRenderer.sprite = data.branchSprite;
        if (soilRenderer != null && data.soilSprite != null)
            soilRenderer.sprite = data.soilSprite;
        if (leafRenderer != null && data.leafSprite != null)
            leafRenderer.sprite = data.leafSprite;

        UpdateVisuals();
    }

    public void ApplyState(PlantBehavior.PlantState state)
    {
        if (plantData == null) return;

        float soilWetnessRatio = Mathf.Clamp01(1f - state.currSoilDryness);
        currentSoilWater = soilWetnessRatio * plantData.potVolume;

        float totalWaterRatio = Mathf.Clamp01((state.currPlantWetness + state.currStoredWater) * 0.5f);
        currentPlantWater = totalWaterRatio * plantData.plantWaterStorageVolume;

        currentHeight = state.currPlantHeight;
        currentSurfaceHealth = Mathf.Clamp01(state.currSurfaceHealth);

        UpdateVisuals();
    }

    public void SetWaterLevels(float plantWater, float soilWater)
    {
        currentPlantWater = plantWater;
        currentSoilWater = soilWater;
        UpdateVisuals();
    }

    public void Succeed()
    {
        statusText.color = Color.green;
        statusText.text = "[W]";
    }

    public void Die()
    {
        statusText.color = Color.red;
        statusText.text = "[X]";
    }

    public void ResetState()
    {
        statusText.color = Color.white;
        statusText.text = "[ ]";
    }

    private void UpdateVisuals()
    {
        if (plantData == null) return;

        if (leafRenderer != null)
        {
            float waterRatio = Mathf.Clamp01(currentPlantWater / Mathf.Max(0.0001f, plantData.plantWaterStorageVolume));
            Color hydrationTint = Color.Lerp(plantData.thirstyLeafColor, plantData.healthyLeafColor, waterRatio);
            leafRenderer.color = Color.Lerp(unhealthyLeafColor, hydrationTint, currentSurfaceHealth);
        }

        if (soilRenderer != null)
        {
            float soilRatio = Mathf.Clamp01(currentSoilWater / Mathf.Max(0.0001f, plantData.potVolume));
            soilRenderer.color = Color.Lerp(plantData.drySoilColor, plantData.wetSoilColor, soilRatio);
        }

        if (growthRoot != null)
        {
            float maxHeight = Mathf.Max(0.01f, plantData.expectedPlantHeight.y);
            float heightRatio = Mathf.Clamp01(currentHeight / maxHeight);
            float scale = Mathf.Lerp(minScale, maxScale, heightRatio);
            growthRoot.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
