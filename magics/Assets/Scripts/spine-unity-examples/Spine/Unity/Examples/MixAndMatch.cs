using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MixAndMatch : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MixAndMatch _003C_003E4__this;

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
			public _003CStart_003Ed__14(int _003C_003E1__state)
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

		[SpineSkin(null, null, false, false, false, false)]
		public string templateAttachmentsSkin;

		public Material sourceMaterial;

		[Header("Visor")]
		public Sprite visorSprite;

		[SpineSlot(null, null, false, true, false)]
		public string visorSlot;

		[SpineAttachment(true, false, false, "visorSlot", null, "baseSkinName", true, false)]
		public string visorKey;

		[Header("Gun")]
		public Sprite gunSprite;

		[SpineSlot(null, null, false, true, false)]
		public string gunSlot;

		[SpineAttachment(true, false, false, "gunSlot", null, "baseSkinName", true, false)]
		public string gunKey;

		[Header("Runtime Repack")]
		public bool repack;

		public BoundingBoxFollower bbFollower;

		[Header("Do not assign")]
		public Texture2D runtimeAtlas;

		public Material runtimeMaterial;

		private Skin customSkin;

		private void OnValidate()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__14))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Apply()
		{
		}
	}
}
