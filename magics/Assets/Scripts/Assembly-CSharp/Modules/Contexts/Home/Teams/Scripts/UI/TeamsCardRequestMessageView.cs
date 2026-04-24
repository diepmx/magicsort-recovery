using System;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000561 RID: 1377
	public class TeamsCardRequestMessageView : TeamMessageView
	{
		// Token: 0x06002995 RID: 10645 RVA: 0x0000E034 File Offset: 0x0000C234
		public override void SetMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x0000E036 File Offset: 0x0000C236
		public override void Recycle()
		{
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x0000E038 File Offset: 0x0000C238
		private void Awake()
		{
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x0000E03A File Offset: 0x0000C23A
		private void OnDestroy()
		{
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x0000E03C File Offset: 0x0000C23C
		private void OnEnable()
		{
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x0000E03E File Offset: 0x0000C23E
		private void OnDisable()
		{
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x0000E040 File Offset: 0x0000C240
		private void OnProfileInfoUpdated()
		{
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x0000E042 File Offset: 0x0000C242
		private void OnProfileButtonsSelected()
		{
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x0000E044 File Offset: 0x0000C244
		private void OnSendButtonSelected()
		{
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x0000E046 File Offset: 0x0000C246
		private void OnSendDisabledButtonSelected()
		{
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x0000E048 File Offset: 0x0000C248
		private void InitializeNameText()
		{
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x0000E04A File Offset: 0x0000C24A
		private void InitializeRemainingTimeText()
		{
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x0000E04C File Offset: 0x0000C24C
		private void InitializeSendingLimitText()
		{
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x0000E04E File Offset: 0x0000C24E
		private void InitializeHelpButtons()
		{
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x0000E050 File Offset: 0x0000C250
		private void OnCardInventoryUpdated()
		{
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x0000E052 File Offset: 0x0000C252
		private void OnSentCardCountUpdated()
		{
		}

		// Token: 0x04001648 RID: 5704
		[SerializeField]
		private TMP_Text _userNameText;

		// Token: 0x04001649 RID: 5705
		[SerializeField]
		private TMP_Text _remainingTimeText;

		// Token: 0x0400164A RID: 5706
		[SerializeField]
		private TMP_Text _dailyLimitText;

		// Token: 0x0400164B RID: 5707
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400164C RID: 5708
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x0400164D RID: 5709
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;

		// Token: 0x0400164E RID: 5710
		[SerializeField]
		private Button _sendButton;

		// Token: 0x0400164F RID: 5711
		[SerializeField]
		private Button _sendDisabledButton;

		// Token: 0x04001650 RID: 5712
		[SerializeField]
		private Button _profileButton;

		// Token: 0x04001651 RID: 5713
		[SerializeField]
		private CollectionCardView _collectionCardView;

		// Token: 0x04001652 RID: 5714
		private TeamsChatMessageViewModel _viewModel;

		// Token: 0x04001653 RID: 5715
		private CollectionService _collectionService;

		// Token: 0x04001654 RID: 5716
		private TeamsService _teamsService;

		// Token: 0x04001655 RID: 5717
		private const float MaxNameWidth = 3f;
	}
}
