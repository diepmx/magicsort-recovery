using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class RenderTextureFadeoutExample : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RenderTextureFadeoutExample _003C_003E4__this;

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
			public _003CStart_003Ed__5(int _003C_003E1__state)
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

		public SkeletonRenderTextureFadeout renderTextureFadeout;

		public SkeletonRenderTextureFadeout renderTextureFadeoutCanvas;

		public SkeletonRenderer normalSkeletonRenderer;

		private float fadeoutSeconds;

		private float fadeoutSecondsRemaining;

		[IteratorStateMachine(typeof(_003CStart_003Ed__5))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Update()
		{
		}

		private void UpdateBadFadeOutAlpha()
		{
		}

		private void StartFadeoutBad()
		{
		}

		private void StartFadeoutGood(SkeletonRenderTextureFadeout fadeoutComponent)
		{
		}

		private void DisableGameObject(SkeletonRenderTextureFadeout target)
		{
		}
	}
}
