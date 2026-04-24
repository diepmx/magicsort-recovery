using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006FB RID: 1787
	public class LobbyIconVariantController : MonoBehaviour
	{
		// Token: 0x06003843 RID: 14403 RVA: 0x00012A60 File Offset: 0x00010C60
		public void Initialize()
		{
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x00012A62 File Offset: 0x00010C62
		[Button]
		private void InitializeInternal(bool isNewLobbyIconEnabled)
		{
		}

		// Token: 0x04001FCA RID: 8138
		[SerializeField]
		private LobbyIconVariantController.SpriteRendererVariant[] _rendererVariants;

		// Token: 0x04001FCB RID: 8139
		[SerializeField]
		private LobbyIconVariantController.SizeVariant[] _sizeVariants;

		// Token: 0x04001FCC RID: 8140
		[SerializeField]
		private LobbyIconVariantController.PositionVariant[] _positionVariants;

		// Token: 0x04001FCD RID: 8141
		[SerializeField]
		private LobbyIconVariantController.DisableGameObjectsVariant[] _disableGameObjectsVariants;

		// Token: 0x02000F95 RID: 3989
		[Serializable]
		private struct SpriteRendererVariant
		{
			// Token: 0x06007F8C RID: 32652 RVA: 0x0002612A File Offset: 0x0002432A
			public void SetIcon(bool isNew)
			{
			}

			// Token: 0x04004A00 RID: 18944
			public SpriteRenderer SpriteRenderer;

			// Token: 0x04004A01 RID: 18945
			public Sprite OldIcon;

			// Token: 0x04004A02 RID: 18946
			public Sprite NewIcon;
		}

		// Token: 0x02000F96 RID: 3990
		[Serializable]
		private struct SizeVariant
		{
			// Token: 0x06007F8D RID: 32653 RVA: 0x0002612C File Offset: 0x0002432C
			public void SetSize(bool isNew)
			{
			}

			// Token: 0x04004A03 RID: 18947
			public Transform Transform;

			// Token: 0x04004A04 RID: 18948
			public float OldSize;

			// Token: 0x04004A05 RID: 18949
			public float NewSize;
		}

		// Token: 0x02000F97 RID: 3991
		[Serializable]
		private struct PositionVariant
		{
			// Token: 0x06007F8E RID: 32654 RVA: 0x0002612E File Offset: 0x0002432E
			public void SetPosition(bool isNew)
			{
			}

			// Token: 0x04004A06 RID: 18950
			public Transform Transform;

			// Token: 0x04004A07 RID: 18951
			public Vector3 OldPosition;

			// Token: 0x04004A08 RID: 18952
			public Vector3 NewPosition;
		}

		// Token: 0x02000F98 RID: 3992
		[Serializable]
		private struct DisableGameObjectsVariant
		{
			// Token: 0x06007F8F RID: 32655 RVA: 0x00026130 File Offset: 0x00024330
			public void DisableObjects(bool isNew)
			{
			}

			// Token: 0x04004A09 RID: 18953
			public GameObject gameObject;
		}
	}
}
