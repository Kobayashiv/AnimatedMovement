
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatedMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float acceleration = 5;
    [SerializeField] private float speed = 5;
    private Vector2 desiredMovement;

    private void OnEnable()
    {
        move.action.performed += Move;
        move.action.canceled += Move;
    }

    private void OnDisable()
    {
        move.action.performed -= Move;
        move.action.canceled -= Move;
    }

    private void Move(InputAction.CallbackContext context)
    {
        desiredMovement = context.ReadValue<Vector2>() *speed;
        
    }

    private void FixedUpdate()
    {
        Vector2 difference = desiredMovement - body.linearVelocity;
        body.AddForce(difference * acceleration * body.mass);
    }
}
