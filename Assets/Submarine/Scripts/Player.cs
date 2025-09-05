using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
	//public Canvas canvas;
	public float speed = 7f;
	private Vector2 movement;
	private PlayerInput playerInput;

	public float life = 100f;
	public Image lifeBar;

	private void Start()
	{
		playerInput = GetComponent<PlayerInput>();
	}

	private void Move(InputAction.CallbackContext context)
	{
		movement = context.ReadValue<Vector2>();
	}

	private void FixedUpdate()
	{
		var speedDeltaTime = speed * Time.deltaTime;
		transform.Translate(0, movement.y * speedDeltaTime, 0);
		transform.Rotate(0, 0, -movement.x * speedDeltaTime * speed);

		lifeBar.fillAmount = life / 100f;
	}

	/*public void Atk(InputAction.CallbackContext context)
	{
		Vector2 vec = context.ReadValue<Vector2>();
		Debug.Log(vec);
		transform.Translate(vec.x, 0, vec.y);
	}*/

	private void OnEnable()
	{
		if (playerInput) playerInput.onActionTriggered += Move;
	}

	private void OnDisable()
	{
		if (playerInput) playerInput.onActionTriggered -= Move;
	}

	private void OnTriggerEnter(Collider other)
	{
		if(other.name == "Respawn")
		{
			//canvas.GetComponent<Canvas>().enabled = true;
			SceneManager.LoadScene("1");
		}
	}

	private void OnCollisionStay(Collision other)
	{
		if (other.gameObject.CompareTag("Finish") && life > 0)
		{
			life -= 1;
		}

		if (other.gameObject.CompareTag("Finish") && life <= 0)
		{
			SceneManager.LoadScene("1");
		}

		/*if (other.gameObject.CompareTag("life") && life < 100)
		{
			life += 1;
		}*/
	}
}
