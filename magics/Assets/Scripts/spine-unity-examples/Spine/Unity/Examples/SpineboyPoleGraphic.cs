using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyPoleGraphic : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SpineboyPoleGraphic _003C_003E4__this;

			private AnimationState _003Cstate_003E5__2;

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
			public _003CStart_003Ed__7(int _003C_003E1__state)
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

		public SkeletonGraphic skeletonGraphic;

		[Space(18f)]
		public AnimationReferenceAsset run;

		public AnimationReferenceAsset pole;

		public float startX;

		public float endX;

		private const float Speed = 18f;

		private const float RunTimeScale = 1.5f;

		[IteratorStateMachine(typeof(_003CStart_003Ed__7))]
		private IEnumerator Start()
		{
			return null;
		}

		private void SetXPosition(float x)
		{
		}
	}
}
