using UnityEngine;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonRenderer))]
	[ExecuteInEditMode]
	public class SpineGauge : MonoBehaviour
	{
		[Range(0f, 1f)]
		public float fillPercent;

		public AnimationReferenceAsset fillAnimation;

		private SkeletonRenderer skeletonRenderer;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void SetGaugePercent(float percent)
		{
		}
	}
}
