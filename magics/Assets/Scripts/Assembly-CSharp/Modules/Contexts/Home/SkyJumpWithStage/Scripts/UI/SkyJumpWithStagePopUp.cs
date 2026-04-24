using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000696 RID: 1686
	public class SkyJumpWithStagePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06003399 RID: 13209 RVA: 0x00011228 File Offset: 0x0000F428
		private void Awake()
		{
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x0001122A File Offset: 0x0000F42A
		private void OnDestroy()
		{
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x0001122C File Offset: 0x0000F42C
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x0001122E File Offset: 0x0000F42E
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x00011230 File Offset: 0x0000F430
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x00011232 File Offset: 0x0000F432
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x00011235 File Offset: 0x0000F435
		private void SetFirstShowEverView()
		{
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x00011237 File Offset: 0x0000F437
		private void SetFirstShowView()
		{
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x00011239 File Offset: 0x0000F439
		private void SetInProgressView()
		{
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x0001123B File Offset: 0x0000F43B
		private void SetResultView()
		{
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x0001123D File Offset: 0x0000F43D
		public void SetSkyJumpWithStageViewIdleOrStepIncrease()
		{
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x0001123F File Offset: 0x0000F43F
		public void SetSkyViewLoseOrWin()
		{
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x00011241 File Offset: 0x0000F441
		private void OnContinueButtonClick()
		{
		}

		// Token: 0x060033A6 RID: 13222 RVA: 0x00011243 File Offset: 0x0000F443
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x00011246 File Offset: 0x0000F446
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x00011249 File Offset: 0x0000F449
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001D10 RID: 7440
		[SerializeField]
		private GameObject _continueButtonContainer;

		// Token: 0x04001D11 RID: 7441
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04001D12 RID: 7442
		[SerializeField]
		private GameObject _closeButton;

		// Token: 0x04001D13 RID: 7443
		[SerializeField]
		private SkyJumpWithStageView _SkyJumpWithStageView;

		// Token: 0x04001D14 RID: 7444
		[SerializeField]
		private TextMeshPro _continueButtonText;

		// Token: 0x04001D15 RID: 7445
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001D16 RID: 7446
		private SkyJumpWithStageService _SkyJumpWithStageService;
	}
}
