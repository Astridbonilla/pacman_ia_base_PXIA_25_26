using UnityEngine;

// Màquina d'estats del fantasma roig: CHASE -> FRIGHTENED -> DEAD -> CHASE
public class GhostMS : MonoBehaviour
{
    public enum State { Chase, Frightened, Dead }

    public State myState { get; private set; }

    public float frightenedDuration = 8f;
    public float deadDuration = 3f;   // temps aturat a la posició inicial

    private Ghost ghost;
    private float frightenedTimer;
    private float deadTimer;

    private void Awake()
    {
        ghost = GetComponent<Ghost>();
    }

    private void Start()
    {
        SetState(State.Chase);
    }

    private void Update()
    {
        switch (myState)
        {
            case State.Frightened:
                frightenedTimer -= Time.deltaTime;
                if (frightenedTimer <= 0f) {
                    FrightenedTimerEnds();
                }
                break;

            case State.Dead:
                deadTimer -= Time.deltaTime;
                if (deadTimer <= 0f) {      // torna a perseguir
                    SetState(State.Chase);
                }
                break;
        }
    }

    // Pacman menja una pastilla de poder (també reinicia el temps si ja està espantat)
    public void PacmanEatsEnergizer(float duration)
    {
        if (myState == State.Dead) {
            return;
        }

        frightenedDuration = duration;
        SetState(State.Frightened);
    }

    private void FrightenedTimerEnds()
    {
        if (myState == State.Frightened) {
            SetState(State.Chase);
        }
    }

    // Pacman es menja el fantasma
    public void HitPacman()
    {
        if (myState == State.Frightened) {
            SetState(State.Dead);
        }
    }

    private void SetState(State newState)
    {
        myState = newState;

        switch (newState)
        {
            case State.Chase:
                ghost.frightened.Disable();         // torna l'aspecte normal
                ghost.movement.StartChase();
                break;

            case State.Frightened:
                frightenedTimer = frightenedDuration;
                ghost.frightened.Enable(frightenedDuration);   // aspecte blau
                ghost.movement.StartFlee();
                break;

            case State.Dead:
                deadTimer = deadDuration;
                ghost.frightened.Disable();
                ghost.frightened.body.enabled = false;         // només els ulls
                ghost.movement.StopAndReturnHome();
                break;
        }
    }

    // Quan es reinicia la ronda
    public void ResetMS()
    {
        SetState(State.Chase);
    }
}
