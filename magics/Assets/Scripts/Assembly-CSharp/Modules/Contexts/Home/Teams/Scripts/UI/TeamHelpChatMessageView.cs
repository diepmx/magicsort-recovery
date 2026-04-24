using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200055F RID: 1375
	public class TeamHelpChatMessageView : TeamMessageView
	{
		// Token: 0x06002980 RID: 10624 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		public override void SetMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x0000DFF2 File Offset: 0x0000C1F2
		public override void Recycle()
		{
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		public override Task RefreshView()
		{
			return null;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x0000DFF7 File Offset: 0x0000C1F7
		private void Awake()
		{
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x0000DFF9 File Offset: 0x0000C1F9
		private void OnDestroy()
		{
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x0000DFFB File Offset: 0x0000C1FB
		private void OnProfileInfoUpdated()
		{
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x0000DFFD File Offset: 0x0000C1FD
		private void OnProfileButtonsSelected()
		{
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x0000DFFF File Offset: 0x0000C1FF
		private void OnHelpButtonSelected()
		{
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x0000E001 File Offset: 0x0000C201
		private void OnDisabledHelpButtonSelected()
		{
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x0000E003 File Offset: 0x0000C203
		private void InitializeNameText()
		{
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x0000E005 File Offset: 0x0000C205
		private int GetRequiredHelpCount(TeamsChatMessageViewModel viewModel)
		{
			return 0;
		}

		// Token: 0x04001638 RID: 5688
		[SerializeField]
		private TMP_Text _userNameText;

		// Token: 0x04001639 RID: 5689
		[SerializeField]
		private TMP_Text _progressText;

		// Token: 0x0400163A RID: 5690
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400163B RID: 5691
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x0400163C RID: 5692
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;

		// Token: 0x0400163D RID: 5693
		[SerializeField]
		private SpriteRenderer _fillRenderer;

		// Token: 0x0400163E RID: 5694
		[SerializeField]
		private float _fillMaxWidth;

		// Token: 0x0400163F RID: 5695
		[SerializeField]
		private Button _helpButton;

		// Token: 0x04001640 RID: 5696
		[SerializeField]
		private Button _helpButtonDisabled;

		// Token: 0x04001641 RID: 5697
		[SerializeField]
		private GameObject _helpContainer;

		// Token: 0x04001642 RID: 5698
		[SerializeField]
		private GameObject _helpBlocker;

		// Token: 0x04001643 RID: 5699
		[SerializeField]
		private Button _profileButton;

		// Token: 0x04001644 RID: 5700
		private TeamsChatMessageViewModel _viewModel;

		// Token: 0x04001645 RID: 5701
		private const float MaxNameWidth = 3f;
	}
}
