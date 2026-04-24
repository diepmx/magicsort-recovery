using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonRenderer))]
	public class SkeletonRenderTexture : SkeletonRenderTextureBase
	{
		protected SkeletonRenderer skeletonRenderer;

		protected MeshRenderer meshRenderer;

		protected MeshFilter meshFilter;

		protected MeshRenderer quadMeshRenderer;

		protected MeshFilter quadMeshFilter;

		private MaterialPropertyBlock propertyBlock;

		private readonly List<Material> materials;

		protected override void Awake()
		{
		}

		private void CreateQuadChild()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void RenderOntoQuad(SkeletonRenderer skeletonRenderer)
		{
		}

		protected void PrepareForMesh()
		{
		}

		protected void PrepareCommandBuffer(Camera targetCamera, Vector3 screenSpaceMin, Vector3 screenSpaceMax)
		{
		}

		protected void RenderToRenderTexture()
		{
		}

		protected override void AssignMeshAtRenderer()
		{
		}

		protected void AssignNullMeshAtQuad()
		{
		}
	}
}
