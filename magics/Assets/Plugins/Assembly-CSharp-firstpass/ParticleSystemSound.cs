using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ParticleSystemSound : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCrackle_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public ParticleSystemSound _003C_003E4__this;

		public Vector3 pos;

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
		public _003CCrackle_003Ed__18(int _003C_003E1__state)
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

	public AudioClip[] _shootSound;

	public float _shootPitchMax;

	public float _shootPitchMin;

	public float _shootVolumeMax;

	public float _shootVolumeMin;

	public AudioClip[] _explosionSound;

	public float _explosionPitchMax;

	public float _explosionPitchMin;

	public float _explosionVolumeMax;

	public float _explosionVolumeMin;

	public AudioClip[] _crackleSound;

	public float _crackleDelay;

	public int _crackleMultiplier;

	public float _cracklePitchMax;

	public float _cracklePitchMin;

	public float _crackleVolumeMax;

	public float _crackleVolumeMin;

	public void LateUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CCrackle_003Ed__18))]
	public IEnumerator Crackle(Vector3 pos, float delay)
	{
		return null;
	}
}
