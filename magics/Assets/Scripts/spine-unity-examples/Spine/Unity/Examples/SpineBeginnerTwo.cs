using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineBeginnerTwo : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDoDemoRoutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SpineBeginnerTwo _003C_003E4__this;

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
			public _003CDoDemoRoutine_003Ed__11(int _003C_003E1__state)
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

		[SpineAnimation(null, null, true, false, false)]
		public string runAnimationName;

		[SpineAnimation(null, null, true, false, false)]
		public string idleAnimationName;

		[SpineAnimation(null, null, true, false, false)]
		public string walkAnimationName;

		[SpineAnimation(null, null, true, false, false)]
		public string shootAnimationName;

		[SpineAnimation(null, null, true, false, false)]
		[Header("Transitions")]
		public string idleTurnAnimationName;

		[SpineAnimation(null, null, true, false, false)]
		public string runToIdleAnimationName;

		public float runWalkDuration;

		private SkeletonAnimation skeletonAnimation;

		public AnimationState spineAnimationState;

		public Skeleton skeleton;

		private void Start()
		{
		}

		[IteratorStateMachine(typeof(_003CDoDemoRoutine_003Ed__11))]
		private IEnumerator DoDemoRoutine()
		{
			return null;
		}
	}
}
