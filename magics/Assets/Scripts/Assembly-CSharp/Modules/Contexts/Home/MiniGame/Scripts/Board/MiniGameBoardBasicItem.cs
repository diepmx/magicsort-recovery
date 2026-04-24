using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000859 RID: 2137
	public class MiniGameBoardBasicItem : MiniGameBoardItem
	{
		// Token: 0x06004503 RID: 17667 RVA: 0x00016AE6 File Offset: 0x00014CE6
		public override void Initialize(MiniGameItemData itemData, MiniGameLevelItemPlacementData itemPlacementData)
		{
		}

		// Token: 0x06004504 RID: 17668 RVA: 0x00016AE8 File Offset: 0x00014CE8
		public Tween PlaySlotCollectAnimation(MiniGameBoardItemSlot targetSlot)
		{
			return null;
		}

		// Token: 0x06004505 RID: 17669 RVA: 0x00016AEB File Offset: 0x00014CEB
		public void CollectToSlotImmediately(MiniGameBoardItemSlot targetSlot, float moveScale)
		{
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x00016AED File Offset: 0x00014CED
		public Tween MoveStageCompletedParticlesToTarget(Transform targetTransform)
		{
			return null;
		}

		// Token: 0x06004507 RID: 17671 RVA: 0x00016AF0 File Offset: 0x00014CF0
		public override void Dispose()
		{
		}

		// Token: 0x04002777 RID: 10103
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04002778 RID: 10104
		[SerializeField]
		private SpriteRenderer _glowEffect;

		// Token: 0x04002779 RID: 10105
		[SerializeField]
		private ParticleSystem _moveParticles;

		// Token: 0x0400277A RID: 10106
		[SerializeField]
		private ParticleSystem _stageCompletedParticle;

		// Token: 0x0400277B RID: 10107
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x0400277C RID: 10108
		private Sequence _collectSequence;
	}
}
