using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;  

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private CharacterController _characterController;
    [SerializeField]
    private float _movementSpeed = 5f;
    [SerializeField]
    private float _jumpHeight = 2f;
    [SerializeField]
    private float _gravity = -9.81f;
    [SerializeField]
    private float _heatIncreaseRate = 1f; 
    [SerializeField]
    private float _dashTime = 1.5f;
    [SerializeField]
    private float _dashRange = 3f;
    [SerializeField]
    private float _attackDuration = 0.5f;
    public float HeatScore = 0f;


    private Vector2 _input;
    private Vector3 _velocity;
    private GameObject _coal;
    private bool _isAttacking = false;
    private Collider _attackCollider;
    private Collider _hitBox;


    private void Awake()    
    {
        //_movementInput.action.Enable();
        _coal = transform.GetChild(0).gameObject; 
        _coal.SetActive(false); 
        _attackCollider = GetComponent<SphereCollider>();
        _attackCollider.enabled = false; 

        _hitBox = GetComponent<CapsuleCollider>();
    }
    private void Update()
    {
        if(_coal.activeSelf)
        {
            HeatScore += Time.deltaTime * _heatIncreaseRate; 
            Debug.Log($"Heat Score: {HeatScore}");
        }
    }

    private void FixedUpdate()
    {
        if (_isAttacking) return;
        Vector3 move = new Vector3(_input.x, 0, _input.y) * _movementSpeed;
        _characterController.Move( move * Time.fixedDeltaTime);

        _velocity.y += _gravity * Time.fixedDeltaTime;
        _characterController.Move(_velocity * Time.fixedDeltaTime);

        //Rotation
        if(move.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        }

        if(HeatScore >= 100f)
        {
            Death();
        }
    }
   
    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.performed && _characterController.isGrounded && !_isAttacking)
        {
            _velocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        if(_isAttacking) return; 
        _input = context.ReadValue<Vector2>();
    }
    public void OnTestingHeat(InputAction.CallbackContext context)
    {
        _coal.SetActive(true); 
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if ( !_isAttacking)
        {

            StartCoroutine(Attacking());
        }
    }
    private IEnumerator Attacking()
    {
        // Implement attack logic here (e.g., enable hitbox, play animation)
        _isAttacking = true;
        _attackCollider.enabled = true;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + transform.forward * _dashRange;
        float elapsedTime = 0f;
        while (elapsedTime < _dashTime)
        {
            _characterController.Move(transform.forward * (_dashRange / _dashTime) * Time.deltaTime);
            elapsedTime += Time.deltaTime;
            yield return null; 
        }

        // Disable hitbox or reset state after attack
        _attackCollider.enabled = false;
        _isAttacking = false;

        
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("TestDummy") && other != _attackCollider && other != _hitBox)
        {
            other.GetComponent<TestDummyController>().GotHit();
            _coal.SetActive(false);
        }
    }
    private void Death()
    {
        Debug.Log("Player has died!");
    }
}

