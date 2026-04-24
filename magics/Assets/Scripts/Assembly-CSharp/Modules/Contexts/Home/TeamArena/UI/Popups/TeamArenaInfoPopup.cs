using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x020005FE RID: 1534
	public class TeamArenaInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002E37 RID: 11831 RVA: 0x0000F54B File Offset: 0x0000D74B
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x0000F54D File Offset: 0x0000D74D
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x0000F550 File Offset: 0x0000D750
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x0000F553 File Offset: 0x0000D753
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x0000F556 File Offset: 0x0000D756
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x0000F558 File Offset: 0x0000D758
		private void OnDestroy()
		{
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x0000F55A File Offset: 0x0000D75A
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x0000F55C File Offset: 0x0000D75C
		private void SubscribeButton()
		{
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x0000F55E File Offset: 0x0000D75E
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x0000F560 File Offset: 0x0000D760
		private void ClosePopup()
		{
		}

		// Token: 0x040019FB RID: 6651
		[SerializeField]
		private Button _closeButton;

		// Token: 0x040019FC RID: 6652
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x040019FD RID: 6653
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x040019FE RID: 6654
		[SerializeField]
		private TMP_Text[] _winTexts;

		// Token: 0x040019FF RID: 6655
		private Sequence _sequence;

		// Token: 0x04001A00 RID: 6656
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
