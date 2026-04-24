using System;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000558 RID: 1368
	public class TeamChatCardRequestController : MonoBehaviour, IIntervalUpdate
	{
		// Token: 0x0600293D RID: 10557 RVA: 0x0000DF3B File Offset: 0x0000C13B
		public void Initialize()
		{
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x0000DF3D File Offset: 0x0000C13D
		public void Dispose()
		{
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x0000DF3F File Offset: 0x0000C13F
		private void OnAskButtonSelected()
		{
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x0000DF41 File Offset: 0x0000C141
		public void Show()
		{
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x0000DF43 File Offset: 0x0000C143
		public void Hide()
		{
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x0000DF45 File Offset: 0x0000C145
		private void RefreshView()
		{
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x0000DF47 File Offset: 0x0000C147
		public void IntervalUpdate()
		{
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x0000DF49 File Offset: 0x0000C149
		private void SetTimeText(long remainingSeconds)
		{
		}

		// Token: 0x04001602 RID: 5634
		[SerializeField]
		private Button _askButton;

		// Token: 0x04001603 RID: 5635
		[SerializeField]
		private GameObject _buttonFrameContainer;

		// Token: 0x04001604 RID: 5636
		[SerializeField]
		private GameObject _requestContainer;

		// Token: 0x04001605 RID: 5637
		[SerializeField]
		private GameObject _requestDisabledContainer;

		// Token: 0x04001606 RID: 5638
		[SerializeField]
		private TMP_Text _remainingTimeText;

		// Token: 0x04001607 RID: 5639
		private TeamsService _teamsService;

		// Token: 0x04001608 RID: 5640
		private CollectionService _collectionService;

		// Token: 0x04001609 RID: 5641
		private TeamChatService _teamChatService;

		// Token: 0x0400160A RID: 5642
		private IPopUpService _popUpService;

		// Token: 0x0400160B RID: 5643
		private CustomUpdater _customUpdater;

		// Token: 0x0400160C RID: 5644
		private bool _canRequestCard;
	}
}
