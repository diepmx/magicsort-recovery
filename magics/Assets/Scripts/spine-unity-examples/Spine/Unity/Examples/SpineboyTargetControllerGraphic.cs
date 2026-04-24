using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyTargetControllerGraphic : MonoBehaviour
	{
		public SkeletonGraphic skeletonGraphic;

		[SpineBone(null, "skeletonGraphic", true, false)]
		public string boneName;

		public Camera cam;

		public Canvas canvas;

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
