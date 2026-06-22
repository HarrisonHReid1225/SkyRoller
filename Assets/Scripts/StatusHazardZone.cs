using UnityEngine;

public enum HazardType { Slowdown, InvertControls }

public class StatusHazardZone : MonoBehaviour
{
    [SerializeField] private HazardType hazardType;
    [SerializeField] private float duration = 2.5f;
    [SerializeField] float slowFactor = 0.4f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement movement = other.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                if (hazardType == HazardType.Slowdown)
                {
                    movement.ApplyMudSlowdown(slowFactor, duration);
                }
                else if (hazardType == HazardType.InvertControls)
                {
                    movement.ApplyInvertedControls(duration);
                }
            }
        }
    }
}