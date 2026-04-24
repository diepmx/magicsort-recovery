using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts.Login;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B7D RID: 2941
	public class SyncService : IService, IInitializable, IDisposable
	{
		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06006467 RID: 25703 RVA: 0x00020A4B File Offset: 0x0001EC4B
		// (set) Token: 0x06006468 RID: 25704 RVA: 0x00020A53 File Offset: 0x0001EC53
		public bool ShouldOverwriteDataFromRemote { get; private set; }

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06006469 RID: 25705 RVA: 0x00020A5C File Offset: 0x0001EC5C
		// (set) Token: 0x0600646A RID: 25706 RVA: 0x00020A64 File Offset: 0x0001EC64
		public bool InForceNameChangeState { get; private set; }

		// Token: 0x0600646B RID: 25707 RVA: 0x00020A6D File Offset: 0x0001EC6D
		public SyncService(IPlayerService playerService, SegmentService segmentService, HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x0600646C RID: 25708 RVA: 0x00020A75 File Offset: 0x0001EC75
		public void Initialize()
		{
		}

		// Token: 0x0600646D RID: 25709 RVA: 0x00020A77 File Offset: 0x0001EC77
		public void Dispose()
		{
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x00020A79 File Offset: 0x0001EC79
		public Task<FacebookSyncResponse> SyncFacebookAsync(string facebookId, string facebookImageUrl, string facebookName, List<string> friendsList)
		{
			return null;
		}

		// Token: 0x0600646F RID: 25711 RVA: 0x00020A7C File Offset: 0x0001EC7C
		public Task<ApiResponse<AppleSyncResponse>> SyncAppleAsync(string appleId)
		{
			return null;
		}

		// Token: 0x06006470 RID: 25712 RVA: 0x00020A7F File Offset: 0x0001EC7F
		public Task<bool> ChangeProfileInfo(ProfileInfo profileInfo)
		{
			return null;
		}

		// Token: 0x06006471 RID: 25713 RVA: 0x00020A82 File Offset: 0x0001EC82
		public Task TryLoadDataFromRemote(int progress)
		{
			return null;
		}

		// Token: 0x06006472 RID: 25714 RVA: 0x00020A85 File Offset: 0x0001EC85
		public Task<bool> TryLoadDataFromRemote(LoginResponse loginResponse)
		{
			return null;
		}

		// Token: 0x06006473 RID: 25715 RVA: 0x00020A88 File Offset: 0x0001EC88
		private void AckForceFetched()
		{
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x00020A8A File Offset: 0x0001EC8A
		private Task<bool> OverwriteDataFromRemote()
		{
			return null;
		}

		// Token: 0x06006475 RID: 25717 RVA: 0x00020A8D File Offset: 0x0001EC8D
		public Task<bool> TryOverwriteDataFromRemote()
		{
			return null;
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x00020A90 File Offset: 0x0001EC90
		public void TrySyncAllData(bool shouldFetchSegment = false)
		{
		}

		// Token: 0x06006477 RID: 25719 RVA: 0x00020A92 File Offset: 0x0001EC92
		private void StartSyncFlow(Dictionary<string, string> dataDictionary, bool shouldFetchSegment)
		{
		}

		// Token: 0x06006478 RID: 25720 RVA: 0x00020A94 File Offset: 0x0001EC94
		public void MarkDataAsSynced()
		{
		}

		// Token: 0x06006479 RID: 25721 RVA: 0x00020A96 File Offset: 0x0001EC96
		public void DeleteAllDataAsync()
		{
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x00020A98 File Offset: 0x0001EC98
		public void DeleteAllDataWithProdAsync()
		{
		}

		// Token: 0x0600647B RID: 25723 RVA: 0x00020A9A File Offset: 0x0001EC9A
		public bool ShouldShowProfileAlertView()
		{
			return false;
		}

		// Token: 0x0600647C RID: 25724 RVA: 0x00020A9D File Offset: 0x0001EC9D
		public bool ShouldShowProfileFingerView()
		{
			return false;
		}

		// Token: 0x0600647D RID: 25725 RVA: 0x00020AA0 File Offset: 0x0001ECA0
		public bool ShouldShowForceProfileNameChange()
		{
			return false;
		}

		// Token: 0x0600647E RID: 25726 RVA: 0x00020AA3 File Offset: 0x0001ECA3
		private bool IsNameChanged()
		{
			return false;
		}

		// Token: 0x0600647F RID: 25727 RVA: 0x00020AA6 File Offset: 0x0001ECA6
		private bool IsNameChangeClicked()
		{
			return false;
		}

		// Token: 0x06006480 RID: 25728 RVA: 0x00020AA9 File Offset: 0x0001ECA9
		public void MarkProfileOpened()
		{
		}

		// Token: 0x06006481 RID: 25729 RVA: 0x00020AAB File Offset: 0x0001ECAB
		public int GetProfileNameChangeForceCount()
		{
			return 0;
		}

		// Token: 0x06006482 RID: 25730 RVA: 0x00020AAE File Offset: 0x0001ECAE
		public void IncreaseProfileNameChangeForceCount()
		{
		}

		// Token: 0x06006483 RID: 25731 RVA: 0x00020AB0 File Offset: 0x0001ECB0
		public void SetInForceNameChangeState(bool inForceState)
		{
		}

		// Token: 0x04003A88 RID: 14984
		private List<ISyncable> _syncables;

		// Token: 0x04003A89 RID: 14985
		private SyncRemoteService _syncRemoteService;

		// Token: 0x04003A8A RID: 14986
		private IPlayerService _playerService;

		// Token: 0x04003A8B RID: 14987
		private SegmentService _segmentService;

		// Token: 0x04003A8C RID: 14988
		private SyncRequestModel _syncRequestModel;

		// Token: 0x04003A8D RID: 14989
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003A90 RID: 14992
		private Task<ApiResponse<GetDataResponse>> _getDataResponseTask;

		// Token: 0x04003A91 RID: 14993
		private ApiResponse<AppleSyncResponse> _appleSyncResponse;

		// Token: 0x04003A92 RID: 14994
		private const string _profileNameChangeClickedKey = "ProfileNameChangeClicked";

		// Token: 0x04003A93 RID: 14995
		private const string _profileNameChangeForceCountKey = "ProfileNameChangeForceCount";
	}
}
