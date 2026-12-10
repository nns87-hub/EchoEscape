using UnityEngine;

[DefaultExecutionOrder(-200)]
public class LevelBuilder : MonoBehaviour
{
    public Sprite square;
    public Sprite circle;
    public Material material;
    public PhysicsMaterial2D frictionless;

    void Awake()
    {
        if (!GameController.ResumePlaying)
            MazeLayout.SetLevel(0);

        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        EchoEscapeFactory.Populate(transform, new PrototypeSprites
        {
            square = square,
            circle = circle,
            material = material,
            frictionless = frictionless
        });
    }
}
