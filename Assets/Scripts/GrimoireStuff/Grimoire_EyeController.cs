using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
public class Grimoire_EyeController : MonoBehaviour
{
    [SerializeField] private Animator eyeAnimator;
    [SerializeField] private SpriteRenderer iris;
    [SerializeField] private SpriteFX spriteFX;
    [Tooltip("The duration the grimoire will look in the direction of the previous attacker")]
    [SerializeField, Range(0, 5)] private float peerDuration = 2f;
    [SerializeField] private Camera playerCamera;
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

        if (peering) PeerAtTarget();
    }


    void FearChange(FearBar.FearRank rank, float change, DamageInfo info)
    {
        if (change > 0)
        {
            if (spriteFX) spriteFX.TriggerSpriteFlash();
            if (eyeAnimator) eyeAnimator.SetTrigger("cry");

            if (info.source != null) StartPeering(info);
            else Debug.Log($"[{this}] Peer found no DamageInfo source.");
        }
        else if (change < 0) eyeAnimator.SetTrigger("squint");
    }

    void StartPeering(DamageInfo info)
    {
        peeringAt = info.source;
        Debug.Log($"[{this}] Peering at ({info.source})!");
        if (peering) { StopCoroutine(PeerCoroutine()); peering = false; }
        if (info.source != null) StartCoroutine(PeerCoroutine());
    }

    IEnumerator PeerCoroutine()
    {
        peering = true;
        yield return new WaitForSeconds(peerDuration);
        peering = false;
        peeringAt = null;
    }

    GameObject peeringAt;
    bool peering;
    void PeerAtTarget()
    {
        if (peeringAt == null) { peering = false; return; }

        if (eyeAnimator) eyeAnimator.SetBool("peering", true);

        Vector3 direction = (peeringAt.transform.position - transform.position).normalized;
        float angle = Vector3.SignedAngle(direction, playerCamera.transform.forward, Vector3.up);

        if (angle > 30f) eyeAnimator.SetTrigger("peerLeft");
        else if (angle < -30f) eyeAnimator.SetTrigger("peerRight");
        else eyeAnimator.SetTrigger("squint");
        
        if (eyeAnimator) eyeAnimator.SetBool("peering", false);

        Debug.Log($"{angle}");
    }

    void EyeRoll()
    {
        if (eyeAnimator) eyeAnimator.SetTrigger("roll");
    }
}
