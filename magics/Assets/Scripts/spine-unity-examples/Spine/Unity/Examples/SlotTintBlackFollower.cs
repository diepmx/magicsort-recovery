using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SlotTintBlackFollower : MonoBehaviour
	{
		[SpineSlot(null, null, false, true, false)]
		[SerializeField]
		protected string slotName;

		[SerializeField]
		protected string colorPropertyName;

		[SerializeField]
		protected string blackPropertyName;

		public Slot slot;

		private MeshRenderer mr;

		private MaterialPropertyBlock mb;

		private int colorPropertyId;

		private int blackPropertyId;

		private void Start()
		{
		}

		public void Initialize(bool overwrite)
		{
		}

		public void Update()
		{
		}

		private void OnDisable()
		{
		}
	}
}
