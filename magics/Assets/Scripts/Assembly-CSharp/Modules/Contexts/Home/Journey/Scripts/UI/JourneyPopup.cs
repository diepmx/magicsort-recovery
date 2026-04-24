using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x0200096C RID: 2412
	public class JourneyPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005045 RID: 20549 RVA: 0x0001A26A File Offset: 0x0001846A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005046 RID: 20550 RVA: 0x0001A26C File Offset: 0x0001846C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005047 RID: 20551 RVA: 0x0001A26F File Offset: 0x0001846F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005048 RID: 20552 RVA: 0x0001A272 File Offset: 0x00018472
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06005049 RID: 20553 RVA: 0x0001A275 File Offset: 0x00018475
		private void Awake()
		{
		}

		// Token: 0x0600504A RID: 20554 RVA: 0x0001A277 File Offset: 0x00018477
		private void OnDestroy()
		{
		}

		// Token: 0x0600504B RID: 20555 RVA: 0x0001A279 File Offset: 0x00018479
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x0600504C RID: 20556 RVA: 0x0001A27B File Offset: 0x0001847B
		public Tween PlayRewardClaimAnimations()
		{
			return null;
		}

		// Token: 0x0600504D RID: 20557 RVA: 0x0001A27E File Offset: 0x0001847E
		public Tween PlayPosterClaimAnimations()
		{
			return null;
		}

		// Token: 0x04002E26 RID: 11814
		[SerializeField]
		private JourneyController _journeyController;

		// Token: 0x04002E27 RID: 11815
		[SerializeField]
		private Button _closeButton;
	}
}
