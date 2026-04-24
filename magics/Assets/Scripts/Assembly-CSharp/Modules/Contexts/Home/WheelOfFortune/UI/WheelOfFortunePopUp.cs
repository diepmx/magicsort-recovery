using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI;
using Modules.Contexts.Home.WheelOfFortune.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.UI
{
	// Token: 0x020004C7 RID: 1223
	public class WheelOfFortunePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06002338 RID: 9016 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x0000BEB2 File Offset: 0x0000A0B2
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x0000BEB5 File Offset: 0x0000A0B5
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x0000BEB8 File Offset: 0x0000A0B8
		private void OnCloseButtonClicked()
		{
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x0000BEBA File Offset: 0x0000A0BA
		private void PlayProgressAnimationForIapUserAndShowInfo()
		{
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x0000BEBC File Offset: 0x0000A0BC
		private void PlayNextStageAnimationReturnFromCollection()
		{
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x0000BEBE File Offset: 0x0000A0BE
		private void UpdateLastSeenProgress()
		{
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x0000BEC3 File Offset: 0x0000A0C3
		private void OnInfoButtonClicked()
		{
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x0000BEC5 File Offset: 0x0000A0C5
		private void OpenInfoPopUp(WheelOfFortuneInfoPopUpImpressionSource source)
		{
		}

		// Token: 0x040012D5 RID: 4821
		[SerializeField]
		private WheelOfFortuneTitle _title;

		// Token: 0x040012D6 RID: 4822
		[SerializeField]
		private Button _infoButton;

		// Token: 0x040012D7 RID: 4823
		[SerializeField]
		private Button _closeButton;

		// Token: 0x040012D8 RID: 4824
		[SerializeField]
		private Timer _timer;

		// Token: 0x040012D9 RID: 4825
		[SerializeField]
		private WheelOfFortuneController _wheelOfFortuneController;

		// Token: 0x040012DA RID: 4826
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x040012DB RID: 4827
		private WheelOfFortuneService _service;

		// Token: 0x040012DC RID: 4828
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040012DD RID: 4829
		private bool _playInfoIntroduction;

		// Token: 0x040012DE RID: 4830
		private Sequence _progressSequence;
	}
}
