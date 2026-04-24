using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Spine.Unity
{
	[ExecuteAlways]
	[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonGraphic-Component")]
	[AddComponentMenu("Spine/SkeletonGraphic (Unity UI Canvas)")]
	[RequireComponent(typeof(CanvasRenderer), typeof(RectTransform))]
	[DisallowMultipleComponent]
	public class SkeletonGraphic : MaskableGraphic, ISkeletonComponent, ISpineComponent, IAnimationStateComponent, ISkeletonAnimation, IHasSkeletonDataAsset
	{
		public enum LayoutMode
		{
			None = 0,
			WidthControlsHeight = 1,
			HeightControlsWidth = 2,
			FitInParent = 3,
			EnvelopeParent = 4
		}

		public delegate void MeshAssignmentDelegateSingle(Mesh mesh, Material graphicMaterial, Texture texture);

		public delegate void MeshAssignmentDelegateMultiple(int meshCount, Mesh[] meshes, Material[] graphicMaterials, Texture[] textures);

		public delegate void SkeletonRendererDelegate(SkeletonGraphic skeletonGraphic);

		public delegate void InstructionDelegate(SkeletonRendererInstruction instruction);

		public SkeletonDataAsset skeletonDataAsset;

		public Material additiveMaterial;

		public Material multiplyMaterial;

		public Material screenMaterial;

		[SerializeField]
		[FormerlySerializedAs("m_Color")]
		protected Color m_SkeletonColor;

		[SpineSkin(null, "skeletonDataAsset", false, false, true, false)]
		public string initialSkinName;

		public bool initialFlipX;

		public bool initialFlipY;

		[SpineAnimation(null, "skeletonDataAsset", true, false, false)]
		public string startingAnimation;

		public bool startingLoop;

		public float timeScale;

		public bool freeze;

		protected float meshScale;

		protected Vector2 meshOffset;

		public LayoutMode layoutScaleMode;

		[SerializeField]
		protected Vector2 referenceSize;

		[SerializeField]
		protected Vector2 pivotOffset;

		[SerializeField]
		protected float referenceScale;

		[SerializeField]
		protected float layoutScale;

		protected const bool EditReferenceRect = false;

		protected UpdateMode updateMode;

		public UpdateMode updateWhenInvisible;

		public bool allowMultipleCanvasRenderers;

		public List<CanvasRenderer> canvasRenderers;

		protected List<SkeletonSubmeshGraphic> submeshGraphics;

		protected int usedRenderersCount;

		public const string SeparatorPartGameObjectName = "Part";

		[SerializeField]
		[SpineSlot(null, null, false, true, false)]
		protected string[] separatorSlotNames;

		[NonSerialized]
		public readonly List<Slot> separatorSlots;

		public bool enableSeparatorSlots;

		[SerializeField]
		protected List<Transform> separatorParts;

		public bool updateSeparatorPartLocation;

		public bool updateSeparatorPartScale;

		private bool wasUpdatedAfterInit;

		private Texture baseTexture;

		public bool disableMeshAssignmentOnOverride;

		[NonSerialized]
		private readonly Dictionary<Texture, Texture> customTextureOverride;

		[NonSerialized]
		private readonly Dictionary<Texture, Material> customMaterialOverride;

		private Texture overrideTexture;

		protected Skeleton skeleton;

		protected AnimationState state;

		[SerializeField]
		protected Vector2 physicsPositionInheritanceFactor;

		[SerializeField]
		protected float physicsRotationInheritanceFactor;

		[SerializeField]
		protected Transform physicsMovementRelativeTo;

		protected Vector2 lastPosition;

		protected float lastRotation;

		[SerializeField]
		protected MeshGenerator meshGenerator;

		private DoubleBuffered<MeshRendererBuffers.SmartMesh> meshBuffers;

		private SkeletonRendererInstruction currentInstructions;

		private readonly ExposedList<Mesh> meshes;

		private readonly ExposedList<Material> usedMaterials;

		private readonly ExposedList<Texture> usedTextures;

		[SerializeField]
		protected UpdateTiming updateTiming;

		[SerializeField]
		protected bool unscaledTime;

		public SkeletonDataAsset SkeletonDataAsset => null;

		public override Color color
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public float MeshScale => 0f;

		public Vector2 MeshOffset => default(Vector2);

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

		public List<Transform> SeparatorParts => null;

		public Dictionary<Texture, Texture> CustomTextureOverride => null;

		public Dictionary<Texture, Material> CustomMaterialOverride => null;

		public Texture OverrideTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override Texture mainTexture => null;

		public Skeleton Skeleton
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SkeletonData SkeletonData => null;

		public bool IsValid => false;

		public AnimationState AnimationState => null;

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

		public MeshGenerator MeshGenerator => null;

		public SkeletonClipping SkeletonClipping => null;

		public ExposedList<Mesh> MeshesMultipleCanvasRenderers => null;

		public ExposedList<Material> MaterialsMultipleCanvasRenderers => null;

		public ExposedList<Texture> TexturesMultipleCanvasRenderers => null;

		public UpdateTiming UpdateTiming
		{
			get
			{
				return default(UpdateTiming);
			}
			set
			{
			}
		}

		public bool UnscaledTime
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private event MeshAssignmentDelegateSingle assignMeshOverrideSingle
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

		private event MeshAssignmentDelegateMultiple assignMeshOverrideMultiple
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

		public event MeshAssignmentDelegateSingle AssignMeshOverrideSingleRenderer
		{
			add
			{
			}
			remove
			{
			}
		}

		public event MeshAssignmentDelegateMultiple AssignMeshOverrideMultipleRenderers
		{
			add
			{
			}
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

		public event InstructionDelegate OnInstructionsPrepared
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

		public event ISkeletonAnimationDelegate OnAnimationRebuild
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

		public event UpdateBonesDelegate BeforeApply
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

		public event UpdateBonesDelegate UpdateLocal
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

		public event UpdateBonesDelegate UpdateWorld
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

		public event UpdateBonesDelegate UpdateComplete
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

		public static SkeletonGraphic NewSkeletonGraphicGameObject(SkeletonDataAsset skeletonDataAsset, Transform parent, Material material)
		{
			return null;
		}

		public static SkeletonGraphic AddSkeletonGraphicComponent(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, Material material)
		{
			return null;
		}

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public override void Rebuild(CanvasUpdate update)
		{
		}

		protected override void OnDisable()
		{
		}

		public virtual void Update()
		{
		}

		protected virtual void FixedUpdate()
		{
		}

		public virtual void Update(float deltaTime)
		{
		}

		protected void SyncSubmeshGraphicsWithCanvasRenderers()
		{
		}

		protected void UpdateAnimationStatus(float deltaTime)
		{
		}

		public virtual void ApplyTransformMovementToPhysics()
		{
		}

		protected Vector2 GetPhysicsTransformPosition()
		{
			return default(Vector2);
		}

		protected float GetPhysicsTransformRotation()
		{
			return 0f;
		}

		public virtual void ApplyAnimation()
		{
		}

		public virtual void AfterAnimationApplied()
		{
		}

		protected void UpdateWorldTransform(Skeleton.Physics physics)
		{
		}

		public void LateUpdate()
		{
		}

		protected void OnCullStateChanged(bool culled)
		{
		}

		public void OnBecameVisible()
		{
		}

		public void OnBecameInvisible()
		{
		}

		public void ReapplySeparatorSlotNames()
		{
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

		public Mesh GetLastMesh()
		{
			return null;
		}

		public bool MatchRectTransformWithBounds()
		{
			return false;
		}

		protected bool MatchRectTransformSingleRenderer()
		{
			return false;
		}

		protected bool MatchRectTransformMultipleRenderers()
		{
			return false;
		}

		private void SetRectTransformBounds(Bounds combinedBounds)
		{
		}

		public static void SetRectTransformSize(Graphic target, Vector2 size)
		{
		}

		public static void SetRectTransformSize(RectTransform targetRectTransform, Vector2 size)
		{
		}

		public void Clear()
		{
		}

		public void TrimRenderers()
		{
		}

		public void Initialize(bool overwrite)
		{
		}

		public void PrepareInstructionsAndRenderers(bool isInRebuild = false)
		{
		}

		public void UpdateMesh()
		{
		}

		public void UpdateMeshToInstructions()
		{
		}

		public bool HasMultipleSubmeshInstructions()
		{
			return false;
		}

		protected void InitMeshBuffers()
		{
		}

		protected void DisposeMeshBuffers()
		{
		}

		protected void UpdateMeshSingleCanvasRenderer(SkeletonRendererInstruction currentInstructions)
		{
		}

		protected void UpdateMaterialsMultipleCanvasRenderers(SkeletonRendererInstruction currentInstructions)
		{
		}

		protected void UpdateMeshMultipleCanvasRenderers(SkeletonRendererInstruction currentInstructions)
		{
		}

		private void HandleOnDemandLoading()
		{
		}

		protected void EnsureCanvasRendererCount(int targetCount)
		{
		}

		protected void PrepareRendererGameObjects(SkeletonRendererInstruction currentInstructions, bool isInRebuild = false)
		{
		}

		protected void DisableUnusedCanvasRenderers(int usedCount, bool isInRebuild = false)
		{
		}

		protected void EnsureMeshesCount(int targetCount)
		{
		}

		protected void EnsureUsedTexturesAndMaterialsCount(int targetCount)
		{
		}

		protected void DestroyMeshes()
		{
		}

		protected void EnsureSeparatorPartCount()
		{
		}

		protected void UpdateSeparatorPartParents()
		{
		}

		public void SetScaledPivotOffset(Vector2 pivotOffsetScaled)
		{
		}

		protected float GetLayoutScale(LayoutMode mode)
		{
			return 0f;
		}

		protected LayoutMode GetEffectiveLayoutMode(LayoutMode mode)
		{
			return default(LayoutMode);
		}

		private Vector2 GetCurrentRectSize()
		{
			return default(Vector2);
		}
	}
}
