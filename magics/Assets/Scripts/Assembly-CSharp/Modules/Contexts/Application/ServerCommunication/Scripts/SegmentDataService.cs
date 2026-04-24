using System;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B6D RID: 2925
	public class SegmentDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable
	{
		// Token: 0x06006439 RID: 25657 RVA: 0x00020975 File Offset: 0x0001EB75
		public SegmentDataService(ISaveLoad<SegmentDataModel> saveLoad)
		{
		}

		// Token: 0x0600643A RID: 25658 RVA: 0x0002097D File Offset: 0x0001EB7D
		public void Initialize()
		{
		}

		// Token: 0x0600643B RID: 25659 RVA: 0x0002097F File Offset: 0x0001EB7F
		public void Dispose()
		{
		}

		// Token: 0x0600643C RID: 25660 RVA: 0x00020981 File Offset: 0x0001EB81
		public void LateUpdate()
		{
		}

		// Token: 0x0600643D RID: 25661 RVA: 0x00020983 File Offset: 0x0001EB83
		public void DeleteData()
		{
		}

		// Token: 0x0600643E RID: 25662 RVA: 0x00020985 File Offset: 0x0001EB85
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600643F RID: 25663 RVA: 0x00020987 File Offset: 0x0001EB87
		public void SetSegment(string segmentId)
		{
		}

		// Token: 0x06006440 RID: 25664 RVA: 0x00020989 File Offset: 0x0001EB89
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x04003A61 RID: 14945
		private readonly ISaveLoad<SegmentDataModel> _saveLoad;

		// Token: 0x04003A62 RID: 14946
		private SegmentDataModel _model;

		// Token: 0x04003A63 RID: 14947
		private bool _isMarkedForLateUpdate;
	}
}
