using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class RuntimeLoadFromExportsExample : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RuntimeLoadFromExportsExample _003C_003E4__this;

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
			public _003CStart_003Ed__17(int _003C_003E1__state)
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

		public TextAsset skeletonJson;

		public TextAsset atlasText;

		public Texture2D[] textures;

		public Material materialPropertySource;

		public float delay;

		public string skinName;

		public string animationName;

		private SpineAtlasAsset runtimeAtlasAsset;

		private SkeletonDataAsset runtimeSkeletonDataAsset;

		private SkeletonAnimation runtimeSkeletonAnimation;

		private SkeletonGraphic runtimeSkeletonGraphic;

		public bool blendModeMaterials;

		public bool applyAdditiveMaterial;

		public BlendModeMaterials.TemplateMaterials blendModeTemplateMaterials;

		public BlendModeMaterials.TemplateMaterials graphicBlendModeMaterials;

		public Material skeletonGraphicMaterial;

		private void CreateRuntimeAssetsAndGameObject()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__17))]
		private IEnumerator Start()
		{
			return null;
		}

		private void InstantiateSkeletonAnimation()
		{
		}

		private void InstantiateSkeletonGraphic()
		{
		}
	}
}
