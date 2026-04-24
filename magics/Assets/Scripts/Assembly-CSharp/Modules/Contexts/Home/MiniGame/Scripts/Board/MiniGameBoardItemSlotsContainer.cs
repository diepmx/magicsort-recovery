using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000860 RID: 2144
	public class MiniGameBoardItemSlotsContainer : MonoBehaviour
	{
		// Token: 0x06004554 RID: 17748 RVA: 0x00016C0C File Offset: 0x00014E0C
		public void Initialize(MiniGameLevelData levelData, int currentStage, Vector3 slotScale)
		{
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x00016C0E File Offset: 0x00014E0E
		private void ClearCurrentSlots()
		{
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x00016C10 File Offset: 0x00014E10
		private void ActivateStageObjects(int stage)
		{
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x00016C12 File Offset: 0x00014E12
		public void PlayEnterAnimation()
		{
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x00016C14 File Offset: 0x00014E14
		public void PlayExitAnimation()
		{
		}

		// Token: 0x06004559 RID: 17753 RVA: 0x00016C16 File Offset: 0x00014E16
		public void PlayCompletedAnimation()
		{
		}

		// Token: 0x0600455A RID: 17754 RVA: 0x00016C18 File Offset: 0x00014E18
		public Tween MoveStageCompletedParticlesToTarget(Transform target)
		{
			return null;
		}

		// Token: 0x0600455B RID: 17755 RVA: 0x00016C1B File Offset: 0x00014E1B
		public MiniGameBoardItemSlot GetItemSlotByIndex(int itemIndex)
		{
			return null;
		}

		// Token: 0x0600455C RID: 17756 RVA: 0x00016C1E File Offset: 0x00014E1E
		public void Dispose()
		{
		}

		// Token: 0x04002796 RID: 10134
		[SerializeField]
		private MiniGameItemDataConfig _itemDataConfig;

		// Token: 0x04002797 RID: 10135
		[SerializeField]
		private Transform _slotsParent;

		// Token: 0x04002798 RID: 10136
		[SerializeField]
		private List<Transform> _stageObjectParents;

		// Token: 0x04002799 RID: 10137
		[SerializeField]
		private Animation _animation;

		// Token: 0x0400279A RID: 10138
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x0400279B RID: 10139
		private List<MiniGameBoardItemSlot> _currentSlots;
	}
}
