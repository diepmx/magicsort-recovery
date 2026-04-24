using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Chest.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005BF RID: 1471
	public class TeamQuestPopupProgressBarView : MonoBehaviour
	{
		// Token: 0x06002C6A RID: 11370 RVA: 0x0000EB79 File Offset: 0x0000CD79
		private void Awake()
		{
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x0000EB7B File Offset: 0x0000CD7B
		public void Dispose()
		{
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x0000EB7D File Offset: 0x0000CD7D
		public Tween Show(TeamQuestStepViewModel viewModel)
		{
			return null;
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x0000EB80 File Offset: 0x0000CD80
		private Tween PlayProgressAnimation(int previousMap, int currentMap, int maxMap, bool isCurrentStep)
		{
			return null;
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x0000EB83 File Offset: 0x0000CD83
		private Tween UpdateFillAmount(float progressRatio, float duration, bool easeAtEnd)
		{
			return null;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x0000EB86 File Offset: 0x0000CD86
		public void ApplyChestState(TeamQuestStepChestState state, bool shouldAnimate = false)
		{
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x0000EB88 File Offset: 0x0000CD88
		private void SetChestState(bool completed, bool cross, bool requiredProgress, bool claimButton, bool shouldAnimate)
		{
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x0000EB8A File Offset: 0x0000CD8A
		private void PlayIconAnimation(GameObject icon, bool show, bool animate = false)
		{
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0000EB8C File Offset: 0x0000CD8C
		public Sequence PlayRevealAnimation()
		{
			return null;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x0000EB8F File Offset: 0x0000CD8F
		private void MessageButtonOnSelectSuccessEvent()
		{
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x0000EB91 File Offset: 0x0000CD91
		private void ClaimButtonOnSelectSuccessEvent()
		{
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x0000EB93 File Offset: 0x0000CD93
		private void TryApplyChestStateAndPlayRevealAnimation()
		{
		}

		// Token: 0x04001886 RID: 6278
		[SerializeField]
		private SpriteRenderer _progressBar;

		// Token: 0x04001887 RID: 6279
		[SerializeField]
		private float _minFillRatio;

		// Token: 0x04001888 RID: 6280
		[SerializeField]
		private GameObject _completedCheck;

		// Token: 0x04001889 RID: 6281
		[SerializeField]
		private GameObject _cross;

		// Token: 0x0400188A RID: 6282
		[SerializeField]
		private Button _claimButton;

		// Token: 0x0400188B RID: 6283
		[SerializeField]
		private TMP_Text _requiredProgressText;

		// Token: 0x0400188C RID: 6284
		[SerializeField]
		private GameObject _requiredProgressGO;

		// Token: 0x0400188D RID: 6285
		[SerializeField]
		private TeamQuestPopupAnimationConfig _animationConfig;

		// Token: 0x0400188E RID: 6286
		[SerializeField]
		private Button _messageButton;

		// Token: 0x0400188F RID: 6287
		[SerializeField]
		private ChestView _chestView;

		// Token: 0x04001890 RID: 6288
		private TeamQuestService _teamQuestService;

		// Token: 0x04001891 RID: 6289
		private Sequence _progressSequence;

		// Token: 0x04001892 RID: 6290
		private Vector2 _progressBarSize;

		// Token: 0x04001893 RID: 6291
		private float _fullDistance;

		// Token: 0x04001894 RID: 6292
		private TeamQuestStepViewModel _viewModel;

		// Token: 0x04001895 RID: 6293
		private static readonly string NoContributionTerm;

		// Token: 0x04001896 RID: 6294
		private static readonly string NoContributionForChestTerm;
	}
}
