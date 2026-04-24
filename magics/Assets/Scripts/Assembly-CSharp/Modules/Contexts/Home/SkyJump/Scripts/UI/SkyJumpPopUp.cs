using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006CD RID: 1741
	public class SkyJumpPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06003673 RID: 13939 RVA: 0x0001228D File Offset: 0x0001048D
		private void Awake()
		{
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x0001228F File Offset: 0x0001048F
		private void OnDestroy()
		{
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x00012291 File Offset: 0x00010491
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x00012293 File Offset: 0x00010493
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x00012295 File Offset: 0x00010495
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x00012297 File Offset: 0x00010497
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x0001229A File Offset: 0x0001049A
		private void SetFirstShowEverView()
		{
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x0001229C File Offset: 0x0001049C
		private void SetFirstShowView()
		{
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x0001229E File Offset: 0x0001049E
		private void SetInProgressView()
		{
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x000122A0 File Offset: 0x000104A0
		private void SetResultView()
		{
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x000122A2 File Offset: 0x000104A2
		public void SetSkyJumpViewIdleOrStepIncrease()
		{
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x000122A4 File Offset: 0x000104A4
		public void SetSkyViewLoseOrWin()
		{
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x000122A6 File Offset: 0x000104A6
		private void OnContinueButtonClick()
		{
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x000122A8 File Offset: 0x000104A8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x000122AB File Offset: 0x000104AB
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x000122AE File Offset: 0x000104AE
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001E88 RID: 7816
		[SerializeField]
		private GameObject _continueButtonContainer;

		// Token: 0x04001E89 RID: 7817
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04001E8A RID: 7818
		[SerializeField]
		private GameObject _closeButton;

		// Token: 0x04001E8B RID: 7819
		[SerializeField]
		private SkyJumpView _skyJumpView;

		// Token: 0x04001E8C RID: 7820
		[SerializeField]
		private TextMeshPro _continueButtonText;

		// Token: 0x04001E8D RID: 7821
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001E8E RID: 7822
		private SkyJumpService _skyJumpService;
	}
}
