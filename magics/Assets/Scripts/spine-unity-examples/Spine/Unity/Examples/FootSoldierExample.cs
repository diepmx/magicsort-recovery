using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class FootSoldierExample : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CBlink_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FootSoldierExample _003C_003E4__this;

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
			public _003CBlink_003Ed__15(int _003C_003E1__state)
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

		[SpineAnimation("Idle", null, true, false, false)]
		public string idleAnimation;

		[SpineAnimation(null, null, true, false, false)]
		public string attackAnimation;

		[SpineAnimation(null, null, true, false, false)]
		public string moveAnimation;

		[SpineSlot(null, null, false, true, false)]
		public string eyesSlot;

		[SpineAttachment(true, false, false, "eyesSlot", null, null, true, false)]
		public string eyesOpenAttachment;

		[SpineAttachment(true, false, false, "eyesSlot", null, null, true, false)]
		public string blinkAttachment;

		[Range(0f, 0.2f)]
		public float blinkDuration;

		public KeyCode attackKey;

		public KeyCode rightKey;

		public KeyCode leftKey;

		public float moveSpeed;

		private SkeletonAnimation skeletonAnimation;

		private void Awake()
		{
		}

		private void Apply(SkeletonRenderer skeletonRenderer)
		{
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(_003CBlink_003Ed__15))]
		private IEnumerator Blink()
		{
			return null;
		}
	}
}
