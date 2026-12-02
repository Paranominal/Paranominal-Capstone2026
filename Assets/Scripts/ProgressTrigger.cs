using System;
using UnityEngine;


/// <summary>
/// simply a script for others to reference as a stage progress check
/// </summary>
public class ProgressTrigger : MonoBehaviour
{
    [SerializeField] LayerMask playerLayer;
    private bool hasBeenReached;
    public bool HasBeenReached => hasBeenReached;
    public event Action ProgressTriggerReached;

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenReached) return;

        if (playerLayer.Contains(other.gameObject.layer)) hasBeenReached = true;
        ProgressTriggerReached?.Invoke();
    }
}
