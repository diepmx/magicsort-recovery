using UnityEngine;

namespace Spine.Unity.Examples
{
	public class RootMotionDeltaCompensation : MonoBehaviour
	{
		[SerializeField]
		protected SkeletonRootMotionBase rootMotion;

		public Transform targetPosition;

		public int trackIndex;

		public bool adjustX;

		public bool adjustY;

		public float minScaleX;

		public float minScaleY;

		public float maxScaleX;

		public float maxScaleY;

		public bool allowXTranslation;

		public bool allowYTranslation;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void AdjustDelta()
		{
		}
	}
}
