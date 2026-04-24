using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class Raptor : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CGunGrabRoutine_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Raptor _003C_003E4__this;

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
			public _003CGunGrabRoutine_003Ed__5(int _003C_003E1__state)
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

		public AnimationReferenceAsset walk;

		public AnimationReferenceAsset gungrab;

		public AnimationReferenceAsset gunkeep;

		private SkeletonAnimation skeletonAnimation;

		private void Start()
		{
		}

		[IteratorStateMachine(typeof(_003CGunGrabRoutine_003Ed__5))]
		private IEnumerator GunGrabRoutine()
		{
			return null;
		}
	}
}
