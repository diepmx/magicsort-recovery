using UnityEngine;

namespace Spine.Unity.Examples
{
	public class Goblins : MonoBehaviour
	{
		private SkeletonAnimation skeletonAnimation;

		private Bone headBone;

		private bool girlSkin;

		[Range(-360f, 360f)]
		public float extraRotation;

		public void Start()
		{
		}

		public void UpdateLocal(ISkeletonAnimation skeletonRenderer)
		{
		}

		public void OnMouseDown()
		{
		}
	}
}
