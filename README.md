# Pac-man (2D)

Per a que quan el Pacman menge una pastilla de poder, el fantasma roig ha de fugir d’ell.
Si el Pacman es menja un fantasma, aquest haurà de tornar a la seua posició inicial i tornar a perseguir el Pacman després d’un temps.

Per a que pase aixó he d'utilitzat una màquina d'estats finits (`GhostMS.cs`) al fantasma roig amb tres estats

- **Chase**: el fantasma persegueix Pacman amb A* (`AIDestinationSetter` apuntant a Pacman). Estat inicial.

- **Frightened**: quan Pacman menja una pastilla de poder, el fantasma es posa blau i fuig. Cada 0,5 s tria, entre els punts del mapa (`targets`), el més llunyà de Pacman i va cap allí amb A*. Quan acaba el temporitzador torna a Chase.

- **Dead**: si Pacman es menja el fantasma estant en Frightened, aquest torna a la posició inicial (només es veuen els ulls), s'atura `deadDuration` segons i després torna a Chase. Mentre està mort no pot matar Pacman.

### Canvis
#### GameManager.cs
```csharp
public void PowerPelletEaten(PowerPellet pellet)
    {
        for (int i = 0; i < ghosts.Length; i++)
        {
            if (ghosts[i].ms != null) {
                ghosts[i].ms.PacmanEatsEnergizer(pellet.duration);   // fantasma roig: via FSM
            } else {
                ghosts[i].frightened.Enable(pellet.duration);
            }
        }

        PelletEaten(pellet);
        CancelInvoke(nameof(ResetGhostMultiplier));
        Invoke(nameof(ResetGhostMultiplier), pellet.duration);
    }
```
#### Ghost.cs


```csharp
public GhostMS ms { get; private set; }
...
ms = GetComponent<GhostMS>();
...

if (ms != null) {
    ms.ResetMS();
}
...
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
```

### `GhostMovement.cs`
```csharp
public enum AIMode { Chase, Flee, Stopped }
public AIMode mode { get; private set; } = AIMode.Chase;

// Aquests punts s'usen com a destins de fuga (agafa el més llunyà de Pacman)
[SerializeField] private Transform[] targets;
[SerializeField] private Transform pacman;
[SerializeField] private float fleeRepathTime = 0.5f;

private IAstarAI ai;
private AIDestinationSetter destinationSetter;
private float fleeTimer;
...

private void Awake()
{
    rb = GetComponent<Rigidbody2D>();
    startingPosition = transform.position;
    ai = GetComponent<IAstarAI>();
    destinationSetter = GetComponent<AIDestinationSetter>();
}
...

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
...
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
```
