using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000810 RID: 2064
	public class CompensationDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06004250 RID: 16976 RVA: 0x00015DD4 File Offset: 0x00013FD4
		public CompensationDataService(ISaveLoad<CompensationDataModel> saveLoad)
		{
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x00015DDC File Offset: 0x00013FDC
		public void Initialize()
		{
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x00015DDE File Offset: 0x00013FDE
		public void Dispose()
		{
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x00015DE0 File Offset: 0x00013FE0
		public void LateUpdate()
		{
		}

		// Token: 0x06004254 RID: 16980 RVA: 0x00015DE2 File Offset: 0x00013FE2
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06004255 RID: 16981 RVA: 0x00015DE5 File Offset: 0x00013FE5
		public void DataSynced()
		{
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x00015DE7 File Offset: 0x00013FE7
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06004257 RID: 16983 RVA: 0x00015DEA File Offset: 0x00013FEA
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x00015DED File Offset: 0x00013FED
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x00015DEF File Offset: 0x00013FEF
		public void DeleteData()
		{
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x00015DF1 File Offset: 0x00013FF1
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x00015DF3 File Offset: 0x00013FF3
		public bool HasCompensation()
		{
			return false;
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x00015DF6 File Offset: 0x00013FF6
		public bool HasCompensationToClaim()
		{
			return false;
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x00015DF9 File Offset: 0x00013FF9
		public CompensationPackage GetCompensationToClaim()
		{
			return null;
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x00015DFC File Offset: 0x00013FFC
		[CanBeNull]
		public CompensationPackage GetCompensationToSendClaimRequest()
		{
			return null;
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x00015DFF File Offset: 0x00013FFF
		public void AddCompensation(CompensationPackage compensation)
		{
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x00015E01 File Offset: 0x00014001
		public void RemoveCompensation()
		{
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x00015E03 File Offset: 0x00014003
		public void SetCompensationIsClaimed(bool isClaimed)
		{
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x00015E05 File Offset: 0x00014005
		public void AddPreviousCompensationId(string compensationId)
		{
		}

		// Token: 0x06004263 RID: 16995 RVA: 0x00015E07 File Offset: 0x00014007
		public bool ContainsPreviousCompensation(string compensationId)
		{
			return false;
		}

		// Token: 0x040025CD RID: 9677
		private readonly ISaveLoad<CompensationDataModel> _saveLoad;

		// Token: 0x040025CE RID: 9678
		private CompensationDataModel _model;

		// Token: 0x040025CF RID: 9679
		private bool _isMarkedForLateUpdate;

		// Token: 0x040025D0 RID: 9680
		private bool _isDataChangedSinceLastSave;
	}
}
