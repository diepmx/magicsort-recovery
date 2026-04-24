using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Snitch.Scripts
{
	// Token: 0x0200065A RID: 1626
	public class SnitchDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06003098 RID: 12440 RVA: 0x0001008C File Offset: 0x0000E28C
		public SnitchDataService(ISaveLoad<SnitchModel> saveLoad)
		{
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x00010094 File Offset: 0x0000E294
		public void Initialize()
		{
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x00010096 File Offset: 0x0000E296
		public void Dispose()
		{
		}

		// Token: 0x0600309B RID: 12443 RVA: 0x00010098 File Offset: 0x0000E298
		public void LateUpdate()
		{
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x0001009A File Offset: 0x0000E29A
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x0001009D File Offset: 0x0000E29D
		public void DataSynced()
		{
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x0001009F File Offset: 0x0000E29F
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000100A2 File Offset: 0x0000E2A2
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000100A5 File Offset: 0x0000E2A5
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000100A7 File Offset: 0x0000E2A7
		public void DeleteData()
		{
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000100A9 File Offset: 0x0000E2A9
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000100AB File Offset: 0x0000E2AB
		public void IncreaseProgress()
		{
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x000100AD File Offset: 0x0000E2AD
		public void ResetProgress()
		{
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000100AF File Offset: 0x0000E2AF
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x000100B2 File Offset: 0x0000E2B2
		public void SetLastSeenLobbyButtonProgress(int progress)
		{
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x000100B4 File Offset: 0x0000E2B4
		public int GetLastSeenLobbyButtonProgress()
		{
			return 0;
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x000100B7 File Offset: 0x0000E2B7
		public void MarkInfoPopUpAsIntroduced()
		{
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000100B9 File Offset: 0x0000E2B9
		public bool IsInfoPopUpIntroduced()
		{
			return false;
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x000100BC File Offset: 0x0000E2BC
		public void MarkLevelTutorialAsIntroduced()
		{
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x000100BE File Offset: 0x0000E2BE
		public bool IsLevelTutorialIntroduced()
		{
			return false;
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x000100C1 File Offset: 0x0000E2C1
		public void MarkEventShownInLifeTime()
		{
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x000100C3 File Offset: 0x0000E2C3
		public bool IsEventShownInLifeTime()
		{
			return false;
		}

		// Token: 0x04001BA2 RID: 7074
		private SnitchModel _model;

		// Token: 0x04001BA3 RID: 7075
		private ISaveLoad<SnitchModel> _saveLoad;

		// Token: 0x04001BA4 RID: 7076
		private bool _isMarkedForLateUpdate;

		// Token: 0x04001BA5 RID: 7077
		private bool _isDataChangedSinceLastSave;
	}
}
