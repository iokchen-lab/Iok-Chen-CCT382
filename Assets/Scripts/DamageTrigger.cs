using UnityEngine;
using UnityEngine.Events;

public class DamageTrigger : MonoBehaviour
{
    [SerializeField] private GameEventSO healthData;
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private GameEventSO loseEvent;

    [Header("Repeated Damage")]
    [SerializeField] private bool repeatDamage;
    [SerializeField] private float damageInterval = 1f;

    public UnityEvent onPlayerEntered = new UnityEvent();

    private float nextDamageTime;

    private void OnTriggerEnter(Collider other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay(Collider other)
    {
        if (repeatDamage)
            TryDamage(other);
    }

    private void TryDamage(Collider other)
    {
        if (Time.timeScale == 0f ||
            Time.time < nextDamageTime)
            return;

        if (other.GetComponent<CharacterController>() == null)
            return;

        if (healthData == null || healthData.currentHealth <= 0f)
            return;

        nextDamageTime = Time.time + Mathf.Max(0.1f, damageInterval);

        healthData.Subtract(damageAmount);
        onPlayerEntered.Invoke();

        if (healthData.currentHealth <= 0f)
            loseEvent?.Raise();
    }
}