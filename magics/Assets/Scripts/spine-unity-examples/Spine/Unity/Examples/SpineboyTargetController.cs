using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyTargetController : MonoBehaviour
	{
		public SkeletonAnimation skeletonAnimation;

		[SpineBone(null, "skeletonAnimation", true, false)]
		public string boneName;

		public Camera cam;

		private Bone bone;

		private void OnValidate()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
