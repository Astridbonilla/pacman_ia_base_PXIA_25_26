using UnityEngine;
using Pathfinding;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostMovement : MonoBehaviour
{
    public float speed = 8f;
    public float speedMultiplier = 1f;
    public Vector2 initialDirection;
    public LayerMask obstacleLayer;

    public Rigidbody2D rb { get; private set; }
    public Vector2 direction { get; private set; }
    public Vector2 nextDirection { get; private set; }
    public Vector3 startingPosition { get; private set; }

    // Pathfinding (A*)
    public enum AIMode { Chase, Flee, Stopped }
    public AIMode mode { get; private set; } = AIMode.Chase;

    // Aquests punts s'usen com a destins de fuga (agafa el més llunyà de Pacman)
    [SerializeField] private Transform[] targets;
    [SerializeField] private Transform pacman;
    [SerializeField] private float fleeRepathTime = 0.5f;

    private IAstarAI ai;
    private AIDestinationSetter destinationSetter;
    private float fleeTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startingPosition = transform.position;
        ai = GetComponent<IAstarAI>();
        destinationSetter = GetComponent<AIDestinationSetter>();
    }

    private void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        speedMultiplier = 1f;
        direction = initialDirection;
        nextDirection = Vector2.zero;
        transform.position = startingPosition;
        rb.isKinematic = false;
        enabled = true;
    }

    private void Update()
    {
        if (mode != AIMode.Flee || targets == null || targets.Length == 0) {
            return;
        }

        fleeTimer -= Time.deltaTime;
        if (fleeTimer <= 0f) {
            fleeTimer = fleeRepathTime;
            PickFleeTarget();
        }
    }

    // --- Cridats des de la FSM (GhostMS) ---

    public void StartChase()
    {
        mode = AIMode.Chase;
        ai.isStopped = false;
        destinationSetter.target = pacman;
    }

    public void StartFlee()
    {
        mode = AIMode.Flee;
        ai.isStopped = false;
        fleeTimer = 0f;
        PickFleeTarget();
    }

    public void StopAndReturnHome()
    {
        mode = AIMode.Stopped;
        destinationSetter.target = null;
        ai.isStopped = true;
        ai.Teleport(startingPosition, true);
    }

    private void PickFleeTarget()
    {
        Transform best = null;
        float maxDistance = float.MinValue;

        foreach (Transform t in targets)
        {
            float d = (t.position - pacman.position).sqrMagnitude;
            if (d > maxDistance) {
                maxDistance = d;
                best = t;
            }
        }

        if (best != null) {
            destinationSetter.target = best;
        }
    }

    // --- Codi original (el necessiten altres scripts) ---

    public void SetDirection(Vector2 direction, bool forced = false)
    {
        if (forced || !Occupied(direction))
        {
            this.direction = direction;
            nextDirection = Vector2.zero;
        }
        else
        {
            nextDirection = direction;
        }
    }

    public bool Occupied(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, Vector2.one * 0.75f, 0f, direction, 1.5f, obstacleLayer);
        return hit.collider != null;
    }

}
