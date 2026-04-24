using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008E9 RID: 2281
	public class MagicPassDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x06004B3D RID: 19261 RVA: 0x00018B09 File Offset: 0x00016D09
		public MagicPassDataService(ISaveLoad<MagicPassModel> saveLoad)
		{
		}

		// Token: 0x06004B3E RID: 19262 RVA: 0x00018B11 File Offset: 0x00016D11
		public void Initialize()
		{
		}

		// Token: 0x06004B3F RID: 19263 RVA: 0x00018B13 File Offset: 0x00016D13
		public void Dispose()
		{
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x00018B15 File Offset: 0x00016D15
		public void StartNewEvent(MagicPassEventInfoResponse response)
		{
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x00018B17 File Offset: 0x00016D17
		public void ClearCache()
		{
		}

		// Token: 0x06004B42 RID: 19266 RVA: 0x00018B19 File Offset: 0x00016D19
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06004B43 RID: 19267 RVA: 0x00018B1C File Offset: 0x00016D1C
		public bool IsEventCached()
		{
			return false;
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x00018B1F File Offset: 0x00016D1F
		public MagicPassCacheModel GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x06004B45 RID: 19269 RVA: 0x00018B22 File Offset: 0x00016D22
		public void AddKey(int keyCount)
		{
		}

		// Token: 0x06004B46 RID: 19270 RVA: 0x00018B24 File Offset: 0x00016D24
		public int GetKeyCount()
		{
			return 0;
		}

		// Token: 0x06004B47 RID: 19271 RVA: 0x00018B27 File Offset: 0x00016D27
		public void SetLastSeenKeyCount(int count)
		{
		}

		// Token: 0x06004B48 RID: 19272 RVA: 0x00018B29 File Offset: 0x00016D29
		public int GetLastSeenKeyCount()
		{
			return 0;
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x00018B2C File Offset: 0x00016D2C
		public void SetLastCompletedStep(int step)
		{
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x00018B2E File Offset: 0x00016D2E
		public int GetLastCompletedStep()
		{
			return 0;
		}

		// Token: 0x06004B4B RID: 19275 RVA: 0x00018B31 File Offset: 0x00016D31
		public bool IsIntroduced()
		{
			return false;
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x00018B34 File Offset: 0x00016D34
		public void MarkAsIntroduced()
		{
		}

		// Token: 0x06004B4D RID: 19277 RVA: 0x00018B36 File Offset: 0x00016D36
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06004B4E RID: 19278 RVA: 0x00018B39 File Offset: 0x00016D39
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06004B4F RID: 19279 RVA: 0x00018B3B File Offset: 0x00016D3B
		public void SetFreeStepAsClaimed(int step)
		{
		}

		// Token: 0x06004B50 RID: 19280 RVA: 0x00018B3D File Offset: 0x00016D3D
		public bool IsFreeStepClaimed(int step)
		{
			return false;
		}

		// Token: 0x06004B51 RID: 19281 RVA: 0x00018B40 File Offset: 0x00016D40
		public List<int> GetClaimedFreeSteps()
		{
			return null;
		}

		// Token: 0x06004B52 RID: 19282 RVA: 0x00018B43 File Offset: 0x00016D43
		public void SetPaidStepAsClaimed(int step)
		{
		}

		// Token: 0x06004B53 RID: 19283 RVA: 0x00018B45 File Offset: 0x00016D45
		public bool IsPaidStepClaimed(int step)
		{
			return false;
		}

		// Token: 0x06004B54 RID: 19284 RVA: 0x00018B48 File Offset: 0x00016D48
		public List<int> GetClaimedPaidSteps()
		{
			return null;
		}

		// Token: 0x06004B55 RID: 19285 RVA: 0x00018B4B File Offset: 0x00016D4B
		public void MarkPassAsActivated()
		{
		}

		// Token: 0x06004B56 RID: 19286 RVA: 0x00018B4D File Offset: 0x00016D4D
		public bool IsPassActivated()
		{
			return false;
		}

		// Token: 0x06004B57 RID: 19287 RVA: 0x00018B50 File Offset: 0x00016D50
		public void MarkVaultAsClaimed()
		{
		}

		// Token: 0x06004B58 RID: 19288 RVA: 0x00018B52 File Offset: 0x00016D52
		public bool IsPlayOnActive()
		{
			return false;
		}

		// Token: 0x06004B59 RID: 19289 RVA: 0x00018B55 File Offset: 0x00016D55
		public void SetPlayOnActive(bool isActive)
		{
		}

		// Token: 0x06004B5A RID: 19290 RVA: 0x00018B57 File Offset: 0x00016D57
		public bool IsVaultClaimed()
		{
			return false;
		}

		// Token: 0x06004B5B RID: 19291 RVA: 0x00018B5A File Offset: 0x00016D5A
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06004B5C RID: 19292 RVA: 0x00018B5D File Offset: 0x00016D5D
		public bool IsClaimedLocally()
		{
			return false;
		}

		// Token: 0x06004B5D RID: 19293 RVA: 0x00018B60 File Offset: 0x00016D60
		public void MarkAsClaimedLocally()
		{
		}

		// Token: 0x06004B5E RID: 19294 RVA: 0x00018B62 File Offset: 0x00016D62
		public bool IsFinished()
		{
			return false;
		}

		// Token: 0x06004B5F RID: 19295 RVA: 0x00018B65 File Offset: 0x00016D65
		public void MarkAsFinished()
		{
		}

		// Token: 0x06004B60 RID: 19296 RVA: 0x00018B67 File Offset: 0x00016D67
		public int GetLastSeenLobbyButtonKeyCount()
		{
			return 0;
		}

		// Token: 0x06004B61 RID: 19297 RVA: 0x00018B6A File Offset: 0x00016D6A
		public void SetLastSeenLobbyButtonKeyCount(int keyCount)
		{
		}

		// Token: 0x06004B62 RID: 19298 RVA: 0x00018B6C File Offset: 0x00016D6C
		public void DeleteData()
		{
		}

		// Token: 0x06004B63 RID: 19299 RVA: 0x00018B6E File Offset: 0x00016D6E
		public void LateUpdate()
		{
		}

		// Token: 0x06004B64 RID: 19300 RVA: 0x00018B70 File Offset: 0x00016D70
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06004B65 RID: 19301 RVA: 0x00018B72 File Offset: 0x00016D72
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06004B66 RID: 19302 RVA: 0x00018B75 File Offset: 0x00016D75
		public void DataSynced()
		{
		}

		// Token: 0x06004B67 RID: 19303 RVA: 0x00018B77 File Offset: 0x00016D77
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06004B68 RID: 19304 RVA: 0x00018B7A File Offset: 0x00016D7A
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06004B69 RID: 19305 RVA: 0x00018B7D File Offset: 0x00016D7D
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06004B6A RID: 19306 RVA: 0x00018B7F File Offset: 0x00016D7F
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x00018B82 File Offset: 0x00016D82
		public void ResetProgress()
		{
		}

		// Token: 0x06004B6C RID: 19308 RVA: 0x00018B84 File Offset: 0x00016D84
		public void ClaimedTicket(string messageId)
		{
		}

		// Token: 0x06004B6D RID: 19309 RVA: 0x00018B86 File Offset: 0x00016D86
		public bool IsTicketClaimed(string messageId)
		{
			return false;
		}

		// Token: 0x06004B6E RID: 19310 RVA: 0x00018B89 File Offset: 0x00016D89
		public void ClearClaimedTickets()
		{
		}

		// Token: 0x06004B6F RID: 19311 RVA: 0x00018B8B File Offset: 0x00016D8B
		public List<MagicPassStepModel> GetSteps()
		{
			return null;
		}

		// Token: 0x04002B4C RID: 11084
		private MagicPassModel _model;

		// Token: 0x04002B4D RID: 11085
		private readonly ISaveLoad<MagicPassModel> _saveLoad;

		// Token: 0x04002B4E RID: 11086
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04002B4F RID: 11087
		private bool _isMarkedForLateUpdate;
	}
}
