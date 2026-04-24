using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HurtFlashEffect : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFlashRoutine_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HurtFlashEffect _003C_003E4__this;

		private int _003CfillPhase_003E5__2;

		private int _003CfillColor_003E5__3;

		private WaitForSeconds _003Cwait_003E5__4;

		private int _003Ci_003E5__5;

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
		public _003CFlashRoutine_003Ed__9(int _003C_003E1__state)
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

	private const int DefaultFlashCount = 3;

	public int flashCount;

	public Color flashColor;

	[Range(1f / 120f, 1f / 15f)]
	public float interval;

	public string fillPhaseProperty;

	public string fillColorProperty;

	private MaterialPropertyBlock mpb;

	private MeshRenderer meshRenderer;

	public void Flash()
	{
	}

	[IteratorStateMachine(typeof(_003CFlashRoutine_003Ed__9))]
	private IEnumerator FlashRoutine()
	{
		return null;
	}
}
