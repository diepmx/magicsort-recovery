using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HS_ParticleEndSound : MonoBehaviour
{
	[Serializable]
	public class Pool
	{
		public string tag;

		public GameObject prefab;

		public int size;
	}

	[CompilerGenerated]
	private sealed class _003CLateCall_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HS_ParticleEndSound _003C_003E4__this;

		public GameObject soundInstance;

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
		public _003CLateCall_003Ed__19(int _003C_003E1__state)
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

	public float poolReturnTimer;

	public float explosionMinVolume;

	public float explosionMaxVolume;

	public float explosionPitchMin;

	public float explosionPitchMax;

	public float shootMinVolume;

	public float shootMaxVolume;

	public float shootPitchMin;

	public float shootPitchMax;

	public AudioClip[] audioExplosion;

	public AudioClip[] audioShot;

	public static HS_ParticleEndSound SharedInstance;

	public List<Pool> pools;

	public Dictionary<string, Queue<GameObject>> poolDictionary;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public GameObject SpawnFromPool(string tag, Vector3 position)
	{
		return null;
	}

	public void LateUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CLateCall_003Ed__19))]
	private IEnumerator LateCall(GameObject soundInstance)
	{
		return null;
	}
}
