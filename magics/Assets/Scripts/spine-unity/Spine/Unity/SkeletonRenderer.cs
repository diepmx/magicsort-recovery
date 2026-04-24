using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Spine.Unity
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonRenderer-Component")]
	[RequireComponent(typeof(MeshRenderer))]
	public class SkeletonRenderer : MonoBehaviour, ISkeletonComponent, ISpineComponent, IHasSkeletonDataAsset
	{
		[Serializable]
		public class SpriteMaskInteractionMaterials
		{
			public Material[] materialsMaskDisabled;

			public Material[] materialsInsideMask;

			public Material[] materialsOutsideMask;

			public bool AnyMaterialCreated => false;
		}

		public delegate void InstructionDelegate(SkeletonRendererInstruction instruction);

		public delegate void SkeletonRendererDelegate(SkeletonRenderer skeletonRenderer);

		public SkeletonDataAsset skeletonDataAsset;

		[SpineSkin(null, null, false, false, true, false)]
		public string initialSkinName;

		public bool initialFlipX;

		public bool initialFlipY;

		protected UpdateMode updateMode;

		public UpdateMode updateWhenInvisible;

		[FormerlySerializedAs("submeshSeparators")]
		[SerializeField]
		[SpineSlot(null, null, false, true, false)]
		protected string[] separatorSlotNames;

		[NonSerialized]
		public readonly List<Slot> separatorSlots;

		[Range(-0.1f, 0f)]
		public float zSpacing;

		public bool useClipping;

		public bool immutableTriangles;

		public bool pmaVertexColors;

		public bool clearStateOnDisable;

		public bool tintBlack;

		public bool singleSubmesh;

		public bool fixDrawOrder;

		[FormerlySerializedAs("calculateNormals")]
		public bool addNormals;

		public bool calculateTangents;

		public SpriteMaskInteraction maskInteraction;

		public SpriteMaskInteractionMaterials maskMaterials;

		public static readonly int STENCIL_COMP_PARAM_ID;

		public const CompareFunction STENCIL_COMP_MASKINTERACTION_NONE = CompareFunction.Always;

		public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_INSIDE = CompareFunction.LessEqual;

		public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_OUTSIDE = CompareFunction.Greater;

		public bool disableRenderingOnOverride;

		[NonSerialized]
		private readonly Dictionary<Material, Material> customMaterialOverride;

		[NonSerialized]
		private readonly Dictionary<Slot, Material> customSlotMaterials;

		[NonSerialized]
		private readonly SkeletonRendererInstruction currentInstructions;

		private readonly MeshGenerator meshGenerator;

		[NonSerialized]
		private readonly MeshRendererBuffers rendererBuffers;

		private MeshRenderer meshRenderer;

		private MeshFilter meshFilter;

		[NonSerialized]
		public bool valid;

		[NonSerialized]
		public Skeleton skeleton;

		[SerializeField]
		protected Vector2 physicsPositionInheritanceFactor;

		[SerializeField]
		protected float physicsRotationInheritanceFactor;

		[SerializeField]
		protected Transform physicsMovementRelativeTo;

		protected Vector3 lastPosition;

		protected float lastRotation;

		private MaterialPropertyBlock reusedPropertyBlock;

		public static readonly int SUBMESH_DUMMY_PARAM_ID;

		public UpdateMode UpdateMode
		{
			get
			{
				return default(UpdateMode);
			}
			set
			{
			}
		}

		public Dictionary<Material, Material> CustomMaterialOverride => null;

		public Dictionary<Slot, Material> CustomSlotMaterials => null;

		public SkeletonClipping SkeletonClipping => null;

		public Skeleton Skeleton => null;

		public Vector2 PhysicsPositionInheritanceFactor
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public float PhysicsRotationInheritanceFactor
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Transform PhysicsMovementRelativeTo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SkeletonDataAsset SkeletonDataAsset => null;

		private event InstructionDelegate generateMeshOverride
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event InstructionDelegate GenerateMeshOverride
		{
			add
			{
			}
			remove
			{
			}
		}

		public event MeshGeneratorDelegate OnPostProcessVertices
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event SkeletonRendererDelegate OnRebuild
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event SkeletonRendererDelegate OnMeshAndMaterialsUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void ResetLastPosition()
		{
		}

		public void ResetLastRotation()
		{
		}

		public void ResetLastPositionAndRotation()
		{
		}

		public static T NewSpineGameObject<T>(SkeletonDataAsset skeletonDataAsset, bool quiet = false) where T : SkeletonRenderer
		{
			return null;
		}

		public static T AddSpineComponent<T>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet = false) where T : SkeletonRenderer
		{
			return null;
		}

		public void SetMeshSettings(MeshGenerator.Settings settings)
		{
		}

		public virtual void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public virtual void ClearState()
		{
		}

		public void EnsureMeshGeneratorCapacity(int minimumVertexCount)
		{
		}

		public virtual void Initialize(bool overwrite, bool quiet = false)
		{
		}

		public virtual void ApplyTransformMovementToPhysics()
		{
		}

		protected Vector3 GetPhysicsTransformPosition()
		{
			return default(Vector3);
		}

		protected float GetPhysicsTransformRotation()
		{
			return 0f;
		}

		protected virtual void UpdateWorldTransform(Skeleton.Physics physics)
		{
		}

		public virtual void LateUpdate()
		{
		}

		public virtual void LateUpdateMesh()
		{
		}

		public virtual void OnBecameVisible()
		{
		}

		public void OnBecameInvisible()
		{
		}

		public void FindAndApplySeparatorSlots(string startsWith, bool clearExistingSeparators = true, bool updateStringArray = false)
		{
		}

		public void FindAndApplySeparatorSlots(Func<string, bool> slotNamePredicate, bool clearExistingSeparators = true, bool updateStringArray = false)
		{
		}

		public void ReapplySeparatorSlotNames()
		{
		}

		private void AssignSpriteMaskMaterials()
		{
		}

		private bool InitSpriteMaskMaterialsInsideMask()
		{
			return false;
		}

		private bool InitSpriteMaskMaterialsOutsideMask()
		{
			return false;
		}

		private bool InitSpriteMaskMaterialsForMaskType(CompareFunction maskFunction, ref Material[] materialsToFill)
		{
			return false;
		}

		private void HandleOnDemandLoading()
		{
		}

		private void SetMaterialSettingsToFixDrawOrder()
		{
		}
	}
}
