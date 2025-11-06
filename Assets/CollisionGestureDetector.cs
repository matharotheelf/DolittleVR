using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionGestureDetector : MonoBehaviour
{
    [SerializeField] handColliderDetection topHandCollision;
    [SerializeField] handColliderDetection frontHandCollision;
    [SerializeField] handColliderDetection leftHandCollision;
    [SerializeField] handColliderDetection rightHandCollision;
    [SerializeField] Transform headHeight;
    [SerializeField] GestureController gestureController;

    [SerializeField] float standingThreshold = 0.75f;
    [SerializeField] float crouchingThreshold = 0.7f;

    // Update is called once per frame
    void Update()
    {
        setGesture();
    }

    private void setGesture()
    {
        if (isHedgehogGestureActive())
        {
            gestureController.SetLastRecordedGesture = 1;
        }
        else if (isFireflyGestureActive())
        {
            gestureController.SetLastRecordedGesture = 2;
        }
        else if (isHopperGestureActive())
        {
            gestureController.SetLastRecordedGesture = 3;
        }
        else if (isBirdGestureActive())
        {
            gestureController.SetLastRecordedGesture = 4;
        }
        else if (isSnakeGestureActive())
        {
            gestureController.SetLastRecordedGesture = 5;
        }
        else
        {
            gestureController.SetLastRecordedGesture = 0;
        }
    }

    private bool isStanding() {
        return headHeight.position.y > standingThreshold;
    }

    private bool isCrouching() {
        return headHeight.position.y < crouchingThreshold; 
    }

    private bool isBirdGestureActive() {
        return isStanding() && leftHandCollision.isHandCollision && rightHandCollision.isHandCollision;
    }
    private bool isHopperGestureActive() {
        return isStanding() && frontHandCollision.isHandCollision;
    }

    private bool isSnakeGestureActive()
    {
        return isStanding() && topHandCollision.isHandCollision;
    }

    private bool isFireflyGestureActive() {
        return isCrouching() && leftHandCollision.isHandCollision && rightHandCollision.isHandCollision;
    }

    private bool isHedgehogGestureActive() {
        return isCrouching() && frontHandCollision.isHandCollision;
    }
}
