using UnityEngine;

public enum WorldTriggerKind
{
    Exit,
    Hazard,
    Pickup
}

public class WorldTrigger : MonoBehaviour
{
    public WorldTriggerKind kind;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
            return;
        if (GameController.Instance == null || GameController.Instance.State != GameState.Playing)
            return;

        if (kind == WorldTriggerKind.Exit)
            GameController.Instance.Win();
        else if (kind == WorldTriggerKind.Hazard)
            GameController.Instance.Lose();
        else if (kind == WorldTriggerKind.Pickup)
        {
            GameController.Instance.Collect();
            gameObject.SetActive(false);
        }
    }
}
