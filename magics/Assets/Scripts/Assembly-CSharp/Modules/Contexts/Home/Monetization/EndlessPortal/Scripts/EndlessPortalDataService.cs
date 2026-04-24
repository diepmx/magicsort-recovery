using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F6 RID: 2038
	public class EndlessPortalDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x060040D3 RID: 16595 RVA: 0x000154D9 File Offset: 0x000136D9
		public EndlessPortalDataService(ISaveLoad<EndlessPortalDataModel> saveLoad)
		{
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x000154E1 File Offset: 0x000136E1
		public void Initialize()
		{
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x000154E3 File Offset: 0x000136E3
		public void Dispose()
		{
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x000154E5 File Offset: 0x000136E5
		public void LateUpdate()
		{
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x000154E7 File Offset: 0x000136E7
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x000154EA File Offset: 0x000136EA
		public void DataSynced()
		{
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x000154EC File Offset: 0x000136EC
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x000154EF File Offset: 0x000136EF
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x000154F2 File Offset: 0x000136F2
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060040DC RID: 16604 RVA: 0x000154F4 File Offset: 0x000136F4
		public void DeleteData()
		{
		}

		// Token: 0x060040DD RID: 16605 RVA: 0x000154F6 File Offset: 0x000136F6
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x000154F8 File Offset: 0x000136F8
		public int GetCurrentStepIndex()
		{
			return 0;
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x000154FB File Offset: 0x000136FB
		public void SetCurrentStepIndex(int index)
		{
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x000154FD File Offset: 0x000136FD
		public EndlessPortalResponse GetCachedBackendResponse()
		{
			return null;
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x00015500 File Offset: 0x00013700
		public void CacheBackendResponse(EndlessPortalResponse responseData)
		{
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x00015502 File Offset: 0x00013702
		public void SetForceShownAtEventStart(bool value)
		{
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x00015504 File Offset: 0x00013704
		public bool GetForceShownAtEventStart()
		{
			return false;
		}

		// Token: 0x040024EF RID: 9455
		private readonly ISaveLoad<EndlessPortalDataModel> _saveLoad;

		// Token: 0x040024F0 RID: 9456
		private EndlessPortalDataModel _model;

		// Token: 0x040024F1 RID: 9457
		private bool _isMarkedForLateUpdate;

		// Token: 0x040024F2 RID: 9458
		private bool _isDataChangedSinceLastSave;
	}
}
