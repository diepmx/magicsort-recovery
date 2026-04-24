using UnityEngine;

namespace Spine.Unity.Examples
{
	[ExecuteAlways]
	public class RenderCombinedMesh : MonoBehaviour
	{
		public SkeletonRenderer skeletonRenderer;

		public SkeletonRenderSeparator renderSeparator;

		public MeshRenderer[] referenceRenderers;

		private bool updateViaSkeletonCallback;

		private MeshFilter[] referenceMeshFilters;

		private MeshRenderer ownRenderer;

		private MeshFilter ownMeshFilter;

		protected DoubleBuffered<Mesh> doubleBufferedMesh;

		protected ExposedList<Vector3> positionBuffer;

		protected ExposedList<Color32> colorBuffer;

		protected ExposedList<Vector2> uvBuffer;

		protected ExposedList<int> indexBuffer;

		protected void GatherRenderers()
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void LateUpdate()
		{
		}

		private void UpdateOnCallback(SkeletonRenderer r)
		{
		}

		protected void EnsureBufferSizes(int combinedVertexCount, int combinedIndexCount)
		{
		}

		private void InitMesh()
		{
		}

		private void UpdateMesh()
		{
		}

		private void GetCombinedMeshInfo(ref int vertexCount, ref int indexCount)
		{
		}
	}
}
