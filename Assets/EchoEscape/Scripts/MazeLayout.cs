using System.Collections.Generic;
using UnityEngine;

public static class MazeLayout
{
    public const int LevelCount = 5;

    public static int LevelIndex { get; private set; }

    static readonly string[] Names =
    {
        "First Pulse",
        "The Red Tile",
        "It Hears You",
        "Two Dangers",
        "The Long Way"
    };

    static readonly string[] Hints =
    {
        "Space sends sonar. Reach the purple exit.",
        "The red tile ends the run. Go around it.",
        "The patrol hears a pulse fired nearby.",
        "Avoid the tile and the patrol. Gold is optional.",
        "Last maze. The exit does not need the gold."
    };

    static readonly string[][] Levels =
    {
        new[]
        {
            "###########",
            "#S......#.#",
            "#.####..#.#",
            "#.#..#..#.#",
            "#.#..#....#",
            "#......#E.#",
            "###########"
        },
        new[]
        {
            "###############",
            "#S............#",
            "#.#####.#####.#",
            "#.#C..#.#...#.#",
            "#.#.#.#.#.#.#.#",
            "#.#.#...#.#...#",
            "#.#.#######.#.#",
            "#...#H....#..E#",
            "###############"
        },
        new[]
        {
            "#################",
            "#S..#...........#",
            "#.#.#.#########.#",
            "#.#...#.......#.#",
            "#.###.#.#####.#.#",
            "#.....#.#...#...#",
            "#####.#.#.#.###.#",
            "#.....#...#.....#",
            "#.#########.###.#",
            "#............C#E#",
            "#################"
        },
        new[]
        {
            "###############",
            "#S..#.........#",
            "#.#.#.#######.#",
            "#.#...#.....#.#",
            "#.###.#.###.#.#",
            "#.....#.#H#...#",
            "#####.#.#.#.###",
            "#C....#..C#...#",
            "#.#########.#E#",
            "###############"
        },
        new[]
        {
            "###################",
            "#S..#.............#",
            "#.#.#.#########.#.#",
            "#.#...#.......#.#.#",
            "#.#####.#####.#.#.#",
            "#C....#.#...#.#...#",
            "#####.#.#.#.#.###.#",
            "#.....#...#.#.....#",
            "#.#########.#####.#",
            "#.#......C#.....#.#",
            "#.#.#####.#.###.#.#",
            "#...#H....#..C#E..#",
            "###################"
        }
    };

    static readonly Vector2Int[][] Patrols =
    {
        new Vector2Int[0],
        new Vector2Int[0],
        new[] { new Vector2Int(15, 7), new Vector2Int(15, 3), new Vector2Int(11, 5) },
        new[] { new Vector2Int(13, 6), new Vector2Int(13, 4), new Vector2Int(11, 2) },
        new[] { new Vector2Int(16, 11), new Vector2Int(16, 7), new Vector2Int(15, 3) }
    };

    static string[] Rows => Levels[LevelIndex];

    public static int Width => Rows[0].Length;

    public static int Height => Rows.Length;

    public static string LevelName => Names[LevelIndex];

    public static string Hint => Hints[LevelIndex];

    public static Vector2Int[] PatrolPoints => Patrols[LevelIndex];

    public static void SetLevel(int index)
    {
        LevelIndex = Mathf.Clamp(index, 0, LevelCount - 1);
    }

    public static char Cell(int x, int y)
    {
        return Rows[Height - 1 - y][x];
    }

    public static int CountChar(char marker)
    {
        int count = 0;
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Cell(x, y) == marker)
                    count++;
            }
        }

        return count;
    }

    public static bool IsWalkable(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return false;
        return Cell(x, y) != '#';
    }

    public static Vector2Int FindChar(char marker)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Cell(x, y) == marker)
                    return new Vector2Int(x, y);
            }
        }

        return new Vector2Int(-1, -1);
    }

    public static Vector3 CellCenter(int x, int y)
    {
        return new Vector3(x, y, 0f);
    }

    public static void ValidateAll()
    {
        int previous = LevelIndex;
        for (int level = 0; level < LevelCount; level++)
        {
            SetLevel(level);
            if (CountChar('S') != 1 || CountChar('E') != 1)
                throw new System.InvalidOperationException(LevelName + " needs one start and one exit.");

            Vector2Int start = FindChar('S');
            Vector2Int exit = FindChar('E');
            if (FindPath(start, exit).Count == 0)
                throw new System.InvalidOperationException(LevelName + " exit is unreachable.");

            Vector2Int hazard = FindChar('H');
            if (hazard.x >= 0 && FindPath(start, exit, hazard).Count == 0)
                throw new System.InvalidOperationException(LevelName + " hazard blocks the only path.");

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Cell(x, y) == 'C' && FindPath(start, new Vector2Int(x, y)).Count == 0)
                        throw new System.InvalidOperationException(LevelName + " has an unreachable pickup.");
                }
            }

            Vector2Int[] patrol = PatrolPoints;
            for (int i = 0; i < patrol.Length; i++)
            {
                Vector2Int point = patrol[i];
                if (!IsWalkable(point.x, point.y) || Cell(point.x, point.y) == 'S' || Cell(point.x, point.y) == 'E')
                    throw new System.InvalidOperationException(LevelName + " patrol point is invalid: " + point);
                if (FindPath(point, patrol[(i + 1) % patrol.Length]).Count == 0)
                    throw new System.InvalidOperationException(LevelName + " patrol is disconnected.");
            }
        }

        SetLevel(previous);
    }

    public static List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        return FindPath(start, goal, new Vector2Int(-1, -1));
    }

    public static List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal, Vector2Int blocked)
    {
        var path = new List<Vector2Int>();
        if (!IsWalkable(start.x, start.y) || !IsWalkable(goal.x, goal.y))
            return path;
        if (start == blocked || goal == blocked)
            return path;

        var queue = new Queue<Vector2Int>();
        var previous = new Dictionary<Vector2Int, Vector2Int>();
        queue.Enqueue(start);
        previous[start] = start;

        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            if (current == goal)
                break;

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;
                if (next == blocked || previous.ContainsKey(next) || !IsWalkable(next.x, next.y))
                    continue;

                previous[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!previous.ContainsKey(goal))
            return path;

        Vector2Int step = goal;
        while (step != start)
        {
            path.Add(step);
            step = previous[step];
        }

        path.Add(start);
        path.Reverse();
        return path;
    }
}
