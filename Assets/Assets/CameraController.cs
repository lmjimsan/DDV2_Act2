using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour{

	[SerializeField] float movementSpeed = .5f;
	[SerializeField] float mouseSensitivity = 5f;

	[SerializeField] InputActionReference move;
	[SerializeField] InputActionReference rotate;
	[SerializeField] InputActionReference upDown;


	float moveUpDown;
	Vector2 moveInput;
	Vector2 lookInput;

	float xRotation = 0f;
	float yRotation = 0f;

	private void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}
	
	private void OnEnable()
	{
		move.action.Enable();
		rotate.action.Enable();
		upDown.action.Enable();

		move.action.performed += OnMove;
		rotate.action.performed += OnRotate;
		upDown.action.performed += OnUpDown;

		
		move.action.canceled += OnMove;
		rotate.action.canceled += OnRotate;
		upDown.action.canceled += OnUpDown;
	}

	private void OnUpDown(InputAction.CallbackContext context)
	{
		moveUpDown = context.ReadValue<float>();
	}

	private void OnMove(InputAction.CallbackContext context)
	{
		moveInput = context.ReadValue<Vector2>();
	}

	private void OnRotate(InputAction.CallbackContext context)
	{
		lookInput = context.ReadValue<Vector2>();
	}
	
	private void OnDisable()
	{
		move.action.performed -= OnMove;
		move.action.canceled -= OnMove;

		rotate.action.performed -= OnRotate;
		rotate.action.canceled -= OnRotate;

		move.action.Disable();
		rotate.action.Disable();
	}

	private void FixedUpdate()
	{
		Vector3 moveDir = new Vector3(moveInput.x*2, moveUpDown, moveInput.y*2);
		transform.Translate(moveDir * movementSpeed * Time.deltaTime);

		float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
		float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

		xRotation -= mouseY;
		yRotation += mouseX;
		
		xRotation = Mathf.Clamp(xRotation, -90f, 90f);

		transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
		
	}
	
}