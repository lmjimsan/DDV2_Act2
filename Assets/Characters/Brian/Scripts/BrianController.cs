using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator), typeof(Rigidbody))]
public class BrianController : MonoBehaviour
{
    private const string StandardIdleStateName = "Standard Idle";
    private const string TriggerDwarfIdle = "playDwarfIdle";
    private const string TriggerSadIdle = "playSadIdle";
    private const string TriggerReturnToIdle = "returnToIdle";
    private const string LocomotionSpeedParameter = "locomotionSpeed";

    private Animator animator;
    private Rigidbody rb;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float runSpeed = 4.5f;
    public float rotationSpeed = 120f;
    public float locomotionBlendRate = 6f;

    [Header("Idle Variation")]
    public float idleVariationMinDelay = 3f;
    public float idleVariationMaxDelay = 5f;
    public float idleVariationHoldTime = 1.5f;

    [Header("Positions")]
    public Transform standUpBed;
    public Transform sitDownBed;

    private bool isSitting = true;
    private bool isRunning;
    private float moveInput;
    private float turnInput;
    private float currentLocomotionSpeed;
    private Coroutine idleVariationRoutine;
    private bool useDwarfIdleNext = true;
    private bool isPlayingVariation = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        SnapToSitDownBed();
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            moveInput = 0f;
            turnInput = 0f;
            StopIdleVariation();
            return;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isSitting)
            {
                StartCoroutine(StandUpRoutine());
            }
            else
            {
                StartCoroutine(SitDownRoutine());
            }
        }

        ReadMovementInput();
        UpdateLocomotionAnimation();
        UpdateIdleVariation();
    }

    void FixedUpdate()
    {
        ApplyPhysicsMovement();
    }

    void ReadMovementInput()
    {
        if (isSitting)
        {
            moveInput = 0f;
            turnInput = 0f;
            isRunning = false;
            return;
        }

        moveInput = 0f;
        turnInput = 0f;
        isRunning = false;

        if (Keyboard.current.wKey.isPressed)
        {
            moveInput += 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            moveInput -= 1f;
        }

        if (moveInput != 0f && Keyboard.current.leftShiftKey.isPressed)
        {
            isRunning = true;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            turnInput -= 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            turnInput += 1f;
        }
    }

    void ApplyPhysicsMovement()
    {
        if (rb == null || isSitting)
        {
            return;
        }

        float currentMoveSpeed = isRunning ? runSpeed : moveSpeed;
        Vector3 moveDelta = transform.forward * moveInput * currentMoveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + moveDelta);

        float turnDelta = turnInput * rotationSpeed * Time.fixedDeltaTime;
        Quaternion targetRotation = rb.rotation * Quaternion.Euler(0f, turnDelta, 0f);
        rb.MoveRotation(targetRotation);
    }

    void UpdateLocomotionAnimation()
    {
        if (animator == null)
        {
            return;
        }

        float targetLocomotionSpeed = 0f;
        if (!isSitting && moveInput != 0f)
        {
            targetLocomotionSpeed = isRunning ? 1f : 0.5f;
        }

        currentLocomotionSpeed = Mathf.MoveTowards(
            currentLocomotionSpeed,
            targetLocomotionSpeed,
            locomotionBlendRate * Time.deltaTime);

        animator.SetFloat(LocomotionSpeedParameter, currentLocomotionSpeed);
    }

    void UpdateIdleVariation()
    {
        if (isSitting || HasMovementInput())
        {
            StopIdleVariation();
            return;
        }

        if (idleVariationRoutine == null && IsInAnimatorState(StandardIdleStateName))
        {
            idleVariationRoutine = StartCoroutine(IdleVariationRoutine());
        }
    }

    bool HasMovementInput()
    {
        return moveInput != 0f || turnInput != 0f;
    }

    bool IsInAnimatorState(string stateName)
    {
        if (animator == null)
        {
            return false;
        }

        return animator.GetCurrentAnimatorStateInfo(0).IsName(stateName);
    }

    IEnumerator IdleVariationRoutine()
    {
        while (!isSitting)
        {
            float delay = Random.Range(idleVariationMinDelay, idleVariationMaxDelay);
            yield return new WaitForSeconds(delay);

            if (isSitting || HasMovementInput() || !IsInAnimatorState(StandardIdleStateName))
            {
                continue;
            }

            string trigger = useDwarfIdleNext ? TriggerDwarfIdle : TriggerSadIdle;
            useDwarfIdleNext = !useDwarfIdleNext;

            isPlayingVariation = true;
            animator.SetTrigger(trigger);
            yield return new WaitForSeconds(idleVariationHoldTime);
            isPlayingVariation = false;
        }

        idleVariationRoutine = null;
    }

    void StopIdleVariation()
    {
        if (idleVariationRoutine != null)
        {
            StopCoroutine(idleVariationRoutine);
            idleVariationRoutine = null;
        }

        if (animator != null && !isSitting && isPlayingVariation)
        {
            animator.ResetTrigger(TriggerDwarfIdle);
            animator.ResetTrigger(TriggerSadIdle);
            animator.SetTrigger(TriggerReturnToIdle);
            isPlayingVariation = false;
        }
    }

    IEnumerator StandUpRoutine()
    {
        isSitting = false;

        animator.SetBool("isSitting", false);

        yield return null;
    }

    IEnumerator SitDownRoutine()
    {
        isSitting = true;
        StopIdleVariation();

        animator.SetBool("isSitting", true);

        yield return null;
    }

    public void SnapToStandUpBed()
    {
        if (standUpBed == null)
        {
            Debug.LogWarning("StandUpBed no está asignado en BrianController.");
            return;
        }

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = standUpBed.position;
            return;
        }

        transform.position = standUpBed.position;
    }

    public void SnapToSitDownBed()
    {
        if (sitDownBed == null)
        {
            Debug.LogWarning("SitDownBed no está asignado en BrianController.");
            return;
        }

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = sitDownBed.position;
            rb.rotation = sitDownBed.rotation;
            return;
        }

        transform.position = sitDownBed.position;
        transform.rotation = sitDownBed.rotation;
    }
}