using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using InteractML;
using System;

public class CylinderColourChanger : MonoBehaviour
{
    public float cylinderAttention;

    [SerializeField] GestureController gestureController;
    [SerializeField] PitchDetectDemo pitchDetectionController;
    [SerializeField] Animator objectAnimator;
    [SerializeField] int gestureActivationIndex;
    [SerializeField] float attentionLossDuration;
    [SerializeField] float handControllerSpeedSmoothingCoef = 0.05f;
    [SerializeField] float animationSpeedSmoothingCoef = 0.2f;

    private float attentionParameter = 0f;
    private float currentAnimationSpeed = 0f;
    private float smoothedHandControllerSpeed = 0f;

    private float attentionLossStart;
    private enum AttentionState { FullAttention, LosingAttention, NoAttention };
    private AttentionState currentAttentionState = AttentionState.NoAttention;

    // Update is called once per frame

    void Start()
    {
        objectAnimator.speed = currentAnimationSpeed;
    }
    void Update()
    {
        if (gestureActivationIndex == gestureController.SetLastRecordedGesture)
        {
            currentAttentionState = AttentionState.FullAttention;
            attentionParameter = 1f;
        } else if (currentAttentionState == AttentionState.FullAttention)
        {
            startLoseAttention();
        }
        else if (currentAttentionState == AttentionState.LosingAttention)
        {
            loseAttention();
        } else if (currentAttentionState == AttentionState.NoAttention)
        {
            attentionParameter = 0f;
        }

        generateUserResponse();
    }

    private float averageHandControllerSpeed()
    {
        float leftHandControllerSpeed = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.LTouch).magnitude;
        float rightHandControllerSpeed = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch).magnitude;

        return (leftHandControllerSpeed + rightHandControllerSpeed)/2f;
    }

    private void updateSmoothedHandControllerSpeed()
    {
        smoothedHandControllerSpeed = smoothedHandControllerSpeed + handControllerSpeedSmoothingCoef * (averageHandControllerSpeed() - smoothedHandControllerSpeed);
    }

    private void updateAnimationSpeed()
    {
        float interactionLevel = smoothedHandControllerSpeed * attentionParameter * pitchDetectionController.volume / 2;
        currentAnimationSpeed = currentAnimationSpeed + animationSpeedSmoothingCoef * (interactionLevel - currentAnimationSpeed);
    }

    private void loseAttention()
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
    }

    private void generateUserResponse()
    {
        updateSmoothedHandControllerSpeed();

        updateAnimationSpeed();

        objectAnimator.speed = currentAnimationSpeed;

        Color objectColour = new Color(0f, 0f, currentAnimationSpeed, 1.0f);

        gameObject.GetComponent<MeshRenderer>().material.SetColor("_Color", objectColour);
    }
}
