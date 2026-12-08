using Unity.VisualScripting;
using UnityEngine;
public class Grimoire_EyeController : MonoBehaviour
{
    [SerializeField] private Animator eyeAnimator;
    [SerializeField] private SpriteRenderer iris;
    [SerializeField] private SpriteFX spriteFX;
    [SerializeField] private WeaponEvents weaponEvents;
    [SerializeField] private FearBar fearBar;
    [SerializeField] private Gradient fearGradient;


    private void Awake()
    {
        if (fearBar) fearBar.OnFearChanged += FearChange;
        else Debug.LogWarning($"[{this}] missing Fear Bar! please connect it in the inspector");
        if (weaponEvents) weaponEvents.Misfired += EyeRoll;
    }

    void Update()
    {
        if (fearBar) iris.color = fearGradient.Evaluate(fearBar.FearLevel / fearBar.MaxFear);
    }

    void FearChange(FearBar.FearRank rank, float change)
    {
        if (change > 0)
        {
            if (spriteFX) spriteFX.TriggerSpriteFlash();
            if (eyeAnimator) eyeAnimator.SetTrigger("cry");
        }
        // else if (change < 0) eyeAnimator.SetTrigger("squint");
    }

    void EyeRoll()
    {
        if (eyeAnimator) eyeAnimator.SetTrigger("roll");
    }
}
