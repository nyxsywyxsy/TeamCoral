using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sngty;

public class ExampleCommunicator : MonoBehaviour
{
    public SingularityManager mySingularityManager;
    DeviceSignature myDevice = new DeviceSignature();

    public GameObject UIInterfacePanel;
    public TMPro.TMP_Text _debugText;
    public string DeviceName;

    // public variables are assigned a value in the inspector
    public GameObject objectToHide;

    // Start is called before the first frame update
    void Start()
    {
        List<DeviceSignature> pairedDevices = mySingularityManager.GetPairedDevices();

        //You are looking for a device with a specific name (in this case Name_Board_Here):
        for (int i = 0; i < pairedDevices.Count; i++)
        {
            if (DeviceName.Equals(pairedDevices[i].name))
            {
                myDevice = pairedDevices[i];
                _debugText.text = "Found " + pairedDevices[i].mac.ToString();
                mySingularityManager.ConnectToDevice(myDevice);
                break;
            }
            else
            {
                _debugText.text = "No match";
            }
        }

        if (!myDevice.Equals(default(DeviceSignature)))
        {
            // TBD
        }
    }

    public void onConnected()
    {
        Debug.Log("Connected to device");
        _debugText.text = "Connected to the Microcontroller";
        // send a string ("1") to the connected microcontroller to test
        mySingularityManager.sendMessage("1", myDevice);
    }

    public void onMessageRecieved(string message)
    {
        Debug.Log("Message received from device: " + message);
        _debugText.text = "Message received: " + message;
        UIInterfacePanel.SetActive(false);

        if ("1".Equals(message))
        {
            //            Whatever occurs when a 1 is received from the device

        }
        else
        {
            //            Whatever occurs when no 1 is received

        }

        // if message received is "on", reactivate objectToHide
        if ("on".Equals(message))
        {
            objectToHide.SetActive(true);
            // if message received is "off", deactivate objectToHide
        }
        else if ("off".Equals(message))
        {
            objectToHide.SetActive(false);
        }
    }

    public void onError(string errorMessage)
    {
        Debug.LogError("Error with Singularity: " + errorMessage);
        _debugText.text = "Error with Singularity" + errorMessage;
    }

    // new function that, when triggered, will send a message of "grab" to the connected bluetooth microcontroller
    public void sendGrabMessage()
    {
        mySingularityManager.sendMessage("grab", myDevice);
    }

    // new function that, when triggered, will send a message of "release" to the connected bluetooth microcontroller
    public void sendReleaseMessage()
    {
        mySingularityManager.sendMessage("release", myDevice);
    }
}