using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[SelectionBase]
	public class SpineboyBeginnerModel : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CJumpRoutine_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SpineboyBeginnerModel _003C_003E4__this;

			private Vector3 _003Cpos_003E5__2;

			private float _003Ct_003E5__3;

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
			public _003CJumpRoutine_003Ed__19(int _003C_003E1__state)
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

		[Header("Current State")]
		public SpineBeginnerBodyState state;

		public bool facingLeft;

		[Range(-1f, 1f)]
		public float currentSpeed;

		[Header("Balance")]
		public float shootInterval;

		private float lastShootTime;

		public event Action ShootEvent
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

		public event Action StartAimEvent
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

		public event Action StopAimEvent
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

		public void TryJump()
		{
		}

		public void TryShoot()
		{
		}

		public void StartAim()
		{
		}

		public void StopAim()
		{
		}

		public void TryMove(float speed)
		{
		}

		[IteratorStateMachine(typeof(_003CJumpRoutine_003Ed__19))]
		private IEnumerator JumpRoutine()
		{
			return null;
		}
	}
}
