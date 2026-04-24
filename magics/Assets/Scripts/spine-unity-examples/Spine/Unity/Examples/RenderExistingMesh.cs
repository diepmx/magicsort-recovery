using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	[ExecuteAlways]
	public class RenderExistingMesh : MonoBehaviour
	{
		[Serializable]
		public struct MaterialReplacement
		{
			public Material originalMaterial;

			public Material replacementMaterial;
		}

		public MeshRenderer referenceRenderer;

		private bool updateViaSkeletonCallback;

		private MeshFilter referenceMeshFilter;

		private MeshRenderer ownRenderer;

		private MeshFilter ownMeshFilter;

		public MaterialReplacement[] replacementMaterials;

		private Dictionary<Material, Material> replacementMaterialDict;

		private Material[] sharedMaterials;

		private List<Material> parentMaterials;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private void UpdateOnCallback(SkeletonRenderer r)
		{
		}

		private void UpdateMaterials()
		{
		}

		private void InitializeDict()
		{
		}
	}
}
