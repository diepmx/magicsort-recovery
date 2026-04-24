using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(CharacterController))]
	public class BasicPlatformerController : MonoBehaviour
	{
		public enum CharacterState
		{
			None = 0,
			Idle = 1,
			Walk = 2,
			Run = 3,
			Crouch = 4,
			Rise = 5,
			Fall = 6,
			Attack = 7
		}

		[Header("Components")]
		public CharacterController controller;

		[Header("Controls")]
		public string XAxis;

		public string YAxis;

		public string JumpButton;

		[Header("Moving")]
		public float walkSpeed;

		public float runSpeed;

		public float gravityScale;

		[Header("Jumping")]
		public float jumpSpeed;

		public float minimumJumpDuration;

		public float jumpInterruptFactor;

		public float forceCrouchVelocity;

		public float forceCrouchDuration;

		[Header("Animation")]
		public SkeletonAnimationHandleExample animationHandle;

		private Vector2 input;

		private Vector3 velocity;

		private float minimumJumpEndTime;

		private float forceCrouchEndTime;

		private bool wasGrounded;

		private CharacterState previousState;

		private CharacterState currentState;

		public event UnityAction OnJump
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event UnityAction OnLand
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event UnityAction OnHardLand
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Update()
		{
		}

		private void HandleStateChanged()
		{
		}
	}
}
