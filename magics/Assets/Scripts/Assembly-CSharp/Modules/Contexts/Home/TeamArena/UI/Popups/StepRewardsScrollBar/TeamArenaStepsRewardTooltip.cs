using System;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.StepRewardsScrollBar
{
	// Token: 0x0200060A RID: 1546
	public class TeamArenaStepsRewardTooltip : MonoBehaviour
	{
		// Token: 0x06002E89 RID: 11913 RVA: 0x0000F652 File Offset: 0x0000D852
		public void Show()
		{
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x0000F654 File Offset: 0x0000D854
		public void Hide()
		{
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x0000F656 File Offset: 0x0000D856
		private void OnEnable()
		{
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x0000F658 File Offset: 0x0000D858
		private void OnDisable()
		{
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x0000F65A File Offset: 0x0000D85A
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x0000F65C File Offset: 0x0000D85C
		private void PlayAnimation()
		{
		}

		// Token: 0x04001A4A RID: 6730
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001A4B RID: 6731
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001A4C RID: 6732
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001A4D RID: 6733
		[SerializeField]
		private TeamArenaStepRewardViewAdapter _stepsRewardViewAdapter;

		// Token: 0x04001A4E RID: 6734
		[SerializeField]
		private Transform _container;

		// Token: 0x04001A4F RID: 6735
		[SerializeField]
		private ToolbarConfig _toolbarConfig;
	}
}
