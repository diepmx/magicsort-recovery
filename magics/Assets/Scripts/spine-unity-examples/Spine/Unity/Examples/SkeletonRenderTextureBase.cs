using UnityEngine;
using UnityEngine.Rendering;

namespace Spine.Unity.Examples
{
	public abstract class SkeletonRenderTextureBase : MonoBehaviour
	{
		public Color color;

		public int maxRenderTextureSize;

		public GameObject quad;

		public Material quadMaterial;

		protected Mesh quadMesh;

		public RenderTexture renderTexture;

		public Camera targetCamera;

		[Tooltip("Shader passes to render to the RenderTexture. E.g. set the first element to -1 to render all shader passes, or set it to 0 to only render the first shader pass, which may be required when using URP or shadow-casting shaders.")]
		public int[] shaderPasses;

		protected CommandBuffer commandBuffer;

		protected Vector2Int screenSize;

		protected Vector2Int usedRenderTextureSize;

		protected Vector2Int allocatedRenderTextureSize;

		protected Vector2 downScaleFactor;

		protected Vector3 worldCornerNoDistortion0;

		protected Vector3 worldCornerNoDistortion1;

		protected Vector3 worldCornerNoDistortion2;

		protected Vector3 worldCornerNoDistortion3;

		protected Vector2 uvCorner0;

		protected Vector2 uvCorner1;

		protected Vector2 uvCorner2;

		protected Vector2 uvCorner3;

		protected virtual void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		protected void PrepareTextureMapping(out Vector3 screenSpaceMin, out Vector3 screenSpaceMax, Vector3 screenCorner0, Vector3 screenCorner1, Vector3 screenCorner2, Vector3 screenCorner3)
		{
			screenSpaceMin = default(Vector3);
			screenSpaceMax = default(Vector3);
		}

		protected void PrepareRenderTexture()
		{
		}

		protected Matrix4x4 CalculateProjectionMatrix(Camera targetCamera, Vector3 screenSpaceMin, Vector3 screenSpaceMax, Vector2 fullSizePixels)
		{
			return default(Matrix4x4);
		}

		protected Matrix4x4 CalculateOrthoMatrix(Camera targetCamera, Vector3 screenSpaceMin, Vector3 screenSpaceMax, Vector2 fullSizePixels)
		{
			return default(Matrix4x4);
		}

		protected Matrix4x4 CalculatePerspectiveMatrix(Camera targetCamera, Vector3 screenSpaceMin, Vector3 screenSpaceMax, Vector2 fullSizePixels)
		{
			return default(Matrix4x4);
		}

		protected void AssignAtQuad()
		{
		}

		protected abstract void AssignMeshAtRenderer();
	}
}
