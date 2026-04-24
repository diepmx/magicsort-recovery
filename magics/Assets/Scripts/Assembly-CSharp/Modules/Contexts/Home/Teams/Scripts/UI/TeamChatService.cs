using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Socketv2;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000519 RID: 1305
	public class TeamChatService : IService, IInitializable, IDisposable, IIntervalUpdate, ILateLoginService, IRestartableService
	{
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x0000D2C7 File Offset: 0x0000B4C7
		// (set) Token: 0x060026F9 RID: 9977 RVA: 0x0000D2CF File Offset: 0x0000B4CF
		public bool IsRefreshing { get; private set; }

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060026FA RID: 9978 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		// (remove) Token: 0x060026FB RID: 9979 RVA: 0x0000D2DA File Offset: 0x0000B4DA
		public event Action OnTeamChatUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060026FC RID: 9980 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		// (remove) Token: 0x060026FD RID: 9981 RVA: 0x0000D2DE File Offset: 0x0000B4DE
		public event Action<TeamsChatMessageViewModel> OnMessageReceived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060026FE RID: 9982 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
		// (remove) Token: 0x060026FF RID: 9983 RVA: 0x0000D2E2 File Offset: 0x0000B4E2
		public event Action<TeamsChatMessageViewModel> OnMessageRemoved
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06002700 RID: 9984 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		// (remove) Token: 0x06002701 RID: 9985 RVA: 0x0000D2E6 File Offset: 0x0000B4E6
		public event Action<TeamsChatMessageViewModel> OnMessageSent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06002702 RID: 9986 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		// (remove) Token: 0x06002703 RID: 9987 RVA: 0x0000D2EA File Offset: 0x0000B4EA
		public event Action<string, string> OnCardSent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002704 RID: 9988 RVA: 0x0000D2EC File Offset: 0x0000B4EC
		// (remove) Token: 0x06002705 RID: 9989 RVA: 0x0000D2EE File Offset: 0x0000B4EE
		public event Action OnRefreshStarted
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x0000D2F0 File Offset: 0x0000B4F0
		public TeamChatService(TeamsService teamsService, TeamsRemoteService remoteService, WebSocketManager webSocketManager, BackendEnvironmentConfig backendEnvironmentConfig, IPlayerService playerService, ProfileSpriteCacheService profileSpriteCacheService, CustomUpdater customUpdater, CollectionService collectionService, RewardService rewardService, TeamsDataService dataService, MagicPassService magicPassService, InventoryService inventoryService)
		{
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		public void Initialize()
		{
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x0000D2FA File Offset: 0x0000B4FA
		public void Dispose()
		{
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x0000D2FC File Offset: 0x0000B4FC
		public void DisconnectFromChat()
		{
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x0000D2FE File Offset: 0x0000B4FE
		public void SendMessage(string content)
		{
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x0000D300 File Offset: 0x0000B500
		public List<TeamsChatMessageViewModel> GetChatHistory()
		{
			return null;
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x0000D303 File Offset: 0x0000B503
		public void SetReconnectingEnabled(bool enabled)
		{
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x0000D305 File Offset: 0x0000B505
		public void RequestHelp()
		{
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x0000D307 File Offset: 0x0000B507
		public bool SendCardRequest(string cardId)
		{
			return false;
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x0000D30A File Offset: 0x0000B50A
		public void SendCard(string cardId, string requestMessageId, string receiverId)
		{
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x0000D30C File Offset: 0x0000B50C
		private string SendMessage(TeamChatMessage message)
		{
			return null;
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x0000D30F File Offset: 0x0000B50F
		private Task RefreshChatAsync()
		{
			return null;
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x0000D312 File Offset: 0x0000B512
		private void RefreshChat()
		{
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x0000D314 File Offset: 0x0000B514
		private void InitializeChat(List<SocketMessage<TeamChatMessage>> history)
		{
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x0000D316 File Offset: 0x0000B516
		private void ProcessReceivedMessage(TeamsChatMessageViewModel viewModel, string messageId, bool fireEvent = true)
		{
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x0000D318 File Offset: 0x0000B518
		private void TryRemoveHelpMessageIfMaxedOut(TeamsChatMessageViewModel helpMessage)
		{
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x0000D31A File Offset: 0x0000B51A
		private void RemoveHelpRequestFromSameUser(TeamsChatMessageViewModel viewModel, bool fireEvent = true)
		{
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0000D31C File Offset: 0x0000B51C
		private void RemoveCardRequest(TeamsChatMessageViewModel cardSent, bool fireEvent = true)
		{
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x0000D31E File Offset: 0x0000B51E
		private void OnSocketOpened()
		{
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x0000D320 File Offset: 0x0000B520
		private void TeamChatMessageReceived(SocketMessage<TeamChatMessage> message)
		{
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0000D322 File Offset: 0x0000B522
		private void AddToPendingAcks(SocketMessage<TeamChatMessage> message)
		{
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x0000D324 File Offset: 0x0000B524
		private void RemoveFromPendingAcks(SocketMessage<TeamChatMessage> message)
		{
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x0000D326 File Offset: 0x0000B526
		private TeamsChatMessageViewModel GetViewModel(SocketMessage<TeamChatMessage> message)
		{
			return null;
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x0000D329 File Offset: 0x0000B529
		private void ReconnectToChat()
		{
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x0000D32B File Offset: 0x0000B52B
		public void SupportHelp(TeamsChatMessageViewModel viewModel)
		{
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0000D32D File Offset: 0x0000B52D
		public void SendMagicPassMessage()
		{
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x0000D32F File Offset: 0x0000B52F
		public int GetSupportableHelpCount()
		{
			return 0;
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x0000D332 File Offset: 0x0000B532
		public void IntervalUpdate()
		{
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0000D334 File Offset: 0x0000B534
		private void CheckSystemMessageForUserStateChange(TeamsChatMessageViewModel viewModel)
		{
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x0000D336 File Offset: 0x0000B536
		private void CacheMessage(int messageType, string context)
		{
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x0000D338 File Offset: 0x0000B538
		private void TrySendCachedMessage()
		{
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x0000D33A File Offset: 0x0000B53A
		private void ClearMessages()
		{
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x0000D33C File Offset: 0x0000B53C
		public int GetClaimableMagicTicketCount()
		{
			return 0;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0000D33F File Offset: 0x0000B53F
		public void MagicPassTicketClaimed(string messageId)
		{
		}

		// Token: 0x040014E4 RID: 5348
		private TeamsService _teamsService;

		// Token: 0x040014E5 RID: 5349
		private TeamsRemoteService _remoteService;

		// Token: 0x040014E6 RID: 5350
		private WebSocketManager _webSocketManager;

		// Token: 0x040014E7 RID: 5351
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040014E8 RID: 5352
		private IPlayerService _playerService;

		// Token: 0x040014E9 RID: 5353
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x040014EA RID: 5354
		private CustomUpdater _customUpdater;

		// Token: 0x040014EB RID: 5355
		private CollectionService _collectionService;

		// Token: 0x040014EC RID: 5356
		private RewardService _rewardService;

		// Token: 0x040014ED RID: 5357
		private TeamsDataService _teamsDataService;

		// Token: 0x040014EE RID: 5358
		private MagicPassService _magicPassService;

		// Token: 0x040014EF RID: 5359
		private InventoryService _inventoryService;

		// Token: 0x040014F1 RID: 5361
		private List<TeamsChatMessageViewModel> _chatHistory;

		// Token: 0x040014F2 RID: 5362
		private Dictionary<string, TeamsChatMessageViewModel> _helpMessages;

		// Token: 0x040014F3 RID: 5363
		private Dictionary<string, TeamsChatMessageViewModel> _cardRequests;

		// Token: 0x040014F4 RID: 5364
		private Dictionary<string, TeamsChatMessageViewModel> _magicPassMessages;

		// Token: 0x040014F5 RID: 5365
		private string _userPublicId;

		// Token: 0x040014F6 RID: 5366
		private long _sessionMessageOrder;

		// Token: 0x040014F7 RID: 5367
		private long _lastSentMessageOrder;

		// Token: 0x040014F8 RID: 5368
		private List<long> _pendingAcks;

		// Token: 0x040014F9 RID: 5369
		private DateTime _outOfOrderDetectionTime;

		// Token: 0x040014FA RID: 5370
		private bool _reconnectingEnabled;

		// Token: 0x040014FB RID: 5371
		private Dictionary<long, DateTime> _pendingMessageTimestamps;

		// Token: 0x040014FC RID: 5372
		private const float MessageAckTimeout = 5f;
	}
}
