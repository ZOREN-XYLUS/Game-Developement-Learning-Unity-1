using System;
using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraMovement : MonoBehaviour
{
    [SerializeField] private CinemachineCamera camera;
    [SerializeField] private float CameraSensitivity = 0.2f;
    [SerializeField] private float LookMaxAngle = 90;
    [SerializeField] private float LookMinAngle = -90;
    [SerializeField] private Transform HeadBone;
    [SerializeField] private Transform Aim;
    private float LookAngle;
    
    private void Awake()
    {
        
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(),Mouse.current.delta.y.ReadValue());
        HandleLooking(mouseDelta);

    }
    private void HandleLooking(Vector2 mouseDelta)
    {
        LookMinAngle = LookMinAngle * LookMinAngle;
        LookMinAngle = Mathf.Sqrt(LookMinAngle);
        LookAngle += -mouseDelta.y * CameraSensitivity;
        LookAngle = Mathf.Clamp(LookAngle,-LookMinAngle,LookMaxAngle);
        camera.transform.localRotation = Quaternion.Euler(LookAngle,0,0);;
        transform.rotation *= Quaternion.Euler(0,mouseDelta.x * CameraSensitivity, 0);
        HeadBone.localRotation = Quaternion.Euler(-LookAngle,0,0);
        
    }

    public Quaternion GetCharacterLookingForward()
    {
        return camera.transform.localRotation;
    }

}
