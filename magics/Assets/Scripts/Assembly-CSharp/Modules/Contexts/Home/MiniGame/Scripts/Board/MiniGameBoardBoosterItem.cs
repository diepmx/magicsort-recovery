using System;
using System.Collections.Generic;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200085A RID: 2138
	public class MiniGameBoardBoosterItem : MiniGameBoardItem
	{
		// Token: 0x06004512 RID: 17682 RVA: 0x00016B0C File Offset: 0x00014D0C
		public override void Initialize(MiniGameItemData itemData, MiniGameLevelItemPlacementData itemPlacementData)
		{
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x00016B0E File Offset: 0x00014D0E
		public MiniGameBoardCell GetBoosterCell()
		{
			return null;
		}

		// Token: 0x06004514 RID: 17684 RVA: 0x00016B11 File Offset: 0x00014D11
		public void SetBoosterCell(MiniGameBoardCell cell)
		{
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x00016B13 File Offset: 0x00014D13
		public Tween PlayBoosterAnimation(List<MiniGameBoardCell> targetCells)
		{
			return null;
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x00016B16 File Offset: 0x00014D16
		private Tween PlayCellHitAnimations(List<MiniGameBoardCell> targetCells, float moveDuration)
		{
			return null;
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x00016B19 File Offset: 0x00014D19
		private void PlaySpineAnimation()
		{
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x00016B1B File Offset: 0x00014D1B
		private void SetSpineAnimationTimeScale(float timeScale)
		{
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x00016B1D File Offset: 0x00014D1D
		private void TrySetUnderCellSortingOrder()
		{
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x00029E74 File Offset: 0x00028074
		private Vector3 GetRotationByTarget(Vector3 targetPosition)
		{
			return default(Vector3);
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x00016B1F File Offset: 0x00014D1F
		private void Show()
		{
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x00016B21 File Offset: 0x00014D21
		private void Hide()
		{
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x00016B23 File Offset: 0x00014D23
		public override void Dispose()
		{
		}

		// Token: 0x0400277D RID: 10109
		[SerializeField]
		private GameObject _viewParent;

		// Token: 0x0400277E RID: 10110
		[SerializeField]
		private SkeletonAnimation _skeletonAnimation;

		// Token: 0x0400277F RID: 10111
		[SerializeField]
		private MeshRenderer _meshRenderer;

		// Token: 0x04002780 RID: 10112
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x04002781 RID: 10113
		private Sequence _activationSequence;
	}
}
