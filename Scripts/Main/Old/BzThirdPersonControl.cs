using UnityEngine;

namespace BzKovSoft.RagdollTemplate.Scripts.Charachter
{
	[RequireComponent(typeof(IBzThirdPerson))]
	public sealed class BzThirdPersonControl : MonoBehaviour
	{
		private IBzThirdPerson _character;
		private IBzRagdoll _ragdoll;
		private bool _jumpPressed;
		private bool _crouch;

		public float SpeedRun = 20;

		public Transform Body;

		private void Start()
		{
			if (Camera.main == null)
				Debug.LogError("Error: no main camera found.");
			else

			_character = GetComponent<IBzThirdPerson>();
			_ragdoll = GetComponent<IBzRagdoll>();
		}

		void Update()
		{

			if (!_jumpPressed)
				_jumpPressed = Input.GetButtonDown("Jump");


			_crouch = Input.GetKey(KeyCode.LeftControl);
		}

		private void FixedUpdate()
		{
			float h = Input.GetAxis("Horizontal");
			float v = Input.GetAxis("Vertical");
			float run = 1;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				run = SpeedRun;
			}

			Vector3 move = Body.right * h + Body.forward * v;//v * camForward + h * _camTransform.right;
			if (move.magnitude > 1)
				move.Normalize();

			_character.Move(move * run, _crouch, _jumpPressed);
			_jumpPressed = false;

			if (_ragdoll != null && _ragdoll.IsRagdolled)
				_ragdoll.AddExtraMove(move * 100 * Time.deltaTime);
		}

	}
}