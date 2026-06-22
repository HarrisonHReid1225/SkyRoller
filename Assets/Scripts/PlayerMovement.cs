using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float forwardSpeed = 8f;
    [SerializeField] float sideSpeed = 6f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private float currentSideInput;
    private float sideVelocity;
    private float originalForwardSpeed;
    private bool canMove = true;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalForwardSpeed = forwardSpeed;
    }

    public void ActivateSpeedBoost(float boostSpeed, float duration)
    {
        if (!canMove) return;
        StartCoroutine(SpeedBoostRoutine(boostSpeed, duration));
    }

    private IEnumerator SpeedBoostRoutine(float boostSpeed, float duration)
    {
        forwardSpeed = boostSpeed;
        yield return new WaitForSeconds(duration);
        forwardSpeed = originalForwardSpeed;
    }

    // Slowdown Hazard Hook
    public void ApplyMudSlowdown(float slowFactor, float duration)
    {
        if (!canMove) return;
        StartCoroutine(SlowdownRoutine(slowFactor, duration));
    }

    private IEnumerator SlowdownRoutine(float slowFactor, float duration)
    {
        forwardSpeed = originalForwardSpeed * slowFactor;
        yield return new WaitForSeconds(duration);
        forwardSpeed = originalForwardSpeed;
    }

    // Reverse Controls Hazard Hook
    public void ApplyInvertedControls(float duration)
    {
        if (!canMove) return;
        StartCoroutine(InvertRoutine(duration));
    }

    private IEnumerator InvertRoutine(float duration)
    {
        sideSpeed = -Mathf.Abs(sideSpeed);
        yield return new WaitForSeconds(duration);
        sideSpeed = Mathf.Abs(sideSpeed);
    }

    void OnMove(InputValue value)
    {
        if (!canMove) return;
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        currentSideInput = Mathf.SmoothDamp(
            currentSideInput,
            moveInput.x,
            ref sideVelocity,
            0.1f
        );
        
        Vector3 movement = new Vector3(
            currentSideInput * sideSpeed,
            rb.linearVelocity.y,
            forwardSpeed
        );

        rb.linearVelocity = movement;
    }

    public void DisableMovement()
    {
        canMove = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }
}