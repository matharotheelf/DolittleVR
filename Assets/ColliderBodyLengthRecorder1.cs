using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderBodyLengthRecorder : MonoBehaviour
{
    [SerializeField] Transform headTransform;
    [SerializeField] Transform leftHandTransform;
    [SerializeField] Transform rightHandTransform;

    [SerializeField] Transform leftColliderTransform;
    [SerializeField] Transform rightColliderTransform;
    [SerializeField] Transform frontColliderTransform;
    [SerializeField] Transform topColliderTransform;

    public float stretchedArmLength = 1f;
    public float standingHeadHeight = 1f;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.JoystickButton2))
        {
            Debug.Log("Recording Body Data");
            setHeadHeight();
            setArmLength();
        };
    }

    void setHeadHeight()
    {
        standingHeadHeight = headTransform.position.y;
    }

    void setArmLength()
    {
        stretchedArmLength = Vector3.Magnitude(leftHandTransform.position - rightHandTransform.position);

        leftColliderTransform.localPosition = 0.75f * stretchedArmLength * Vector3.left;
        rightColliderTransform.localPosition = 0.75f * stretchedArmLength * Vector3.right;
        topColliderTransform.localPosition = 0.25f * stretchedArmLength * Vector3.up;
        frontColliderTransform.localPosition = 0.25f * stretchedArmLength * Vector3.forward;

        topColliderTransform.localScale = new Vector3(1, 0.5f * stretchedArmLength, 1);
        frontColliderTransform.localScale = new Vector3(1, 1, 0.25f * stretchedArmLength);
    }
}
