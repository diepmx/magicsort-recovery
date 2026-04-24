using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyBodyTilt : MonoBehaviour
	{
		[Header("Settings")]
		public SpineboyFootplanter planter;

		[SpineBone(null, null, true, false)]
		public string hip;

		[SpineBone(null, null, true, false)]
		public string head;

		public float hipTiltScale;

		public float headTiltScale;

		public float hipRotationMoveScale;

		[Header("Debug")]
		public float hipRotationTarget;

		public float hipRotationSmoothed;

		public float baseHeadRotation;

		private Bone hipBone;

		private Bone headBone;

		private void Start()
		{
		}

		private void UpdateLocal(ISkeletonAnimation animated)
		{
		}
	}
}
