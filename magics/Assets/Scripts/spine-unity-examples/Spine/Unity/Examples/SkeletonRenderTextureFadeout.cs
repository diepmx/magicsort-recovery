using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonRenderTextureBase))]
	public class SkeletonRenderTextureFadeout : MonoBehaviour
	{
		public delegate void FadeoutCallback(SkeletonRenderTextureFadeout skeleton);

		private SkeletonRenderTextureBase skeletonRenderTexture;

		public float fadeoutSeconds;

		protected float fadeoutSecondsRemaining;

		public event FadeoutCallback OnFadeoutComplete
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected void Awake()
		{
		}

		protected void OnEnable()
		{
		}

		protected void Update()
		{
		}
	}
}
