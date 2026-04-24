using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class AtlasRegionAttacher : MonoBehaviour
	{
		[Serializable]
		public class SlotRegionPair
		{
			[SpineSlot(null, null, false, true, false)]
			public string slot;

			[SpineAtlasRegion(null)]
			public string region;
		}

		[SerializeField]
		protected SpineAtlasAsset atlasAsset;

		[SerializeField]
		protected bool inheritProperties;

		[SerializeField]
		protected List<SlotRegionPair> attachments;

		private Atlas atlas;

		private void Awake()
		{
		}

		private void Apply(SkeletonRenderer skeletonRenderer)
		{
		}
	}
}
