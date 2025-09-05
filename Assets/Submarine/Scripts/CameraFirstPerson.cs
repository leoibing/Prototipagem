using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFirstPerson: MonoBehaviour
{
	public Transform cam = null;
	public float mouseSensibility = 1f;
	public bool lockCursor = true;

	private float cameraPitch = 0f;

	private void Start()
	{
		if(lockCursor)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
	}

	private void Update()
	{
		UpdateMouseLook();
	}

	private void UpdateMouseLook()
	{
		//float mx = Mouse.current.delta.x.ReadValue();
		//float my = Mouse.current.delta.y.ReadValue();
		Vector2 mouseDelta = new(0, 0);

		cameraPitch -= mouseDelta.y * mouseSensibility;
		cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);

		cam.localEulerAngles = Vector3.right * cameraPitch;

		transform.Rotate(mouseDelta.x * mouseSensibility * Vector3.up);
	}
}
