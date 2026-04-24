using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonGraphic))]
	public class SkeletonGraphicRenderTexture : SkeletonRenderTextureBase
	{
		[Serializable]
		public struct TextureMaterialPair
		{
			public Texture texture;

			public Material material;

			public TextureMaterialPair(Texture texture, Material material)
			{
				this.texture = null;
				this.material = null;
			}
		}

		public RectTransform customRenderRect;

		protected SkeletonGraphic skeletonGraphic;

		public List<TextureMaterialPair> meshRendererMaterialForTexture;

		protected CanvasRenderer quadCanvasRenderer;

		protected SkeletonSubmeshGraphic quadMaskableGraphic;

		protected readonly Vector3[] worldCorners;

		public void ResetMeshRendererMaterials()
		{
		}

		protected override void Awake()
		{
		}

		private void CreateQuadChild()
		{
		}

		private void Reset()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void PrepareQuad(SkeletonRendererInstruction instruction)
		{
		}

		private void RenderOntoQuad(SkeletonGraphic skeletonRenderer)
		{
		}

		private void OnRebuild(ISkeletonAnimation skeletonGraphic)
		{
		}

		protected void PrepareForMesh()
		{
		}

		protected Material MeshRendererMaterialForTexture(Texture texture)
		{
			return null;
		}

		protected void RenderSingleMeshToRenderTexture(Mesh mesh, Material graphicMaterial, Texture texture)
		{
		}

		protected void RenderMultipleMeshesToRenderTexture(int meshCount, Mesh[] meshes, Material[] graphicMaterials, Texture[] textures)
		{
		}

		protected void SetupQuad()
		{
		}

		protected void PrepareCommandBuffer(Camera targetCamera, Vector3 screenSpaceMin, Vector3 screenSpaceMax)
		{
		}

		protected override void AssignMeshAtRenderer()
		{
		}
	}
}
