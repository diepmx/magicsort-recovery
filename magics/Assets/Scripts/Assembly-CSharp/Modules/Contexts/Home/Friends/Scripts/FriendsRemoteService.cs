using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009EF RID: 2543
	public class FriendsRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060055F9 RID: 22009 RVA: 0x0001C300 File Offset: 0x0001A500
		public FriendsRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060055FA RID: 22010 RVA: 0x0001C308 File Offset: 0x0001A508
		public void Initialize()
		{
		}

		// Token: 0x060055FB RID: 22011 RVA: 0x0001C30A File Offset: 0x0001A50A
		public void Dispose()
		{
		}

		// Token: 0x060055FC RID: 22012 RVA: 0x0001C30C File Offset: 0x0001A50C
		public void CancelRequests()
		{
		}

		// Token: 0x060055FD RID: 22013 RVA: 0x0001C30E File Offset: 0x0001A50E
		public Task<ApiResponse<SendFriendRequestResponse>> SendFriendRequest(SendFriendRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x060055FE RID: 22014 RVA: 0x0001C311 File Offset: 0x0001A511
		public Task<ApiResponse<FriendRequestListResponse>> GetMyFriendRequests()
		{
			return null;
		}

		// Token: 0x060055FF RID: 22015 RVA: 0x0001C314 File Offset: 0x0001A514
		public Task<ApiResponse<FriendRequestListResponse>> GetMySentFriendRequests()
		{
			return null;
		}

		// Token: 0x06005600 RID: 22016 RVA: 0x0001C317 File Offset: 0x0001A517
		public Task<ApiResponse<FriendsWebResponse>> AnswerFriendRequest(AnswerFriendRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06005601 RID: 22017 RVA: 0x0001C31A File Offset: 0x0001A51A
		public Task<ApiResponse<FriendsWebResponse>> CancelFriendRequest(CancelFriendRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06005602 RID: 22018 RVA: 0x0001C31D File Offset: 0x0001A51D
		public Task<ApiResponse<FriendListResponse>> GetMyFriendList()
		{
			return null;
		}

		// Token: 0x06005603 RID: 22019 RVA: 0x0001C320 File Offset: 0x0001A520
		public Task<ApiResponse<FriendSuggestionsResponse>> GetFriendSuggestions()
		{
			return null;
		}

		// Token: 0x06005604 RID: 22020 RVA: 0x0001C323 File Offset: 0x0001A523
		public Task<ApiResponse<FriendsWebResponse>> DismissFriendSuggestion(DismissFriendSuggestionRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x0001C326 File Offset: 0x0001A526
		public Task<ApiResponse<FriendsWebResponse>> DeleteFriend(DeleteFriendRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06005606 RID: 22022 RVA: 0x0001C329 File Offset: 0x0001A529
		public Task<ApiResponse<AutoAddFacebookFriendsResponse>> AutoAddFacebookFriends(AutoAddFacebookFriendsRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06005607 RID: 22023 RVA: 0x0001C32C File Offset: 0x0001A52C
		public Task<ApiResponse<AutoAddFriendResponse>> AutoAddFriend(AutoAddFriendRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06005608 RID: 22024 RVA: 0x0001C32F File Offset: 0x0001A52F
		public Task<FriendProfileData> FindFriend(string publicId)
		{
			return null;
		}

		// Token: 0x04003151 RID: 12625
		private readonly HttpProxy _httpProxy;

		// Token: 0x04003152 RID: 12626
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003153 RID: 12627
		private CancellationTokenSource _cts;
	}
}
