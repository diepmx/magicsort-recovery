using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A08 RID: 2568
	public class FriendsInviteInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060056A0 RID: 22176 RVA: 0x0001C600 File Offset: 0x0001A800
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060056A1 RID: 22177 RVA: 0x0001C602 File Offset: 0x0001A802
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060056A2 RID: 22178 RVA: 0x0001C605 File Offset: 0x0001A805
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060056A3 RID: 22179 RVA: 0x0001C608 File Offset: 0x0001A808
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060056A4 RID: 22180 RVA: 0x0001C60B File Offset: 0x0001A80B
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060056A5 RID: 22181 RVA: 0x0001C60D File Offset: 0x0001A80D
		private void OnDestroy()
		{
		}

		// Token: 0x060056A6 RID: 22182 RVA: 0x0001C60F File Offset: 0x0001A80F
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060056A7 RID: 22183 RVA: 0x0001C611 File Offset: 0x0001A811
		private void SubscribeButton()
		{
		}

		// Token: 0x060056A8 RID: 22184 RVA: 0x0001C613 File Offset: 0x0001A813
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060056A9 RID: 22185 RVA: 0x0001C615 File Offset: 0x0001A815
		private void ClosePopup()
		{
		}

		// Token: 0x0400319A RID: 12698
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400319B RID: 12699
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400319C RID: 12700
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400319D RID: 12701
		[SerializeField]
		private TMP_Text _inviteFriendText;

		// Token: 0x0400319E RID: 12702
		private Sequence _sequence;

		// Token: 0x0400319F RID: 12703
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
