using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity
{
	[Serializable]
	public class BlendModeMaterials
	{
		[Serializable]
		public class ReplacementMaterial
		{
			public string pageName;

			public Material material;
		}

		[Serializable]
		public class TemplateMaterials
		{
			public Material additiveTemplate;

			public Material multiplyTemplate;

			public Material screenTemplate;
		}

		public delegate bool CreateForRegionDelegate(ref List<ReplacementMaterial> replacementMaterials, ref bool anyReplacementMaterialsChanged, AtlasRegion originalRegion, Material materialTemplate, string materialSuffix, SkeletonDataAsset skeletonDataAsset);

		public const string MATERIAL_SUFFIX_MULTIPLY = "-Multiply";

		public const string MATERIAL_SUFFIX_SCREEN = "-Screen";

		public const string MATERIAL_SUFFIX_ADDITIVE = "-Additive";

		[HideInInspector]
		[SerializeField]
		protected bool requiresBlendModeMaterials;

		public bool applyAdditiveMaterial;

		public List<ReplacementMaterial> additiveMaterials;

		public List<ReplacementMaterial> multiplyMaterials;

		public List<ReplacementMaterial> screenMaterials;

		public bool RequiresBlendModeMaterials
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public BlendMode BlendModeForMaterial(Material material)
		{
			return default(BlendMode);
		}

		public bool UpdateBlendmodeMaterialsRequiredState(SkeletonData skeletonData)
		{
			return false;
		}

		public static bool CreateAndAssignMaterials(SkeletonDataAsset skeletonDataAsset, TemplateMaterials templateMaterials, ref bool anyReplacementMaterialsChanged)
		{
			return false;
		}

		public static bool CreateAndAssignMaterials(SkeletonDataAsset skeletonDataAsset, TemplateMaterials templateMaterials, ref bool anyReplacementMaterialsChanged, Action<SkeletonDataAsset> clearSkeletonDataAssetFunc, Action<SkeletonDataAsset> afterAssetModifiedFunc, CreateForRegionDelegate createForRegionFunc)
		{
			return false;
		}

		protected static bool CreateForRegion(ref List<ReplacementMaterial> replacementMaterials, ref bool anyReplacementMaterialsChanged, AtlasRegion originalRegion, Material materialTemplate, string materialSuffix, SkeletonDataAsset skeletonDataAsset)
		{
			return false;
		}

		protected static ReplacementMaterial CreateReplacementMaterial(AtlasRegion originalRegion, Material materialTemplate, string materialSuffix)
		{
			return null;
		}

		public void ApplyMaterials(SkeletonData skeletonData)
		{
		}

		protected AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, List<ReplacementMaterial> replacementMaterials)
		{
			return null;
		}
	}
}
