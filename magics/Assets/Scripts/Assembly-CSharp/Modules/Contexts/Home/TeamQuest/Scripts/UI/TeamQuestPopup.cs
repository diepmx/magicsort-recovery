using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005BA RID: 1466
	public class TeamQuestPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002C4E RID: 11342 RVA: 0x0000EB11 File Offset: 0x0000CD11
		private void Awake()
		{
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x0000EB13 File Offset: 0x0000CD13
		private void OnDestroy()
		{
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x0000EB15 File Offset: 0x0000CD15
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x0000EB18 File Offset: 0x0000CD18
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x0000EB1B File Offset: 0x0000CD1B
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x0000EB1D File Offset: 0x0000CD1D
		private string GetAlertText(TeamQuestAlertMessageType alertType)
		{
			return null;
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x0000EB20 File Offset: 0x0000CD20
		private void SetupProgressBars()
		{
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x0000EB22 File Offset: 0x0000CD22
		private void UpdateHeroImages(bool activateAll)
		{
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x0000EB24 File Offset: 0x0000CD24
		private void SetRewardModels()
		{
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x0000EB26 File Offset: 0x0000CD26
		private float GetTooltipXPosition(int map, int maxMap, int chestIndex)
		{
			return 0f;
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x0000EB2D File Offset: 0x0000CD2D
		public void MoveProgressTooltip(int currentMap, int maxMap, int chestIndex, float duration)
		{
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x0000EB2F File Offset: 0x0000CD2F
		public Tween MoveHeroImage(int targetStep, float duration)
		{
			return null;
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x0000EB32 File Offset: 0x0000CD32
		public void SetProgressTooltipInitialPosition(int targetStep, List<TeamQuestStepViewModel> stepViewModels)
		{
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x0000EB34 File Offset: 0x0000CD34
		private Tween PlayTooltipAppear(float duration = 0.25f)
		{
			return null;
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x0000EB37 File Offset: 0x0000CD37
		private void ButtonOnOnSelectSuccessEvent()
		{
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x0000EB39 File Offset: 0x0000CD39
		private void PlayClaimAnimation(List<(int index, TeamQuestStepModel stepObject)> unclaimedSteps)
		{
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x0000EB3B File Offset: 0x0000CD3B
		private void InfoButtonOnOnSelectSuccessEvent()
		{
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x0000EB3D File Offset: 0x0000CD3D
		private void SendClaimRequestAndClosePopup()
		{
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x0000EB3F File Offset: 0x0000CD3F
		private void OpenTeamQuestInfoPopUp(TeamQuestInfoPopupImpressionSource source)
		{
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x0000EB41 File Offset: 0x0000CD41
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x0000EB44 File Offset: 0x0000CD44
		[Button]
		public void AnimationTest()
		{
		}

		// Token: 0x04001858 RID: 6232
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04001859 RID: 6233
		[SerializeField]
		private Button _claimButton;

		// Token: 0x0400185A RID: 6234
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400185B RID: 6235
		[SerializeField]
		private Button _infoButton;

		// Token: 0x0400185C RID: 6236
		[SerializeField]
		private GameObject _claimAreaGO;

		// Token: 0x0400185D RID: 6237
		[SerializeField]
		private Timer _timer;

		// Token: 0x0400185E RID: 6238
		[SerializeField]
		private TeamQuestPopupProgressBarView[] _progressBarViews;

		// Token: 0x0400185F RID: 6239
		[SerializeField]
		private TMP_Text _progressTooltipText;

		// Token: 0x04001860 RID: 6240
		[SerializeField]
		private GameObject _progressTooltipGO;

		// Token: 0x04001861 RID: 6241
		[SerializeField]
		private TeamQuestLeaderboardView _inProgressLeaderboardView;

		// Token: 0x04001862 RID: 6242
		[SerializeField]
		private TeamQuestLeaderboardView _claimLeaderboardView;

		// Token: 0x04001863 RID: 6243
		[SerializeField]
		private GameObject[] _heroImages;

		// Token: 0x04001864 RID: 6244
		[SerializeField]
		private GameObject _heroImageParent;

		// Token: 0x04001865 RID: 6245
		[SerializeField]
		private TeamQuestPopupAnimationConfig _animationConfig;

		// Token: 0x04001866 RID: 6246
		[SerializeField]
		private List<ToolbarButton> _toolbarButtons;

		// Token: 0x04001867 RID: 6247
		[SerializeField]
		private TMP_Text _alertText;

		// Token: 0x04001868 RID: 6248
		[SerializeField]
		private GameObject _alertTextGO;

		// Token: 0x04001869 RID: 6249
		[SerializeField]
		private TMP_Text _claimButtonText;

		// Token: 0x0400186A RID: 6250
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400186B RID: 6251
		private TeamQuestService _teamQuestService;

		// Token: 0x0400186C RID: 6252
		private TeamQuestViewModel _viewModel;

		// Token: 0x0400186D RID: 6253
		private Sequence _progressSequence;
	}
}
