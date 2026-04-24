using UnityEngine;

namespace Spine.Unity
{
	[ExecuteAlways]
	[AddComponentMenu("Spine/Point Follower")]
	[HelpURL("http://esotericsoftware.com/spine-unity#PointFollower")]
	public class PointFollower : MonoBehaviour, IHasSkeletonRenderer, ISpineComponent, IHasSkeletonComponent
	{
		public SkeletonRenderer skeletonRenderer;

		[SpineSlot(null, "skeletonRenderer", false, true, false)]
		public string slotName;

		[SpineAttachment(true, false, false, "slotName", "skeletonRenderer", null, true, true)]
		public string pointAttachmentName;

		public bool followRotation;

		public bool followSkeletonFlip;

		public bool followSkeletonZPosition;

		private Transform skeletonTransform;

		private bool skeletonTransformIsParent;

		private PointAttachment point;

		private Bone bone;

		private bool valid;

		public SkeletonRenderer SkeletonRenderer => null;

		public ISkeletonComponent SkeletonComponent => null;

		public bool IsValid => false;

		public void Initialize()
		{
		}

		private void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer)
		{
		}

		private void UpdateReferences()
		{
		}

		private void OnDestroy()
		{
		}

		public void LateUpdate()
		{
		}
	}
}
