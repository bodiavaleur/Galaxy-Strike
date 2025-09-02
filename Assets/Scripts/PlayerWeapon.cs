using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] _lasers;
    [SerializeField] RectTransform _crosshair;
    [SerializeField] Transform _targetPoint;

    bool _isFiring = false;
    float _targetVectorDistance = 250f;

    void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        HandleFire();
        MoveCrosshair();
        MoveTargetPoint();
        AimLasers();
    }

    void OnFire(InputValue inputValue)
    {
        _isFiring = inputValue.isPressed;
    }

    void HandleFire()
    {
        foreach (GameObject laser in _lasers)
        {
            ParticleSystem.EmissionModule emissionModule = laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = _isFiring;
        }
    }

    void MoveCrosshair()
    {
        _crosshair.transform.position = Input.mousePosition;
    }

    private void MoveTargetPoint()
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, _targetVectorDistance);
        _targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimLasers()
    {
        foreach (GameObject laser in _lasers)
        {
            Vector3 fireDirection = _targetPoint.position - this.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
    }
}
