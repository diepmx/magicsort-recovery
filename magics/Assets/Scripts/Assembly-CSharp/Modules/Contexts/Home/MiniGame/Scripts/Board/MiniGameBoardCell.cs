using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200085B RID: 2139
	public class MiniGameBoardCell : MonoBehaviour
	{
		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06004520 RID: 17696 RVA: 0x00016B2F File Offset: 0x00014D2F
		// (set) Token: 0x06004521 RID: 17697 RVA: 0x00016B37 File Offset: 0x00014D37
		public int Id { get; private set; }

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06004522 RID: 17698 RVA: 0x00016B40 File Offset: 0x00014D40
		// (set) Token: 0x06004523 RID: 17699 RVA: 0x00016B48 File Offset: 0x00014D48
		public int Health { get; private set; }

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x00016B51 File Offset: 0x00014D51
		// (set) Token: 0x06004525 RID: 17701 RVA: 0x00016B59 File Offset: 0x00014D59
		public MiniGameBoardOverItem OverItem { get; private set; }

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06004526 RID: 17702 RVA: 0x00016B62 File Offset: 0x00014D62
		public Button Button
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x00016B65 File Offset: 0x00014D65
		public bool IsDestroyed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004528 RID: 17704 RVA: 0x00016B68 File Offset: 0x00014D68
		public void Initialize(int id)
		{
		}

		// Token: 0x06004529 RID: 17705 RVA: 0x00016B6A File Offset: 0x00014D6A
		private void OnCellButtonClicked()
		{
		}

		// Token: 0x0600452A RID: 17706 RVA: 0x00016B6C File Offset: 0x00014D6C
		public void OnHit()
		{
		}

		// Token: 0x0600452B RID: 17707 RVA: 0x00016B6E File Offset: 0x00014D6E
		public void AddOverItem(MiniGameBoardOverItem overItem)
		{
		}

		// Token: 0x0600452C RID: 17708 RVA: 0x00016B70 File Offset: 0x00014D70
		public Tween PlayHitAnimation(bool isLastHit, bool isRevealSequence = false)
		{
			return null;
		}

		// Token: 0x0600452D RID: 17709 RVA: 0x00016B73 File Offset: 0x00014D73
		public Tween PlayBoosterHitAnimation()
		{
			return null;
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x00016B76 File Offset: 0x00014D76
		public void Hide()
		{
		}

		// Token: 0x0600452F RID: 17711 RVA: 0x00016B78 File Offset: 0x00014D78
		public void UpdateVisual()
		{
		}

		// Token: 0x06004530 RID: 17712 RVA: 0x00016B7A File Offset: 0x00014D7A
		public int GetSortingOrder()
		{
			return 0;
		}

		// Token: 0x06004531 RID: 17713 RVA: 0x00016B7D File Offset: 0x00014D7D
		public void SetSortingOrder(int order)
		{
		}

		// Token: 0x06004532 RID: 17714 RVA: 0x00016B7F File Offset: 0x00014D7F
		public void Dispose()
		{
		}

		// Token: 0x06004533 RID: 17715 RVA: 0x00016B81 File Offset: 0x00014D81
		private void OnDrawGizmos()
		{
		}

		// Token: 0x04002782 RID: 10114
		[SerializeField]
		private SpriteRenderer _viewParent;

		// Token: 0x04002783 RID: 10115
		[SerializeField]
		private Button _button;

		// Token: 0x04002784 RID: 10116
		[SerializeField]
		private ParticleSystem _destroyParticle;

		// Token: 0x04002785 RID: 10117
		[SerializeField]
		private ParticleSystem _boosterHitParticle;

		// Token: 0x04002786 RID: 10118
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x0400278A RID: 10122
		public Action<int> OnCellSelected;
	}
}
