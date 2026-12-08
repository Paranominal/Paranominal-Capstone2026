using UnityEngine;

public class GrimoireFearStates : MonoBehaviour
{
    [SerializeField] Material grimoireMaterial;
    [SerializeField] Texture fineTexture, fineEmission, medTexture, medEmission, highTexture, highEmission;
    [SerializeField] FearBar fearBar;
    public bool debugMode;

    void Start()
    {
        grimoireMaterial.SetTexture("_BaseMap", fineTexture);
        grimoireMaterial.SetTexture("_EmissionMap", fineEmission);

        if (debugMode)
        {
            foreach (var localKeywordName in grimoireMaterial.shaderKeywords)
            {
                Debug.Log("Local shader keyword " + localKeywordName + " is currently enabled");
            }
        }
    }

    private void Awake()
    {
        fearBar.OnFearChanged += HandleFearChanged;
    }

    private void HandleFearChanged(FearBar.FearRank rank, float change, DamageInfo info = new DamageInfo())
    {
        if (debugMode) Debug.Log("fearLevel updated to: " + rank);
        if (debugMode) Debug.Log("Grimoire texture is now set to: " + grimoireMaterial.mainTexture);

        switch (rank) // ek, meet switch statement
        {
            case FearBar.FearRank.Healthy:
                grimoireMaterial.SetTexture("_BaseMap", fineTexture);
                grimoireMaterial.SetTexture("_EmissionMap", fineEmission); // this emission map
                break;
            case FearBar.FearRank.Fine:
                grimoireMaterial.SetTexture("_BaseMap", medTexture);
                grimoireMaterial.SetTexture("_EmissionMap", medEmission);
                break;
            case FearBar.FearRank.Critical:
                grimoireMaterial.SetTexture("_BaseMap", medTexture);
                grimoireMaterial.SetTexture("_EmissionMap", medEmission);
                break;
            case FearBar.FearRank.Doomed:
                grimoireMaterial.SetTexture("_BaseMap", highTexture);
                grimoireMaterial.SetTexture("_EmissionMap", highEmission);
                break;
        }

        if (debugMode) Debug.Log("fearLevel updated to: " + rank);
        if (debugMode) Debug.Log("Grimoire texture is now set to: " + grimoireMaterial.mainTexture);
    }
}