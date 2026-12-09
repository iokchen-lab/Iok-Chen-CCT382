using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// LAB 10 - GOALS 1, 2 & 3
///
/// Read the plain-language comments above each section, then fill in the blanks 
/// marked "TODO" - those are the only lines you need to write yourself.
///
/// This is Lab 9's ChasePlayer, refactored: the Chase() method below is
/// word-for-word what you already wrote there. What's new is everything
/// around it. You need a Patrol state, and a vision cone deciding which state is
/// currently active.
///
/// What this script does when the game starts:
///   1. Starts in the Patrol state, cycling between waypoints.
///   2. Every frame, checks whether it can actually see the player -
///      close enough, within its field of view, and with nothing
///      blocking the line of sight (CanSeePlayer()).
///   3. If it can see the player, switches to Chase. If it can't (or no
///      longer can), switches back to Patrol.
///
/// Setup reminder: this goes on the same Chaser object from Lab 9,
/// alongside its NavMeshAgent. Drag Player into the Player field, and a
/// few empty GameObjects (placed around the scene) into the Waypoints
/// array.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase, Stunned, Alert, Investigate, Attack }

    [Header("References")]
    [Tooltip("Drag the player character's Transform here.")]
    public Transform player;

    [Tooltip("Drag a few empty GameObjects here, placed around the scene as patrol points.")]
    public Transform[] waypoints;

    [Header("Vision Cone")]
    [Tooltip("How far this AI can see.")]
    public float visionRange = 10f;

    [Tooltip("The full width of the vision cone, in degrees.")]
    public float fieldOfView = 60f;

    // Added for the Lab 10 material-swap requirement.
    [Header("State Materials")]
    public Renderer bodyRenderer;
    public Material patrolMaterial;
    public Material chaseMaterial;

    [Header("Lab 11: Stun")]
    public Material stunnedMaterial;
    public GameObject attackRange;

    [Header("Milestone 3: State Settings")]
    [Min(0f)] public float alertDuration = 0.6f;
    [Min(0f)] public float searchDuration = 2f;
    [Min(0f)] public float lostSightDelay = 0.6f;
    [Min(0.1f)] public float attackDistance = 1.4f;
    [Min(0f)] public float attackExitBuffer = 0.3f;
    public Material alertMaterial;
    public Material investigateMaterial;
    public Material attackMaterial;

    private float stunnedUntil;
    private float stateStartedAt;
    private float lastSeenAt;
    private float searchStartedAt = -1f;
    private float lastProgressAt;
    private Vector3 progressPosition;
    private Vector3 lastSeenPosition;
    private bool hasLastSeenPosition;

    public AIState CurrentState => state;

    public bool IsStunned => state == AIState.Stunned;

    public void Stun(float duration)
    {
        if (duration <= 0f || !isActiveAndEnabled) return;

        ChangeState(AIState.Stunned);
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + duration);

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
        UpdateMaterial();
    }

    [SerializeField] private AIState state = AIState.Patrol;
    private NavMeshAgent agent;
    private int waypointIndex;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (bodyRenderer == null)
            bodyRenderer = GetComponentInChildren<Renderer>();
        SetAttackRange(false);
        UpdateMaterial();
    }

    private void Update()
    {
        // Time.time stops advancing when the result screen pauses the game.
        if (Time.timeScale == 0f) return;
        if (!agent.enabled || !agent.isOnNavMesh) return;

        if (IsStunned)
        {
            if (Time.time < stunnedUntil) return;
            ChangeState(hasLastSeenPosition ? AIState.Investigate : AIState.Patrol);
        }

        bool canSee = CanSeePlayer();
        if (canSee)
        {
            lastSeenPosition = player.position;
            lastSeenAt = Time.time;
            hasLastSeenPosition = true;
        }

        switch (state)
        {
            case AIState.Patrol:
                if (canSee) ChangeState(AIState.Alert);
                else Patrol();
                break;

            case AIState.Alert:
                FacePosition(lastSeenPosition);
                if (Time.time - stateStartedAt >= alertDuration)
                    ChangeState(canSee ? AIState.Chase : AIState.Investigate);
                break;

            case AIState.Chase:
                if (canSee && PlayerDistance() <= attackDistance)
                    ChangeState(AIState.Attack);
                else if (!canSee && Time.time - lastSeenAt >= lostSightDelay)
                    ChangeState(AIState.Investigate);
                else if (canSee) Chase();
                else agent.SetDestination(lastSeenPosition);
                break;

            case AIState.Attack:
                // Damage is only enabled with a clear line of sight and
                // while close enough. Never attack through cover.
                if (!canSee)
                    ChangeState(AIState.Investigate);
                else if (PlayerDistance() > attackDistance + attackExitBuffer)
                    ChangeState(AIState.Chase);
                else FacePosition(player.position);
                break;

            case AIState.Investigate:
                if (canSee)
                {
                    ChangeState(AIState.Alert);
                    break;
                }
                Investigate();
                break;
        }
    }

    private void ChangeState(AIState nextState)
    {
        state = nextState;
        stateStartedAt = Time.time;
        searchStartedAt = -1f;
        lastProgressAt = Time.time;
        progressPosition = transform.position;
        SetAttackRange(state == AIState.Attack);

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            bool stop = state == AIState.Alert || state == AIState.Attack || IsStunned;
            agent.isStopped = stop;
            if (stop)
            {
                agent.ResetPath();
                agent.velocity = Vector3.zero;
            }
            if (state == AIState.Investigate && hasLastSeenPosition)
            {
                agent.stoppingDistance = 0.2f;
                agent.SetDestination(lastSeenPosition);
            }
        }
        UpdateMaterial();
    }

    private void SetAttackRange(bool active)
    {
        // Assign the CHILD trigger, never the Chaser object itself.
        if (attackRange != null && attackRange != gameObject &&
            attackRange.activeSelf != active)
            attackRange.SetActive(active);
    }

    private float PlayerDistance()
    {
        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    private void FacePosition(Vector3 position)
    {
        Vector3 direction = position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation,
            Quaternion.LookRotation(direction), agent.angularSpeed * Time.deltaTime);
    }

    private void Investigate()
    {
        if (!hasLastSeenPosition)
        {
            ChangeState(AIState.Patrol);
            return;
        }
        // Once searching starts, finish its timer independently of the
        // path status. ResetPath/avoidance must not strand this state.
        if (searchStartedAt >= 0f)
        {
            agent.isStopped = true;
            transform.Rotate(0f, 60f * Time.deltaTime, 0f);
            if (Time.time - searchStartedAt >= searchDuration)
                ChangeState(AIState.Patrol);
            return;
        }

        agent.isStopped = false;
        Vector3 travelled = transform.position - progressPosition;
        travelled.y = 0f;
        if (travelled.sqrMagnitude >= 0.01f)
        {
            progressPosition = transform.position;
            lastProgressAt = Time.time;
        }

        // A player's last position can be occupied by their collider, or
        // reachable only via a partial path. Search here if progress stalls.
        bool stalled = Time.time - lastProgressAt >= 1.5f;
        bool timedOut = Time.time - stateStartedAt >= 12f;
        bool arrived = !agent.pathPending &&
            (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + 0.2f);
        if (!arrived && !stalled && !timedOut) return;

        searchStartedAt = Time.time;
        agent.ResetPath();
        agent.isStopped = true;
    }

    // Keep the professor's SetDestination-based chase behaviour.
    private void Chase()
    {
        agent.stoppingDistance = 1.2f;
        agent.SetDestination(player.position);
    }

    // Cycles through waypoints, advancing once close enough to the
    // current one. You don't need to write anything in this method.
    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        waypointIndex %= waypoints.Length;

        agent.stoppingDistance = 0.2f;
        Transform target = waypoints[waypointIndex];
        if (target == null) return;
        agent.SetDestination(target.position);

        // Wait for a valid, complete path before advancing the waypoint.
        if (!agent.pathPending && agent.hasPath &&
            agent.pathStatus == NavMeshPathStatus.PathComplete &&
            agent.remainingDistance < 0.5f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
    }

    // The vision cone: three checks, all of which must be true. The
    // distance check is done for you - the other two are below.
    private bool CanSeePlayer()
    {
        if (player == null) return false;

        // The capsule's origin is already at its body centre.
        Vector3 origin = transform.position;

        // Aim at the player's collider centre instead of their feet.
        Collider playerCollider = player.GetComponent<Collider>();
        Vector3 target = playerCollider != null
            ? playerCollider.bounds.center
            : player.position + Vector3.up;

        Vector3 directionToPlayer = target - origin;
        float distance = directionToPlayer.magnitude;

        if (distance > visionRange) return false;
        if (distance < 0.001f) return true;

        float angle = Vector3.Angle(
            transform.forward, directionToPlayer);

        if (angle > fieldOfView / 2f) return false;

        if (Physics.Raycast(
            origin,
            directionToPlayer.normalized,
            out RaycastHit hit,
            distance + 0.1f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player ||
                  hit.transform.IsChildOf(player);
        }

        return false;
    }
    // Added: swap materials when the state changes.
    private void UpdateMaterial()
    {
        if (bodyRenderer == null) return;
        Material selected = patrolMaterial;
        switch (state)
        {
            case AIState.Alert:
                selected = alertMaterial != null ? alertMaterial : chaseMaterial;
                break;
            case AIState.Investigate:
                selected = investigateMaterial != null ? investigateMaterial : patrolMaterial;
                break;
            case AIState.Chase:
                selected = chaseMaterial;
                break;
            case AIState.Attack:
                selected = attackMaterial != null ? attackMaterial : chaseMaterial;
                break;
            case AIState.Stunned:
                selected = stunnedMaterial != null ? stunnedMaterial : patrolMaterial;
                break;
        }
        if (selected != null) bodyRenderer.sharedMaterial = selected;
    }
}
