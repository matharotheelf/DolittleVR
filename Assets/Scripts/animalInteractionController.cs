using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using InteractML;
using System;

public class AnimalInteractionController : MonoBehaviour
{
    [SerializeField] GestureController gestureController;
    [SerializeField] PitchDetectDemo pitchDetectionController;
    [SerializeField] Animator objectAnimator;
    [SerializeField] Animator objectContainerAnimator;
    [SerializeField] int gestureActivationIndex;
    [SerializeField] float attentionChangeSpeed = 0.01f;
    [SerializeField] float handControllerSpeedSmoothingCoef = 0.05f;
    [SerializeField] float volumeSmoothingCoef = 0.01f;
    [SerializeField] float animationSpeedSmoothingCoef = 0.2f;
    [SerializeField] float interactionMuliplier;

    public float attentionParameter = 0f;
    public float currentAnimationSpeed = 0f;
    private float smoothedHandControllerSpeed = 0f;
    public float smoothedVolume = 0f;

    private float attentionLossStart;
    private enum AttentionState { FullAttention, LosingAttention, NoAttention };
    private AttentionState currentAttentionState = AttentionState.NoAttention;

    // Update is called once per frame

    void Start()
    {
        objectAnimator.speed = currentAnimationSpeed;
    }
    void FixedUpdate()
    {
        if (gestureActivationIndex == gestureController.currentActiveGesture)
        {
            attentionParameter += attentionChangeSpeed;
        } else
        {
            attentionParameter -= attentionChangeSpeed/7.5f;
        }

        attentionParameter = Math.Clamp(attentionParameter, 0f, 1f);

        Debug.Log("ATTENTION" + attentionParameter);

        if (attentionParameter >= 0.2f)
        {
            objectContainerAnimator.SetBool("IsAttracted", true);
        }

        if (attentionParameter <= 0.05f)
        {
            objectContainerAnimator.SetBool("IsAttracted", false);
        }

        updateSmoothedVolume();
        generateUserResponse();
    }

    private float averageHandControllerSpeed()
    {
        float leftHandControllerSpeed = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.LTouch).magnitude;
        float rightHandControllerSpeed = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch).magnitude;

        return (leftHandControllerSpeed + rightHandControllerSpeed) / 2f;
    }

    private void updateSmoothedVolume()
    {
        smoothedVolume = smoothedVolume + volumeSmoothingCoef * (currentVolume() - smoothedVolume);
    }

    private void updateSmoothedHandControllerSpeed()
    {
        smoothedHandControllerSpeed = smoothedHandControllerSpeed + handControllerSpeedSmoothingCoef * (averageHandControllerSpeed() - smoothedHandControllerSpeed);
    }

    private void updateAnimationSpeed()
    {
        if(objectContainerAnimator.GetBool("IsAttracted"))
        {
            float interactionLevel = smoothedHandControllerSpeed * attentionParameter * interactionMuliplier;
            currentAnimationSpeed = currentAnimationSpeed + animationSpeedSmoothingCoef * (interactionLevel - currentAnimationSpeed);
        } else
        {
            currentAnimationSpeed = 0f;
        }
    }

/*    private void loseAttention()
    {
        float attentionLossRatio = (Time.time - attentionLossStart) / attentionLossDuration;

        attentionParameter = Mathf.Lerp(1f, 0f, attentionLossRatio);

        if (attentionParameter == 0f)
        {
            currentAttentionState = AttentionState.NoAttention;
        }
    }

    private void startLoseAttention()
    {
        attentionLossStart = Time.time;
        currentAttentionState = AttentionState.LosingAttention;
    }*/

    private void generateUserResponse()
    {
        updateSmoothedHandControllerSpeed();

        updateAnimationSpeed();

        objectAnimator.speed = currentAnimationSpeed;

        Color objectColour = new Color(0f, 0f, currentAnimationSpeed, 1.0f);

        gameObject.GetComponent<MeshRenderer>().material.SetColor("_Color", objectColour);
    }

    private float currentVolume()
    {
        return pitchDetectionController.volume;
    }
}
