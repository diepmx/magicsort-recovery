using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C2 RID: 2498
	public class JetpackRaceBannerUserView : MonoBehaviour
	{
		// Token: 0x06005479 RID: 21625 RVA: 0x0001BA50 File Offset: 0x00019C50
		public void SetViewModel(JetpackRaceLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x0600547A RID: 21626 RVA: 0x0001BA52 File Offset: 0x00019C52
		public void SetRankView(int rank)
		{
		}

		// Token: 0x0600547B RID: 21627 RVA: 0x0001BA54 File Offset: 0x00019C54
		public Sequence AnimateRankChangeView(int newRank, float scaleDuration, AnimationCurve scaleInCurve, AnimationCurve scaleOutCurve)
		{
			return null;
		}

		// Token: 0x0600547C RID: 21628 RVA: 0x0001BA57 File Offset: 0x00019C57
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x0600547D RID: 21629 RVA: 0x0001BA5A File Offset: 0x00019C5A
		public bool IsMe()
		{
			return false;
		}

		// Token: 0x0600547E RID: 21630 RVA: 0x0001BA5D File Offset: 0x00019C5D
		public void SetRankText(int rank)
		{
		}

		// Token: 0x0600547F RID: 21631 RVA: 0x0001BA5F File Offset: 0x00019C5F
		public void SetSortingGroupOrder(int order)
		{
		}

		// Token: 0x06005480 RID: 21632 RVA: 0x0001BA61 File Offset: 0x00019C61
		public void Show()
		{
		}

		// Token: 0x06005481 RID: 21633 RVA: 0x0001BA63 File Offset: 0x00019C63
		public void Hide()
		{
		}

		// Token: 0x06005482 RID: 21634 RVA: 0x0001BA65 File Offset: 0x00019C65
		public void Dispose()
		{
		}

		// Token: 0x0400306B RID: 12395
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x0400306C RID: 12396
		[SerializeField]
		private SpriteRenderer _numberBackgroundRenderer;

		// Token: 0x0400306D RID: 12397
		[SerializeField]
		private Sprite _userBackground;

		// Token: 0x0400306E RID: 12398
		[SerializeField]
		private Sprite _defaultBackground;

		// Token: 0x0400306F RID: 12399
		[SerializeField]
		private Sprite _defaultNumberBackground;

		// Token: 0x04003070 RID: 12400
		[SerializeField]
		private Sprite _userNumberBackground;

		// Token: 0x04003071 RID: 12401
		[SerializeField]
		private TextMeshPro _userName;

		// Token: 0x04003072 RID: 12402
		[SerializeField]
		private TextMeshPro _userRank;

		// Token: 0x04003073 RID: 12403
		[SerializeField]
		private TextMeshPro _remainingScore;

		// Token: 0x04003074 RID: 12404
		[SerializeField]
		private GameObject _goldMedal;

		// Token: 0x04003075 RID: 12405
		[SerializeField]
		private GameObject _defaultMedal;

		// Token: 0x04003076 RID: 12406
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04003077 RID: 12407
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04003078 RID: 12408
		private bool _isMe;

		// Token: 0x04003079 RID: 12409
		private int _score;

		// Token: 0x0400307A RID: 12410
		private int _rank;
	}
}
