using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005B6 RID: 1462
	public class TeamQuestInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002C36 RID: 11318 RVA: 0x0000EABC File Offset: 0x0000CCBC
		private void OnDestroy()
		{
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x0000EABE File Offset: 0x0000CCBE
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x0000EAC2 File Offset: 0x0000CCC2
		private void SubscribeButton()
		{
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x0000EAC4 File Offset: 0x0000CCC4
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x0000EAC6 File Offset: 0x0000CCC6
		private void ClosePopup()
		{
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x0000EAC8 File Offset: 0x0000CCC8
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x0000EACA File Offset: 0x0000CCCA
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x0000EACD File Offset: 0x0000CCCD
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001846 RID: 6214
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04001847 RID: 6215
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04001848 RID: 6216
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001849 RID: 6217
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400184A RID: 6218
		private Sequence _sequence;
	}
}
