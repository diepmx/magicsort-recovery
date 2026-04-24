using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200057D RID: 1405
	public class TeamLeavePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002A6C RID: 10860 RVA: 0x0000E2FB File Offset: 0x0000C4FB
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x0000E2FD File Offset: 0x0000C4FD
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x0000E300 File Offset: 0x0000C500
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x0000E303 File Offset: 0x0000C503
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x0000E306 File Offset: 0x0000C506
		private void Awake()
		{
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x0000E308 File Offset: 0x0000C508
		private void OnDestroy()
		{
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x0000E30A File Offset: 0x0000C50A
		private void OnLeaveButtonSelected()
		{
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x0000E30C File Offset: 0x0000C50C
		private void OnCancelButtonSelected()
		{
		}

		// Token: 0x04001724 RID: 5924
		[SerializeField]
		private Button _leaveButton;

		// Token: 0x04001725 RID: 5925
		[SerializeField]
		private Button _cancelButton;

		// Token: 0x04001726 RID: 5926
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x04001727 RID: 5927
		[SerializeField]
		private SpriteRenderer _teamBadge;

		// Token: 0x04001728 RID: 5928
		[SerializeField]
		private float _defaultHeight;

		// Token: 0x04001729 RID: 5929
		[SerializeField]
		private float _heightWithWarning;

		// Token: 0x0400172A RID: 5930
		[SerializeField]
		private GameObject _warningContainer;

		// Token: 0x0400172B RID: 5931
		[SerializeField]
		private TeamPopupHeightAdjuster _heightAdjuster;

		// Token: 0x0400172C RID: 5932
		private TeamLeavePopupArguments _args;
	}
}
