using UnityEngine;

// Attach to the SAME GameObject as the Animator that plays the Cast clip.
// Assign the EnergyCaster explicitly if it is on another branch of the hierarchy.
[RequireComponent(typeof(Animator))]
public class CastAnimationEvents : MonoBehaviour
{
    public EnergyCaster caster;

    private void Awake()
    {
        if (caster == null) caster = GetComponentInParent<EnergyCaster>();
        if (caster == null)
            Debug.LogWarning("Assign EnergyCaster to CastAnimationEvents.", this);
    }

    // Animation Event 1: the frame where the hands release the spell.
    public void CastRelease()
    {
        if (caster != null) caster.ReleaseSpellFromAnimation();
    }

    // Animation Event 2: before the Cast state transitions back to movement.
    public void CastFinished()
    {
        if (caster != null) caster.FinishCastFromAnimation();
    }

    private void OnDisable()
    {
        if (caster != null) caster.CancelCast();
    }
}
