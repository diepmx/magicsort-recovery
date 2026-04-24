using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MaterialReplacementExample : MonoBehaviour
	{
		public Material originalMaterial;

		public Material replacementMaterial;

		public bool replacementEnabled;

		public SkeletonAnimation skeletonAnimation;

		[Space]
		public string phasePropertyName;

		[Range(0f, 1f)]
		public float phase;

		private bool previousEnabled;

		private MaterialPropertyBlock mpb;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void SetReplacementEnabled(bool active)
		{
		}
	}
}
