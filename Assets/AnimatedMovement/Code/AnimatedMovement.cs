
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatedMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float acceleration; 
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
        desiredMovement = context.ReadValue<Vector2>();
        
    }

    private void FixedUpdate()
    {
        body.AddForce (desiredMovement * acceleration * body.mass);
    }
}
