using UnityEngine;

namespace Spine.Unity.Examples
{
	public class BoneLocalOverride : MonoBehaviour
	{
		[SpineBone(null, null, true, false)]
		public string boneName;

		[Range(0f, 1f)]
		[Space]
		public float alpha;

		[Space]
		public bool overridePosition;

		public Vector2 localPosition;

		[Space]
		public bool overrideRotation;

		[Range(0f, 360f)]
		public float rotation;

		private ISkeletonAnimation spineComponent;

		private Bone bone;

		private void Awake()
		{
		}

		private void OverrideLocal(ISkeletonAnimation animated)
		{
		}
	}
}
