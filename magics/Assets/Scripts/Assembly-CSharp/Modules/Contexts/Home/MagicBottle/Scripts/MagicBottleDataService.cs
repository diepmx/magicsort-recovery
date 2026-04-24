using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicBottle.Scripts
{
	// Token: 0x02000940 RID: 2368
	public class MagicBottleDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06004EF2 RID: 20210 RVA: 0x00019C3B File Offset: 0x00017E3B
		public MagicBottleDataService(ISaveLoad<MagicBottleModel> saveLoad)
		{
		}

		// Token: 0x06004EF3 RID: 20211 RVA: 0x00019C43 File Offset: 0x00017E43
		public void Initialize()
		{
		}

		// Token: 0x06004EF4 RID: 20212 RVA: 0x00019C45 File Offset: 0x00017E45
		public void Dispose()
		{
		}

		// Token: 0x06004EF5 RID: 20213 RVA: 0x00019C47 File Offset: 0x00017E47
		public void LateUpdate()
		{
		}

		// Token: 0x06004EF6 RID: 20214 RVA: 0x00019C49 File Offset: 0x00017E49
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x00019C4C File Offset: 0x00017E4C
		public void DataSynced()
		{
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x00019C4E File Offset: 0x00017E4E
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x00019C51 File Offset: 0x00017E51
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x00019C54 File Offset: 0x00017E54
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x00019C56 File Offset: 0x00017E56
		public void DeleteData()
		{
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x00019C58 File Offset: 0x00017E58
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x00019C5A File Offset: 0x00017E5A
		public void IncreaseProgress()
		{
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x00019C5C File Offset: 0x00017E5C
		public void SetLastSeenLobbyButtonProgress(int progress)
		{
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x00019C5E File Offset: 0x00017E5E
		public int GetLastSeenLobbyButtonProgress()
		{
			return 0;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x00019C61 File Offset: 0x00017E61
		public void ResetProgress()
		{
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x00019C63 File Offset: 0x00017E63
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x00019C66 File Offset: 0x00017E66
		public void MarkInfoPopUpIntroduced()
		{
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x00019C68 File Offset: 0x00017E68
		public bool IsInfoPopUpIntroduced()
		{
			return false;
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x00019C6B File Offset: 0x00017E6B
		public void MarkEventShownInLifeTime()
		{
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x00019C6D File Offset: 0x00017E6D
		public bool IsEventShownInLifeTime()
		{
			return false;
		}

		// Token: 0x04002D74 RID: 11636
		private readonly ISaveLoad<MagicBottleModel> _saveLoad;

		// Token: 0x04002D75 RID: 11637
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002D76 RID: 11638
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04002D77 RID: 11639
		private MagicBottleModel _model;
	}
}
