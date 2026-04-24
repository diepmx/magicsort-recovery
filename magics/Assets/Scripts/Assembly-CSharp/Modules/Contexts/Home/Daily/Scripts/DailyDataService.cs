using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B1F RID: 2847
	public class DailyDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06006217 RID: 25111 RVA: 0x00020052 File Offset: 0x0001E252
		public DailyDataService(ISaveLoad<DailyModel> saveLoad)
		{
		}

		// Token: 0x06006218 RID: 25112 RVA: 0x0002005A File Offset: 0x0001E25A
		public void Initialize()
		{
		}

		// Token: 0x06006219 RID: 25113 RVA: 0x0002005C File Offset: 0x0001E25C
		public void Dispose()
		{
		}

		// Token: 0x0600621A RID: 25114 RVA: 0x0002005E File Offset: 0x0001E25E
		public void LateUpdate()
		{
		}

		// Token: 0x0600621B RID: 25115 RVA: 0x00020060 File Offset: 0x0001E260
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x0600621C RID: 25116 RVA: 0x00020063 File Offset: 0x0001E263
		public void DataSynced()
		{
		}

		// Token: 0x0600621D RID: 25117 RVA: 0x00020065 File Offset: 0x0001E265
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600621E RID: 25118 RVA: 0x00020068 File Offset: 0x0001E268
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600621F RID: 25119 RVA: 0x0002006B File Offset: 0x0001E26B
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06006220 RID: 25120 RVA: 0x0002006D File Offset: 0x0001E26D
		public void DeleteData()
		{
		}

		// Token: 0x06006221 RID: 25121 RVA: 0x0002006F File Offset: 0x0001E26F
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06006222 RID: 25122 RVA: 0x00020071 File Offset: 0x0001E271
		public void RemoveOutdatedMonthsUpTo(DateTime dateTime)
		{
		}

		// Token: 0x06006223 RID: 25123 RVA: 0x00020073 File Offset: 0x0001E273
		public void RemoveAllSavedData()
		{
		}

		// Token: 0x06006224 RID: 25124 RVA: 0x00020075 File Offset: 0x0001E275
		public void AddMissingMonthModel(DateTime dateTime)
		{
		}

		// Token: 0x06006225 RID: 25125 RVA: 0x0002A96C File Offset: 0x00028B6C
		public DateTime GetMostRecentMonthDate()
		{
			return default(DateTime);
		}

		// Token: 0x06006226 RID: 25126 RVA: 0x00020077 File Offset: 0x0001E277
		public void ClaimDay(DateTime dateTime)
		{
		}

		// Token: 0x06006227 RID: 25127 RVA: 0x00020079 File Offset: 0x0001E279
		public void UnClaimDay(DateTime dateTime)
		{
		}

		// Token: 0x06006228 RID: 25128 RVA: 0x0002007B File Offset: 0x0001E27B
		public bool IsDayClaimed(DateTime dateTime)
		{
			return false;
		}

		// Token: 0x06006229 RID: 25129 RVA: 0x0002007E File Offset: 0x0001E27E
		public void UnlockDay(DateTime dateTime)
		{
		}

		// Token: 0x0600622A RID: 25130 RVA: 0x00020080 File Offset: 0x0001E280
		public void UnlockAllDays()
		{
		}

		// Token: 0x0600622B RID: 25131 RVA: 0x00020082 File Offset: 0x0001E282
		public bool IsDayUnlocked(DateTime dateTime)
		{
			return false;
		}

		// Token: 0x0600622C RID: 25132 RVA: 0x00020085 File Offset: 0x0001E285
		private int MarkDay(int bitmask, int day)
		{
			return 0;
		}

		// Token: 0x0600622D RID: 25133 RVA: 0x00020088 File Offset: 0x0001E288
		private int UnMarkDay(int bitmask, int day)
		{
			return 0;
		}

		// Token: 0x0600622E RID: 25134 RVA: 0x0002008B File Offset: 0x0001E28B
		private bool IsDayMarked(int bitmask, int day)
		{
			return false;
		}

		// Token: 0x0600622F RID: 25135 RVA: 0x0002008E File Offset: 0x0001E28E
		public bool DidTutorialLevelPlay()
		{
			return false;
		}

		// Token: 0x06006230 RID: 25136 RVA: 0x00020091 File Offset: 0x0001E291
		public void SetTutorialLevelPlayed()
		{
		}

		// Token: 0x06006231 RID: 25137 RVA: 0x00020093 File Offset: 0x0001E293
		public bool IsDailyIntroduced()
		{
			return false;
		}

		// Token: 0x06006232 RID: 25138 RVA: 0x00020096 File Offset: 0x0001E296
		public void SetDailyIntroduced()
		{
		}

		// Token: 0x040038A5 RID: 14501
		private readonly ISaveLoad<DailyModel> _saveLoad;

		// Token: 0x040038A6 RID: 14502
		private bool _isMarkedForLateUpdate;

		// Token: 0x040038A7 RID: 14503
		private bool _isDataChangedSinceLastSave;

		// Token: 0x040038A8 RID: 14504
		private DailyModel _model;
	}
}
