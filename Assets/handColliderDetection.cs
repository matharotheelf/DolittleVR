using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class handColliderDetection : MonoBehaviour
{
    [SerializeField] GameObject handObjectLeft;
    [SerializeField] GameObject handObjectRight;

    public bool isHandCollision = false;

    private bool isHandCollisionLeft = false;
    private bool isHandCollisionRight = false;

    void Start()
    {
        if (handObjectLeft == null)
        {
            isHandCollisionLeft = true;
        }

        if (handObjectRight == null)
        {
            isHandCollisionRight = true;
        }
    }

    void Update()
        {
            isHandCollision = isHandCollisionLeft && isHandCollisionRight;
        }

    private void OnTriggerStay(Collider otherColllider)
    {
        if(handObjectLeft != null && otherColllider.gameObject.CompareTag(handObjectLeft.tag))
        {
            isHandCollisionLeft = true;
        } else if(handObjectRight != null && otherColllider.gameObject.CompareTag(handObjectRight.tag))
        {
            isHandCollisionRight = true;
        }
    }

    private void OnTriggerExit(Collider otherColllider)
    {
        if (handObjectLeft != null && otherColllider.gameObject.CompareTag(handObjectLeft.tag))
        {
            isHandCollisionLeft = false;
        }
        else if (handObjectRight != null && otherColllider.gameObject.CompareTag(handObjectRight.tag))
        {
            isHandCollisionRight = false;
        }
    }
}
