using System;
using EasyButtons;
using Modules.Contexts.Home.MagicPass.Scripts;
using Modules.Contexts.Home.TeamArena;
using Modules.Contexts.Home.TeamArena.UI;
using Modules.Contexts.Home.Teams.Scripts.UI.Chat;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Infrastructure.Network.Socketv2;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000559 RID: 1369
	public class TeamChatController : MonoBehaviour
	{
		// Token: 0x06002946 RID: 10566 RVA: 0x0000DF53 File Offset: 0x0000C153
		public void Initialize()
		{
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x0000DF55 File Offset: 0x0000C155
		public void Dispose()
		{
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x0000DF57 File Offset: 0x0000C157
		public void Show()
		{
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x0000DF59 File Offset: 0x0000C159
		public void Hide()
		{
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x0000DF5B File Offset: 0x0000C15B
		public void MoveToBottom(float duration = 0f)
		{
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x0000DF5D File Offset: 0x0000C15D
		private void TeamChatRefreshStarted()
		{
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x0000DF5F File Offset: 0x0000C15F
		private void TeamChatUpdated()
		{
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x0000DF61 File Offset: 0x0000C161
		private void OnMessageReceived(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x0000DF63 File Offset: 0x0000C163
		private void OnChatButtonSelected()
		{
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x0000DF65 File Offset: 0x0000C165
		private void OnMessagesButtonSelected()
		{
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x0000DF67 File Offset: 0x0000C167
		private void OnTeamInfoButtonSelected()
		{
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x0000DF69 File Offset: 0x0000C169
		private void HelpMessageUpdated(TeamsChatMessageViewModel viewModel)
		{
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x0000DF6B File Offset: 0x0000C16B
		private void OnMessageRemoved(TeamsChatMessageViewModel viewModel)
		{
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x0000DF6D File Offset: 0x0000C16D
		private void OnSocketReconnecting()
		{
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x0000DF6F File Offset: 0x0000C16F
		private void OnSocketReconnected()
		{
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x0000DF71 File Offset: 0x0000C171
		private void OnScrollDragged()
		{
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x0000DF73 File Offset: 0x0000C173
		private void OnRequestCountUpdated()
		{
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x0000DF75 File Offset: 0x0000C175
		private void SetRequestCount()
		{
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x0000DF77 File Offset: 0x0000C177
		[Button]
		private void OnKeyboardHeightChanged(int heightPx)
		{
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x0000DF79 File Offset: 0x0000C179
		private void MoveContentByKeyboardIntersection(int keyboardHeight, float duration = 0f)
		{
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x0000DF7B File Offset: 0x0000C17B
		public bool ShowFirstAvailableInteractableMessageAbove()
		{
			return false;
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x0000DF7E File Offset: 0x0000C17E
		private void PlayIntroAnimByMessageId(string messageId, bool setDelay = false)
		{
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x0000DF80 File Offset: 0x0000C180
		private void OnApplicationFocus(bool hasFocus)
		{
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x0000DF82 File Offset: 0x0000C182
		public void SetupEmptyMessageForEvents()
		{
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x0000DF84 File Offset: 0x0000C184
		private void OnPageSelected(PageType pageType)
		{
		}

		// Token: 0x0400160D RID: 5645
		[SerializeField]
		private float _contentPlacementOffset;

		// Token: 0x0400160E RID: 5646
		[SerializeField]
		private TMP_Text _teamNameText;

		// Token: 0x0400160F RID: 5647
		[SerializeField]
		private SpriteRenderer _teamBadgeRenderer;

		// Token: 0x04001610 RID: 5648
		[SerializeField]
		private Button _teamInfoButton;

		// Token: 0x04001611 RID: 5649
		[SerializeField]
		private Button _chatButton;

		// Token: 0x04001612 RID: 5650
		[SerializeField]
		private Button _newMessageButton;

		// Token: 0x04001613 RID: 5651
		[SerializeField]
		private TeamChatInputController _chatInput;

		// Token: 0x04001614 RID: 5652
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001615 RID: 5653
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001616 RID: 5654
		[SerializeField]
		private TeamChatScrollViewAdapter _messageViewAdapter;

		// Token: 0x04001617 RID: 5655
		[SerializeField]
		private TeamChatCardRequestController _cardRequestController;

		// Token: 0x04001618 RID: 5656
		[SerializeField]
		private TeamsChatHelpRequestController _helpRequestController;

		// Token: 0x04001619 RID: 5657
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x0400161A RID: 5658
		[SerializeField]
		private TeamChatEventController _eventController;

		// Token: 0x0400161B RID: 5659
		[SerializeField]
		private GameObject _requestContainer;

		// Token: 0x0400161C RID: 5660
		[SerializeField]
		private TMP_Text _requestText;

		// Token: 0x0400161D RID: 5661
		[SerializeField]
		private GameObject _loadingIndicator;

		// Token: 0x0400161E RID: 5662
		[SerializeField]
		private TeamArenaInfoView _arenaInfoView;

		// Token: 0x0400161F RID: 5663
		private TeamsService _teamsService;

		// Token: 0x04001620 RID: 5664
		private TeamArenaService _teamArenaService;

		// Token: 0x04001621 RID: 5665
		private TeamChatService _chatService;

		// Token: 0x04001622 RID: 5666
		private WebSocketManager _webSocketManager;

		// Token: 0x04001623 RID: 5667
		private KeyboardService _keyboardService;

		// Token: 0x04001624 RID: 5668
		private MagicPassService _magicPassService;

		// Token: 0x04001625 RID: 5669
		private Camera _mainCam;

		// Token: 0x04001626 RID: 5670
		private Vector3 _defaultScrollPosition;

		// Token: 0x04001627 RID: 5671
		private bool _isShowed;
	}
}
