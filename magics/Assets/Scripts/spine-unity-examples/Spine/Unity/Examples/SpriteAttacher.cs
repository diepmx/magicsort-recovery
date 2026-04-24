using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpriteAttacher : MonoBehaviour
	{
		public const string DefaultPMAShader = "Spine/Skeleton";

		public const string DefaultStraightAlphaShader = "Sprites/Default";

		public bool attachOnStart;

		public bool overrideAnimation;

		public Sprite sprite;

		[SpineSlot(null, null, false, true, false)]
		public string slot;

		private RegionAttachment attachment;

		private Slot spineSlot;

		private bool applyPMA;

		private static Dictionary<Texture, AtlasPage> atlasPageCache;

		private static AtlasPage GetPageFor(Texture texture, Shader shader)
		{
			return null;
		}

		private void Start()
		{
		}

		private void AnimationOverrideSpriteAttach(ISkeletonAnimation animated)
		{
		}

		public void Initialize(bool overwrite = true)
		{
		}

		private void OnDestroy()
		{
		}

		public void Attach()
		{
		}
	}
}
