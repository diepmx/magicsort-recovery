using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MixAndMatchSkinsExample : MonoBehaviour
	{
		public enum ItemType
		{
			Cloth = 0,
			Pants = 1,
			Bag = 2,
			Hat = 3
		}

		[SpineSkin(null, null, false, false, false, false)]
		public string baseSkin;

		[SpineSkin(null, null, false, false, false, false)]
		public string eyelidsSkin;

		[SpineSkin(null, null, false, false, false, false)]
		public string[] hairSkins;

		public int activeHairIndex;

		[SpineSkin(null, null, false, false, false, false)]
		public string[] eyesSkins;

		public int activeEyesIndex;

		[SpineSkin(null, null, false, false, false, false)]
		public string[] noseSkins;

		public int activeNoseIndex;

		[SpineSkin(null, null, false, false, false, false)]
		public string clothesSkin;

		[SpineSkin(null, null, false, false, false, false)]
		public string pantsSkin;

		[SpineSkin(null, null, false, false, false, false)]
		public string bagSkin;

		[SpineSkin(null, null, false, false, false, false)]
		public string hatSkin;

		private SkeletonAnimation skeletonAnimation;

		private Skin characterSkin;

		public Material runtimeMaterial;

		public Texture2D runtimeAtlas;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void NextHairSkin()
		{
		}

		public void PrevHairSkin()
		{
		}

		public void NextEyesSkin()
		{
		}

		public void PrevEyesSkin()
		{
		}

		public void NextNoseSkin()
		{
		}

		public void PrevNoseSkin()
		{
		}

		public void Equip(string itemSkin, ItemType itemType)
		{
		}

		public void OptimizeSkin()
		{
		}

		private void UpdateCharacterSkin()
		{
		}

		private void AddEquipmentSkinsTo(Skin combinedSkin)
		{
		}

		private void UpdateCombinedSkin()
		{
		}
	}
}
