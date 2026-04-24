using UnityEngine;

namespace Spine.Unity.Examples
{
	public class JitterEffectExample : MonoBehaviour
	{
		[Range(0f, 0.8f)]
		public float jitterMagnitude;

		private SkeletonRenderer skeletonRenderer;

		private void OnEnable()
		{
		}

		private void ProcessVertices(MeshGeneratorBuffers buffers)
		{
		}

		private void OnDisable()
		{
		}
	}
}
