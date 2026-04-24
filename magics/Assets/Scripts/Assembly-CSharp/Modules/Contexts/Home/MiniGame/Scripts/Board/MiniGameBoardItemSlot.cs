using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200085F RID: 2143
	public class MiniGameBoardItemSlot : MonoBehaviour
	{
		// Token: 0x06004550 RID: 17744 RVA: 0x00016BFD File Offset: 0x00014DFD
		public void Initialize(MiniGameItemData itemData, Vector3 slotPosition, Vector3 slotScale)
		{
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x00016BFF File Offset: 0x00014DFF
		public void SetItem(MiniGameBoardBasicItem item)
		{
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x00016C01 File Offset: 0x00014E01
		public Tween MoveSlotItemStageCompletedParticlesToTarget(Transform targetTransform)
		{
			return null;
		}

		// Token: 0x04002793 RID: 10131
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04002794 RID: 10132
		[SerializeField]
		private Transform _itemPlacementTransform;

		// Token: 0x04002795 RID: 10133
		private MiniGameBoardBasicItem _slotItem;
	}
}
