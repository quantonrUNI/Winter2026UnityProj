using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    private float yaw;
    private float pitch;
    [SerializeField] private float lookSensitivity = 0.1f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
    }

    private void LateUpdate()
    {
        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue()); //the amount the mouse has moved since the last frame
        if(mouseDelta !=  Vector2.zero)
        {
            //Debug.Log("mouse delta x: " + mouseDelta.x + "    mouse delta y: " + mouseDelta.y);
        }
        yaw += mouseDelta.x * lookSensitivity;
        pitch -= mouseDelta.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -90f, 90f);// stops playing looking upside down

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f); //sets camera rotation
        float playerHeadOffset = 1.6f;
        Vector3 position = player.position + Vector3.up * playerHeadOffset; //positions camera roughly at head level of capsule

        transform.position = position;
        transform.rotation = rotation;
    }
}
