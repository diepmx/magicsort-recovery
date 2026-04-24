using UnityEngine;

namespace Spine.Unity.Examples
{
	public class EquipsVisualsComponentExample : MonoBehaviour
	{
		public SkeletonAnimation skeletonAnimation;

		[SpineSkin(null, null, false, false, false, false)]
		public string templateSkinName;

		private Skin equipsSkin;

		private Skin collectedSkin;

		public Material runtimeMaterial;

		public Texture2D runtimeAtlas;

		private void Start()
		{
		}

		public void Equip(int slotIndex, string attachmentName, Attachment attachment)
		{
		}

		public void OptimizeSkin()
		{
		}

		private void RefreshSkeletonAttachments()
		{
		}
	}
}
