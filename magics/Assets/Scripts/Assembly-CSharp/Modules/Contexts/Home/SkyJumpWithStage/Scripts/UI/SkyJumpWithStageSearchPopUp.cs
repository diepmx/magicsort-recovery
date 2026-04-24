using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000698 RID: 1688
	public class SkyJumpWithStageSearchPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060033B3 RID: 13235 RVA: 0x00011270 File Offset: 0x0000F470
		private void SubscribeButton()
		{
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x00011272 File Offset: 0x0000F472
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x00011274 File Offset: 0x0000F474
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x00011277 File Offset: 0x0000F477
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x00011279 File Offset: 0x0000F479
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x0001127B File Offset: 0x0000F47B
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x0001127D File Offset: 0x0000F47D
		private void OnContinueButtonDown()
		{
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x0001127F File Offset: 0x0000F47F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x00011282 File Offset: 0x0000F482
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001D1C RID: 7452
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04001D1D RID: 7453
		[SerializeField]
		private RevealAnimation _continueButtonRevealAnimation;

		// Token: 0x04001D1E RID: 7454
		[SerializeField]
		private SkyJumpWithStageSearchAnimationView _animationView;

		// Token: 0x04001D1F RID: 7455
		[SerializeField]
		private List<RevealAnimation> _revealAnimations;

		// Token: 0x04001D20 RID: 7456
		[SerializeField]
		private SkyJumpWithStageUserView _SkyJumpWithStageUserView;

		// Token: 0x04001D21 RID: 7457
		[SerializeField]
		private Transform[] _stagedChestTransforms;

		// Token: 0x04001D22 RID: 7458
		[SerializeField]
		private TextMeshPro[] _stagedChestRewardTexts;

		// Token: 0x04001D23 RID: 7459
		private SkyJumpWithStageService _service;

		// Token: 0x04001D24 RID: 7460
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001D25 RID: 7461
		private Sequence _sequence;
	}
}
