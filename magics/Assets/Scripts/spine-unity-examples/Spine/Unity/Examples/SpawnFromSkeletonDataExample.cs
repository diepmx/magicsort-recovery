using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpawnFromSkeletonDataExample : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SpawnFromSkeletonDataExample _003C_003E4__this;

			private Animation _003CspineAnimation_003E5__2;

			private int _003Ci_003E5__3;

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
			public _003CStart_003Ed__3(int _003C_003E1__state)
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

		public SkeletonDataAsset skeletonDataAsset;

		[Range(0f, 100f)]
		public int count;

		[SpineAnimation(null, "skeletonDataAsset", true, false, false)]
		public string startingAnimation;

		[IteratorStateMachine(typeof(_003CStart_003Ed__3))]
		private IEnumerator Start()
		{
			return null;
		}

		private void DoExtraStuff(SkeletonAnimation sa, Animation spineAnimation)
		{
		}
	}
}
