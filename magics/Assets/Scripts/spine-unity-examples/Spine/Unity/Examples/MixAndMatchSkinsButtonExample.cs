using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MixAndMatchSkinsButtonExample : MonoBehaviour
	{
		public SkeletonDataAsset skeletonDataAsset;

		public MixAndMatchSkinsExample skinsSystem;

		[SpineSkin(null, "skeletonDataAsset", false, false, false, false)]
		public string itemSkin;

		public MixAndMatchSkinsExample.ItemType itemType;

		private void Start()
		{
		}
	}
}
