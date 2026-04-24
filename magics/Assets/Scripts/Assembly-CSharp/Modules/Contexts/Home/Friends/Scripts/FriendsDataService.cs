using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009D9 RID: 2521
	public class FriendsDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x0600554B RID: 21835 RVA: 0x0001BDA0 File Offset: 0x00019FA0
		public FriendsDataService(SaveLoad<FriendsModel> saveLoad, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x0600554C RID: 21836 RVA: 0x0001BDA8 File Offset: 0x00019FA8
		public void Initialize()
		{
		}

		// Token: 0x0600554D RID: 21837 RVA: 0x0001BDAA File Offset: 0x00019FAA
		public void Dispose()
		{
		}

		// Token: 0x0600554E RID: 21838 RVA: 0x0001BDAC File Offset: 0x00019FAC
		public void LateUpdate()
		{
		}

		// Token: 0x0600554F RID: 21839 RVA: 0x0001BDAE File Offset: 0x00019FAE
		public void DeleteData()
		{
		}

		// Token: 0x06005550 RID: 21840 RVA: 0x0001BDB0 File Offset: 0x00019FB0
		public void UpdateIncomingRequests(List<FriendRequestElementViewModel> incomingRequests)
		{
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x0001BDB2 File Offset: 0x00019FB2
		public bool GetDidClaimSyncReward()
		{
			return false;
		}

		// Token: 0x06005552 RID: 21842 RVA: 0x0001BDB5 File Offset: 0x00019FB5
		public void SetDidClaimSyncReward(bool value)
		{
		}

		// Token: 0x06005553 RID: 21843 RVA: 0x0001BDB7 File Offset: 0x00019FB7
		private void MarkForLateUpdate(bool shouldSyncWithBackend = false)
		{
		}

		// Token: 0x06005554 RID: 21844 RVA: 0x0001BDB9 File Offset: 0x00019FB9
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06005555 RID: 21845 RVA: 0x0001BDBC File Offset: 0x00019FBC
		public void DataSynced()
		{
		}

		// Token: 0x06005556 RID: 21846 RVA: 0x0001BDBE File Offset: 0x00019FBE
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06005557 RID: 21847 RVA: 0x0001BDC1 File Offset: 0x00019FC1
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06005558 RID: 21848 RVA: 0x0001BDC4 File Offset: 0x00019FC4
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x04003100 RID: 12544
		private FriendsModel _model;

		// Token: 0x04003101 RID: 12545
		private ISaveLoad<FriendsModel> _saveLoad;

		// Token: 0x04003102 RID: 12546
		private bool _isMarkedForLateUpdate;

		// Token: 0x04003103 RID: 12547
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04003104 RID: 12548
		private readonly RemoteConfigs _remoteConfigs;
	}
}
