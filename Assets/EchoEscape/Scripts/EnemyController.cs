using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    public float speed = 1.8f;
    public float hearingRadius = 7f;

    const float SearchSeconds = 1f;
    const float ArriveDistance = 0.04f;

    enum Mode
    {
        Patrol,
        Investigate,
        Search
    }

    Rigidbody2D body;
    Mode mode = Mode.Patrol;
    readonly List<Vector2Int> path = new List<Vector2Int>();
    int pathIndex;
    int patrolIndex = 1;
    float searchUntil;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        EchoPulseController.PulseEmitted += OnPulse;
    }

    void OnDisable()
    {
        EchoPulseController.PulseEmitted -= OnPulse;
    }

    void Start()
    {
        GoToPatrol(1);
    }

    void FixedUpdate()
    {
        if (GameController.Instance == null || GameController.Instance.State != GameState.Playing)
            return;

        if (mode == Mode.Search)
        {
            if (Time.time >= searchUntil)
                GoToPatrol(patrolIndex);
            return;
        }

        FollowPath();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
            return;
        if (GameController.Instance == null || GameController.Instance.State != GameState.Playing)
            return;

        GameController.Instance.Lose("The patrol caught you.");
    }

    void OnPulse(Vector2 origin)
    {
        if (GameController.Instance == null || GameController.Instance.State != GameState.Playing)
            return;
        if (Vector2.Distance(body.position, origin) > hearingRadius)
            return;

        Vector2Int cell = NearestWalkable(origin);
        if (cell.x < 0)
            return;

        List<Vector2Int> route = MazeLayout.FindPath(CurrentCell(), cell);
        if (route.Count == 0)
            return;

        mode = Mode.Investigate;
        SetPath(route);
    }

    void FollowPath()
    {
        if (pathIndex >= path.Count)
        {
            Arrive();
            return;
        }

        Vector2 target = MazeLayout.CellCenter(path[pathIndex].x, path[pathIndex].y);
        Vector2 offset = target - body.position;
        float step = speed * Time.fixedDeltaTime;
        if (offset.magnitude <= Mathf.Max(step, ArriveDistance))
        {
            body.MovePosition(target);
            pathIndex++;
            if (pathIndex >= path.Count)
                Arrive();
            return;
        }

        body.MovePosition(body.position + offset.normalized * step);
    }

    void Arrive()
    {
        if (mode == Mode.Investigate)
        {
            mode = Mode.Search;
            searchUntil = Time.time + SearchSeconds;
            return;
        }

        int next = (patrolIndex + 1) % MazeLayout.PatrolPoints.Length;
        GoToPatrol(next);
    }

    void GoToPatrol(int index)
    {
        mode = Mode.Patrol;
        patrolIndex = index;
        List<Vector2Int> route = MazeLayout.FindPath(CurrentCell(), MazeLayout.PatrolPoints[index]);
        if (route.Count == 0)
            return;

        SetPath(route);
    }

    void SetPath(List<Vector2Int> route)
    {
        path.Clear();
        path.AddRange(route);
        pathIndex = 0;
        if (path.Count > 0 && path[0] == CurrentCell())
            pathIndex = 1;
    }

    Vector2Int CurrentCell()
    {
        return Vector2Int.RoundToInt(body.position);
    }

    static Vector2Int NearestWalkable(Vector2 world)
    {
        Vector2Int guess = Vector2Int.RoundToInt(world);
        if (MazeLayout.IsWalkable(guess.x, guess.y))
            return guess;

        for (int radius = 1; radius <= 2; radius++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (Mathf.Abs(x) != radius && Mathf.Abs(y) != radius)
                        continue;
                    int cx = guess.x + x;
                    int cy = guess.y + y;
                    if (MazeLayout.IsWalkable(cx, cy))
                        return new Vector2Int(cx, cy);
                }
            }
        }

        return new Vector2Int(-1, -1);
    }
}
