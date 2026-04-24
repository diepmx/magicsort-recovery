using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000570 RID: 1392
	public class TeamBanPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002A06 RID: 10758 RVA: 0x0000E18E File Offset: 0x0000C38E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x0000E190 File Offset: 0x0000C390
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x0000E193 File Offset: 0x0000C393
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x0000E196 File Offset: 0x0000C396
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x0000E199 File Offset: 0x0000C399
		private void Awake()
		{
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x0000E19B File Offset: 0x0000C39B
		private void OnDestroy()
		{
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x0000E19D File Offset: 0x0000C39D
		private void OnKickButtonSelected()
		{
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x0000E19F File Offset: 0x0000C39F
		private void OnCancelButtonSelected()
		{
		}

		// Token: 0x040016B4 RID: 5812
		[SerializeField]
		private Button _kickButton;

		// Token: 0x040016B5 RID: 5813
		[SerializeField]
		private Button _cancelButton;

		// Token: 0x040016B6 RID: 5814
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x040016B7 RID: 5815
		[SerializeField]
		private TMP_Text _sureText;

		// Token: 0x040016B8 RID: 5816
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x040016B9 RID: 5817
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x040016BA RID: 5818
		private string _kickMemberId;

		// Token: 0x040016BB RID: 5819
		private TaskCompletionSource<bool> _tcs;
	}
}
