using UnityEngine;

[DefaultExecutionOrder(-10)]
[RequireComponent(typeof(GhostMovement))]
public class Ghost : MonoBehaviour
{
    public GhostMovement movement { get; private set; }
    public GhostHome home { get; private set; }
    public GhostScatter scatter { get; private set; }
    public GhostChase chase { get; private set; }
    public GhostFrightened frightened { get; private set; }
    public GhostMS ms { get; private set; }
    public GhostBehavior initialBehavior;
    public Transform target;
    public int points = 200;

    private void Awake()
    {
        movement = GetComponent<GhostMovement>();
        home = GetComponent<GhostHome>();
        scatter = GetComponent<GhostScatter>();
        chase = GetComponent<GhostChase>();
        frightened = GetComponent<GhostFrightened>();
        ms = GetComponent<GhostMS>(); // només el fantasma roig el té
    }

    private void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        gameObject.SetActive(true);
        movement.ResetState();

        if (ms != null) {
            ms.ResetMS();
        }

        frightened.Disable();
        chase.Disable();
        scatter.Enable();

        if (home != initialBehavior) {
            home.Disable();
        }

        if (initialBehavior != null) {
            initialBehavior.Enable();
        }
    }

    public void SetPosition(Vector3 position)
    {
        // Keep the z-position the same since it determines draw depth
        position.z = transform.position.z;
        transform.position = position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
    {
        // Mort: ignorem col·lisions fins que torne a casa
        if (ms != null && ms.myState == GhostMS.State.Dead) {
            return;
        }

        bool isFrightened = ms != null ? ms.myState == GhostMS.State.Frightened : frightened.enabled;

        if (isFrightened) {
            if (ms != null) ms.HitPacman();
            GameManager.Instance.GhostEaten(this);
        } else {
            GameManager.Instance.PacmanEaten();
        }
    }
}

}
