using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B8D RID: 2957
	public class RewardPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600651F RID: 25887 RVA: 0x00020CF6 File Offset: 0x0001EEF6
		public void ShowWithAnimation()
		{
		}

		// Token: 0x06006520 RID: 25888 RVA: 0x00020CF8 File Offset: 0x0001EEF8
		private void SetConfigsAccordingToEarnReason(EarnReason earnReason)
		{
		}

		// Token: 0x06006521 RID: 25889 RVA: 0x00020CFA File Offset: 0x0001EEFA
		private void SetPathPoints(List<Transform> path)
		{
		}

		// Token: 0x06006522 RID: 25890 RVA: 0x00020CFC File Offset: 0x0001EEFC
		private void OnButtonClick()
		{
		}

		// Token: 0x06006523 RID: 25891 RVA: 0x00020CFE File Offset: 0x0001EEFE
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006524 RID: 25892 RVA: 0x00020D00 File Offset: 0x0001EF00
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006525 RID: 25893 RVA: 0x00020D03 File Offset: 0x0001EF03
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06006526 RID: 25894 RVA: 0x00020D06 File Offset: 0x0001EF06
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003AE4 RID: 15076
		[SerializeField]
		private RewardPopupAnimationConfig _streakTournamentRewardAnimationConfig;

		// Token: 0x04003AE5 RID: 15077
		[SerializeField]
		private Transform _streakTournamentRewardsPath;

		// Token: 0x04003AE6 RID: 15078
		[SerializeField]
		private RewardPopupAnimationConfig _levelWinCauldronRewardAnimationConfig;

		// Token: 0x04003AE7 RID: 15079
		[SerializeField]
		private Transform _levelWinCauldronRewardsPaths;

		// Token: 0x04003AE8 RID: 15080
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x04003AE9 RID: 15081
		[SerializeField]
		private CurrencyViewFactory _rewardFactory;

		// Token: 0x04003AEA RID: 15082
		[SerializeField]
		private SpriteRenderer _backgroundSpriteRenderer;

		// Token: 0x04003AEB RID: 15083
		[SerializeField]
		private Color _backgroundInitialColor;

		// Token: 0x04003AEC RID: 15084
		[SerializeField]
		private Button _tapToClaimButton;

		// Token: 0x04003AED RID: 15085
		[SerializeField]
		private TextMeshPro _tapToClaimText;

		// Token: 0x04003AEE RID: 15086
		[SerializeField]
		private ParticleSystem _coinDisappearParticle;

		// Token: 0x04003AEF RID: 15087
		private Sequence _sequence;

		// Token: 0x04003AF0 RID: 15088
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003AF1 RID: 15089
		private Vector3[] _pathPoints;

		// Token: 0x04003AF2 RID: 15090
		private RewardPopupAnimationConfig _rewardPopupAnimationConfig;

		// Token: 0x04003AF3 RID: 15091
		private RewardPopupArguments _rewardPopupArguments;
	}
}
