using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000861 RID: 2145
	public class MiniGameBoardOverItem : MiniGameBoardItem
	{
		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600455E RID: 17758 RVA: 0x00016C28 File Offset: 0x00014E28
		// (set) Token: 0x0600455F RID: 17759 RVA: 0x00016C30 File Offset: 0x00014E30
		public bool IsDestroyed { get; private set; }

		// Token: 0x06004560 RID: 17760 RVA: 0x00016C39 File Offset: 0x00014E39
		public override void Initialize(MiniGameItemData itemData, MiniGameLevelItemPlacementData itemPlacementData)
		{
		}

		// Token: 0x06004561 RID: 17761 RVA: 0x00016C3B File Offset: 0x00014E3B
		public void OnHit()
		{
		}

		// Token: 0x06004562 RID: 17762 RVA: 0x00016C3D File Offset: 0x00014E3D
		public Tween PlayHitAnimation()
		{
			return null;
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x00016C40 File Offset: 0x00014E40
		public Tween PlayBoosterHitAnimation()
		{
			return null;
		}

		// Token: 0x06004564 RID: 17764 RVA: 0x00016C43 File Offset: 0x00014E43
		private void SetDestroyedSprite()
		{
		}

		// Token: 0x06004565 RID: 17765 RVA: 0x00016C45 File Offset: 0x00014E45
		private Sprite GetDestroyedSprite()
		{
			return null;
		}

		// Token: 0x06004566 RID: 17766 RVA: 0x00016C48 File Offset: 0x00014E48
		private void PlayDestroyParticle()
		{
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x00016C4A File Offset: 0x00014E4A
		private ParticleSystem GetDestroyParticle()
		{
			return null;
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x00016C4D File Offset: 0x00014E4D
		public bool ShouldBoosterHitAnimationPlay()
		{
			return false;
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x00016C50 File Offset: 0x00014E50
		public void UpdateVisual()
		{
		}

		// Token: 0x0400279C RID: 10140
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400279D RID: 10141
		[SerializeField]
		private Sprite _destroyedPinkCoralSprite;

		// Token: 0x0400279E RID: 10142
		[SerializeField]
		private Sprite _destroyedPurpleCoralSprite;

		// Token: 0x0400279F RID: 10143
		[SerializeField]
		private Sprite _destroyedBlueCoralSprite;

		// Token: 0x040027A0 RID: 10144
		[SerializeField]
		private ParticleSystem _destroyPinkCoralParticle;

		// Token: 0x040027A1 RID: 10145
		[SerializeField]
		private ParticleSystem _destroyPurpleCoralParticle;

		// Token: 0x040027A2 RID: 10146
		[SerializeField]
		private ParticleSystem _destroyBlueCoralParticle;

		// Token: 0x040027A3 RID: 10147
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;
	}
}
