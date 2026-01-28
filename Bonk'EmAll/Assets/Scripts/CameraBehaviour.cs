using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    private Animator _animator;
    void Start()
    {
        _animator = GetComponent<Animator>();
        PlayerController.onDeath += CameraZero;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CameraZero()
    {
        _animator.SetTrigger("OnDeath");
    }
    private void OnDestroy()
    {
        PlayerController.onDeath -= CameraZero;
    }
}
