using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class DummyMecanimControllerExample : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFakeJump_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DummyMecanimControllerExample _003C_003E4__this;

			private float _003CdurationLeft_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFakeJump_003Ed__12(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public Animator logicAnimator;

		public SkeletonAnimationHandleExample animationHandle;

		[Header("Controls")]
		public KeyCode walkButton;

		public KeyCode jumpButton;

		[Header("Animator Properties")]
		public string horizontalSpeedProperty;

		public string verticalSpeedProperty;

		public string groundedProperty;

		[Header("Fake Physics")]
		public float jumpDuration;

		public Vector2 speed;

		public bool isGrounded;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(_003CFakeJump_003Ed__12))]
		private IEnumerator FakeJump()
		{
			return null;
		}
	}
}
