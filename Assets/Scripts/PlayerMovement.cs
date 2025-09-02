using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float _speed = 50f;
    [SerializeField] float _horizontalClampRange = 10f;
    [SerializeField] float _verticalClampRange = 10f;
    [SerializeField] float _rotationFactor = 20f;
    [SerializeField] float _rotationSpeed = 10f;

    Vector2 _movementVector;

    void Update()
    {
        HandleMovement();
        HandleRotation();
    }


    void OnMove(InputValue inputValue)
    {
        _movementVector = inputValue.Get<Vector2>();
    }

    void HandleMovement()
    {
        float xOffset = _movementVector.x * _speed * Time.deltaTime;
        float yOffset = _movementVector.y * _speed * Time.deltaTime;

        float rawXPos = transform.localPosition.x + xOffset;
        float rawYPos = transform.localPosition.y + yOffset;

        float clampedXOffset = Mathf.Clamp(rawXPos, -_horizontalClampRange, _horizontalClampRange);
        float clampedYOffset = Mathf.Clamp(rawYPos, -_verticalClampRange, _verticalClampRange);

        transform.localPosition = new Vector3(clampedXOffset, clampedYOffset, 0f);
    }

    void HandleRotation()
    {
        Quaternion targetRotation = Quaternion.Euler(-_rotationFactor * _movementVector.y, 0f, -_rotationFactor * _movementVector.x);

        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}
