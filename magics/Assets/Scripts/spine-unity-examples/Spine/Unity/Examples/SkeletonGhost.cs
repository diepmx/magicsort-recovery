using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonRenderer))]
	public class SkeletonGhost : MonoBehaviour
	{
		private const HideFlags GhostHideFlags = HideFlags.HideInHierarchy;

		private const string GhostingShaderName = "Spine/Special/SkeletonGhost";

		[Header("Animation")]
		public bool ghostingEnabled;

		[Tooltip("The time between invididual ghost pieces being spawned.")]
		[FormerlySerializedAs("spawnRate")]
		public float spawnInterval;

		[Tooltip("Maximum number of ghosts that can exist at a time. If the fade speed is not fast enough, the oldest ghost will immediately disappear to enforce the maximum number.")]
		public int maximumGhosts;

		public float fadeSpeed;

		[Header("Rendering")]
		public Shader ghostShader;

		public Color32 color;

		[Tooltip("Remember to set color alpha to 0 if Additive is true")]
		public bool additive;

		[Tooltip("0 is Color and Alpha, 1 is Alpha only.")]
		[Range(0f, 1f)]
		public float textureFade;

		[Header("Sorting")]
		public bool sortWithDistanceOnly;

		public float zOffset;

		private float nextSpawnTime;

		private SkeletonGhostRenderer[] pool;

		private int poolIndex;

		private SkeletonRenderer skeletonRenderer;

		private MeshRenderer meshRenderer;

		private MeshFilter meshFilter;

		private readonly Dictionary<Material, Material> materialTable;

		private void Start()
		{
		}

		public void Initialize(bool overwrite)
		{
		}

		private void OnEvent(TrackEntry trackEntry, Event e)
		{
		}

		private void Ghosting(float val)
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		private static Color32 HexToColor(string hex)
		{
			return default(Color32);
		}
	}
}
