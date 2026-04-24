using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class EquipSystemExample : MonoBehaviour, IHasSkeletonDataAsset, ISpineComponent
	{
		[Serializable]
		public class EquipHook
		{
			public EquipType type;

			[SpineSlot(null, null, false, true, false)]
			public string slot;

			[SpineSkin(null, null, false, false, false, false)]
			public string templateSkin;

			[SpineAttachment(true, false, false, null, null, "templateSkin", true, false)]
			public string templateAttachment;
		}

		public enum EquipType
		{
			Gun = 0,
			Goggles = 1
		}

		public SkeletonDataAsset skeletonDataAsset;

		public Material sourceMaterial;

		public bool applyPMA;

		public List<EquipHook> equippables;

		public EquipsVisualsComponentExample target;

		public Dictionary<EquipAssetExample, Attachment> cachedAttachments;

		SkeletonDataAsset IHasSkeletonDataAsset.SkeletonDataAsset => null;

		public void Equip(EquipAssetExample asset)
		{
		}

		private Attachment GenerateAttachmentFromEquipAsset(EquipAssetExample asset, int slotIndex, string templateSkinName, string templateAttachmentName)
		{
			return null;
		}

		public void Done()
		{
		}
	}
}
