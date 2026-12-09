using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class WinTrigger : MonoBehaviour
{
    public Transform player;
    public GameEventSO winEvent;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || player == null || winEvent == null)
            return;

        if (other.transform != player &&
            !other.transform.IsChildOf(player))
            return;

        triggered = true;
        Debug.Log("You Win!");
        winEvent.Raise();
    }
}