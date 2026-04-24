using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.Social;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009F2 RID: 2546
	public class FriendsService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable, IIntervalUpdate
	{
		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x0600560D RID: 22029 RVA: 0x0001C34C File Offset: 0x0001A54C
		// (set) Token: 0x0600560E RID: 22030 RVA: 0x0001C354 File Offset: 0x0001A554
		public bool ShouldShowNavBarNotif { get; private set; }

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x0600560F RID: 22031 RVA: 0x0001C35D File Offset: 0x0001A55D
		// (set) Token: 0x06005610 RID: 22032 RVA: 0x0001C365 File Offset: 0x0001A565
		public FriendsServiceStatus Status { get; private set; }

		// Token: 0x06005611 RID: 22033 RVA: 0x0001C36E File Offset: 0x0001A56E
		public FriendsService(IPlayerService playerService, FriendsRemoteService remoteService, FriendsDataService dataService, RemoteConfigs remoteConfigs, FacebookLoginService facebookLoginService, RewardService rewardService, ProfileSpriteCacheService profileSpriteCacheService, CustomUpdater customUpdater)
		{
		}

		// Token: 0x06005612 RID: 22034 RVA: 0x0001C376 File Offset: 0x0001A576
		public void Initialize()
		{
		}

		// Token: 0x06005613 RID: 22035 RVA: 0x0001C378 File Offset: 0x0001A578
		public void InitializeData()
		{
		}

		// Token: 0x06005614 RID: 22036 RVA: 0x0001C37A File Offset: 0x0001A57A
		private void RequestProfileImages()
		{
		}

		// Token: 0x06005615 RID: 22037 RVA: 0x0001C37C File Offset: 0x0001A57C
		public void Dispose()
		{
		}

		// Token: 0x06005616 RID: 22038 RVA: 0x0001C37E File Offset: 0x0001A57E
		public void IntervalUpdate()
		{
		}

		// Token: 0x06005617 RID: 22039 RVA: 0x0001C380 File Offset: 0x0001A580
		private void OnLevelWin()
		{
		}

		// Token: 0x06005618 RID: 22040 RVA: 0x0001C382 File Offset: 0x0001A582
		private void OnFacebookFriendsFetched()
		{
		}

		// Token: 0x06005619 RID: 22041 RVA: 0x0001C384 File Offset: 0x0001A584
		private void OnFacebookStateChanged()
		{
		}

		// Token: 0x0600561A RID: 22042 RVA: 0x0001C386 File Offset: 0x0001A586
		public bool IsEnabled()
		{
			return false;
		}

		// Token: 0x0600561B RID: 22043 RVA: 0x0001C389 File Offset: 0x0001A589
		public List<FriendElementViewModel> GetFriends()
		{
			return null;
		}

		// Token: 0x0600561C RID: 22044 RVA: 0x0001C38C File Offset: 0x0001A58C
		public FriendElementViewModel GetFriend(string publicId)
		{
			return null;
		}

		// Token: 0x0600561D RID: 22045 RVA: 0x0001C38F File Offset: 0x0001A58F
		public List<FriendRequestElementViewModel> GetIncomingFriendRequests()
		{
			return null;
		}

		// Token: 0x0600561E RID: 22046 RVA: 0x0001C392 File Offset: 0x0001A592
		private Task RefreshAll()
		{
			return null;
		}

		// Token: 0x0600561F RID: 22047 RVA: 0x0001C395 File Offset: 0x0001A595
		private Task RefreshFriends()
		{
			return null;
		}

		// Token: 0x06005620 RID: 22048 RVA: 0x0001C398 File Offset: 0x0001A598
		private Task RefreshIncomingRequests()
		{
			return null;
		}

		// Token: 0x06005621 RID: 22049 RVA: 0x0001C39B File Offset: 0x0001A59B
		private Task RefreshOutgoingRequests()
		{
			return null;
		}

		// Token: 0x06005622 RID: 22050 RVA: 0x0001C39E File Offset: 0x0001A59E
		private Task RefreshFriendSuggestions()
		{
			return null;
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x0001C3A1 File Offset: 0x0001A5A1
		public Task<bool> SendFriendRequest(FriendUserViewModel user, string directory)
		{
			return null;
		}

		// Token: 0x06005624 RID: 22052 RVA: 0x0001C3A4 File Offset: 0x0001A5A4
		public void DismissFriendSuggestion(string publicId, bool notifyBackend = true)
		{
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x0001C3A6 File Offset: 0x0001A5A6
		private void SendDismissSuggestion(string publicId)
		{
		}

		// Token: 0x06005626 RID: 22054 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
		public Task<int> AnswerFriendRequest(string userPublicId, bool isAccepted)
		{
			return null;
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x0001C3AB File Offset: 0x0001A5AB
		public Task<bool> DeleteFriend(string publicId)
		{
			return null;
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x0001C3AE File Offset: 0x0001A5AE
		public Task<FriendUserViewModel> FindFriend(string publicId)
		{
			return null;
		}

		// Token: 0x06005629 RID: 22057 RVA: 0x0001C3B1 File Offset: 0x0001A5B1
		public bool IsMyFriend(string publicId)
		{
			return false;
		}

		// Token: 0x0600562A RID: 22058 RVA: 0x0001C3B4 File Offset: 0x0001A5B4
		public int GetFriendsCount()
		{
			return 0;
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x0001C3B7 File Offset: 0x0001A5B7
		public int GetRequestsCount()
		{
			return 0;
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x0001C3BA File Offset: 0x0001A5BA
		public bool HasAnyFriends()
		{
			return false;
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x0001C3BD File Offset: 0x0001A5BD
		public bool HasAnyRequests()
		{
			return false;
		}

		// Token: 0x0600562E RID: 22062 RVA: 0x0001C3C0 File Offset: 0x0001A5C0
		public bool HasUnseenRequests()
		{
			return false;
		}

		// Token: 0x0600562F RID: 22063 RVA: 0x0001C3C3 File Offset: 0x0001A5C3
		public bool IsFriendListFull()
		{
			return false;
		}

		// Token: 0x06005630 RID: 22064 RVA: 0x0001C3C6 File Offset: 0x0001A5C6
		private FriendElementViewModel MapFriend(FriendUserData data)
		{
			return null;
		}

		// Token: 0x06005631 RID: 22065 RVA: 0x0001C3C9 File Offset: 0x0001A5C9
		private FriendElementViewModel MapAutoAddedFriend(AutoAddedFriendData data)
		{
			return null;
		}

		// Token: 0x06005632 RID: 22066 RVA: 0x0001C3CC File Offset: 0x0001A5CC
		private FriendRequestElementViewModel MapRequest(FriendRequestData data)
		{
			return null;
		}

		// Token: 0x06005633 RID: 22067 RVA: 0x0001C3CF File Offset: 0x0001A5CF
		private FriendUserViewModel MapUser(string publicId, string userName, string avatarUrl, string avatarId, int progress, string frameId, string nameStyle, string teamName, string tokenId)
		{
			return null;
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x0001C3D2 File Offset: 0x0001A5D2
		private void RemoveFromFriends(string publicId)
		{
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x0001C3D4 File Offset: 0x0001A5D4
		private void UpdateFriends(FriendListResponse response)
		{
		}

		// Token: 0x06005636 RID: 22070 RVA: 0x0001C3D6 File Offset: 0x0001A5D6
		private void SortFriends()
		{
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		private void UpdateRequests(FriendRequestListResponse response, bool isIncoming)
		{
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x0001C3DA File Offset: 0x0001A5DA
		private FriendRequestElementViewModel RemoveIncomingFriendRequest(string publicId)
		{
			return null;
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x0001C3DD File Offset: 0x0001A5DD
		private void AddFriendFromRequest(FriendRequestElementViewModel vm)
		{
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x0001C3DF File Offset: 0x0001A5DF
		private FriendsConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x0600563B RID: 22075 RVA: 0x0001C3E2 File Offset: 0x0001A5E2
		public bool HasPendingRequest(string friendId)
		{
			return false;
		}

		// Token: 0x0600563C RID: 22076 RVA: 0x0001C3E5 File Offset: 0x0001A5E5
		private Task AutoAddFacebookFriends(List<string> facebookIds)
		{
			return null;
		}

		// Token: 0x0600563D RID: 22077 RVA: 0x0001C3E8 File Offset: 0x0001A5E8
		public List<IFriendScrollElementViewModel> GetFriendSuggestions()
		{
			return null;
		}

		// Token: 0x0600563E RID: 22078 RVA: 0x0001C3EB File Offset: 0x0001A5EB
		public bool HasAnySuggestions()
		{
			return false;
		}

		// Token: 0x0600563F RID: 22079 RVA: 0x0001C3EE File Offset: 0x0001A5EE
		private List<string> SanitizeFacebookIds(List<string> facebookIds)
		{
			return null;
		}

		// Token: 0x06005640 RID: 22080 RVA: 0x0001C3F1 File Offset: 0x0001A5F1
		public bool CanClaimSyncReward()
		{
			return false;
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x0001C3F4 File Offset: 0x0001A5F4
		public RewardModel GetSyncReward()
		{
			return null;
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x0001C3F7 File Offset: 0x0001A5F7
		private void InitializeFacebookSyncRewardClaimStatus()
		{
		}

		// Token: 0x06005643 RID: 22083 RVA: 0x0001C3F9 File Offset: 0x0001A5F9
		public void Refresh()
		{
		}

		// Token: 0x06005644 RID: 22084 RVA: 0x0001C3FB File Offset: 0x0001A5FB
		public bool GetFacebookFriendsEnabled()
		{
			return false;
		}

		// Token: 0x06005645 RID: 22085 RVA: 0x0001C3FE File Offset: 0x0001A5FE
		private void TryAddFriendsFromDeeplink()
		{
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x0001C400 File Offset: 0x0001A600
		private void RemoveFromIncomingRequests(FriendElementViewModel viewModel)
		{
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x0001C402 File Offset: 0x0001A602
		public bool HasIncomingRequest(string senderPublicId)
		{
			return false;
		}

		// Token: 0x06005648 RID: 22088 RVA: 0x0001C405 File Offset: 0x0001A605
		public void ResetNavBarNotif()
		{
		}

		// Token: 0x04003159 RID: 12633
		private readonly IPlayerService _playerService;

		// Token: 0x0400315A RID: 12634
		private readonly FriendsRemoteService _remoteService;

		// Token: 0x0400315B RID: 12635
		private readonly FriendsDataService _dataService;

		// Token: 0x0400315C RID: 12636
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x0400315D RID: 12637
		private readonly FacebookLoginService _facebookLoginService;

		// Token: 0x0400315E RID: 12638
		private readonly RewardService _rewardService;

		// Token: 0x0400315F RID: 12639
		private readonly ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04003160 RID: 12640
		private readonly CustomUpdater _customUpdater;

		// Token: 0x04003161 RID: 12641
		private List<FriendElementViewModel> _friends;

		// Token: 0x04003162 RID: 12642
		private List<FriendRequestElementViewModel> _incomingRequests;

		// Token: 0x04003163 RID: 12643
		private List<FriendRequestElementViewModel> _sentRequests;

		// Token: 0x04003164 RID: 12644
		private List<FriendSuggestionViewModel> _friendSuggestions;

		// Token: 0x04003165 RID: 12645
		private bool _shouldSyncRemote;

		// Token: 0x04003168 RID: 12648
		private const int SuggestionPageSize = 5;
	}
}
