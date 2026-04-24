using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[ExecuteAlways]
	public class RenderExistingMeshGraphic : MonoBehaviour
	{
		public SkeletonGraphic referenceSkeletonGraphic;

		public Material replacementMaterial;

		public RenderExistingMesh.MaterialReplacement[] replacementMaterials;

		private SkeletonSubmeshGraphic ownGraphic;

		public List<SkeletonSubmeshGraphic> ownSubmeshGraphics;

		private void Awake()
		{
		}

		protected void OnDisable()
		{
		}

		protected void OnEnable()
		{
		}

		private void SetupSubmeshGraphic()
		{
		}

		protected void EnsureCanvasRendererCount(int targetCount)
		{
		}

		protected void UpdateCanvasRenderers()
		{
		}

		protected void DisableCanvasRenderers()
		{
		}

		protected Material GetReplacementMaterialFor(Material originalMaterial)
		{
			return null;
		}

		private void UpdateOnCallback(SkeletonGraphic g)
		{
		}

		private void UpdateMesh()
		{
		}
	}
}
