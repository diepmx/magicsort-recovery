using System;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000562 RID: 1378
	public class TeamsChatHelpRequestController : MonoBehaviour, IIntervalUpdate
	{
		// Token: 0x060029A6 RID: 10662 RVA: 0x0000E05C File Offset: 0x0000C25C
		public void Initialize()
		{
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x0000E05E File Offset: 0x0000C25E
		public void Dispose()
		{
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x0000E060 File Offset: 0x0000C260
		public void Show()
		{
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x0000E062 File Offset: 0x0000C262
		public void Hide()
		{
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x0000E064 File Offset: 0x0000C264
		private void OnHelpButtonSelected()
		{
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x0000E066 File Offset: 0x0000C266
		public void IntervalUpdate()
		{
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x0000E068 File Offset: 0x0000C268
		private void RefreshView()
		{
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x0000E06A File Offset: 0x0000C26A
		private void SetTimeText(long remainingSeconds)
		{
		}

		// Token: 0x04001656 RID: 5718
		[SerializeField]
		private Button _helpButton;

		// Token: 0x04001657 RID: 5719
		[SerializeField]
		private GameObject _helpContainer;

		// Token: 0x04001658 RID: 5720
		[SerializeField]
		private GameObject _helpContainerDisabled;

		// Token: 0x04001659 RID: 5721
		[SerializeField]
		private TMP_Text _remainingTimeText;

		// Token: 0x0400165A RID: 5722
		private TeamsService _teamsService;

		// Token: 0x0400165B RID: 5723
		private TeamChatService _teamChatService;

		// Token: 0x0400165C RID: 5724
		private CustomUpdater _customUpdater;

		// Token: 0x0400165D RID: 5725
		private bool _canRequestHelp;
	}
}
