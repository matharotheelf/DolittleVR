using InteractML;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using TMPro;
using UnityEngine;

public class IMLModelTrigger : MonoBehaviour
{
    [SerializeField] IMLComponent interactMLComponent;
    [SerializeField] GestureController gestureController;
    [SerializeField] PitchDetectDemo pitchDetectionController;
    [SerializeField] TMP_Text modelStatusText;
    [SerializeField] int modelRunDuration;
    [SerializeField] int noDetectionCoolDownDuration;
    [SerializeField] int detectionCoolDownDuration;
    [SerializeField] float modelTriggerSpeed;
    [SerializeField] float modelTriggerVolume = 1f;
    [SerializeField] float handControllerSpeedSmoothingCoef = 0.05f;

    [SerializeField] string modelReadyText = "Ready to detect gesture!";
    [SerializeField] string modelRunningText = "Detecting gesture";
    [SerializeField] string gestureDetectedText = "detected!";

    private float smoothedHandControllerSpeed = 0f;

    enum ModelState { ModelReady, ModelRunning, GestureDetected }
    private ModelState currentModelState = ModelState.ModelReady;

    // Update is called once per frame
    void Update()
    {
        updateSmoothedHandControllerSpeed();

        if (currentModelState == ModelState.ModelReady && smoothedHandControllerSpeed > modelTriggerSpeed && pitchDetectionController.volume > modelTriggerVolume)
        {
            StartCoroutine(runModelCycle());
        }
    }

    private void triggerModelToggle (bool isStartingRunning)
    {
        Debug.Log("running model");

        foreach (var MLSystemNode in interactMLComponent.MLSystemNodeList)
        {
            if (MLSystemNode)
            {
                // Toggle Run only if the model is trained (and it is not DTW, the user should do that)
                if (MLSystemNode.Trained)
                    if (MLSystemNode.Running != isStartingRunning)
                    {
                        IMLEventDispatcher.ToggleRunCallback(MLSystemNode.id);
                    }
                 }
            }
        }
    
    IEnumerator runModelCycle()
    {
        currentModelState = ModelState.ModelRunning;
        triggerModelToggle(true);
        modelStatusText.text = modelRunningText;

        yield return new WaitForSeconds(modelRunDuration);

        triggerModelToggle(false);
        currentModelState = ModelState.GestureDetected;

        yield return new WaitForSeconds(1);

        string currentGestureName = gestureController.gestureNames[(int)gestureController.SetLastRecordedGesture];
        modelStatusText.text = currentGestureName + gestureDetectedText;

        if (gestureController.SetLastRecordedGesture == 0)
        {
            yield return new WaitForSeconds(noDetectionCoolDownDuration);
        } else
        {
            yield return new WaitForSeconds(detectionCoolDownDuration);
        }

        gestureController.SetLastRecordedGesture = 0;
        currentModelState = ModelState.ModelReady;
        modelStatusText.text = modelReadyText;
    }

    private void updateSmoothedHandControllerSpeed()
    {
        smoothedHandControllerSpeed = handControllerSpeedSmoothingCoef * (averageHandControllerSpeed() - smoothedHandControllerSpeed);
    }

    private float averageHandControllerSpeed()
    {
        float leftHandControllerSpeed = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.LTouch).magnitude;
        float rightHandControllerSpeed = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch).magnitude;

        return (leftHandControllerSpeed + rightHandControllerSpeed) / 2f;
    }
}
