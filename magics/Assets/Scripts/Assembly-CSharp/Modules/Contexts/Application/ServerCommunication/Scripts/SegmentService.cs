using System;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B71 RID: 2929
	public class SegmentService : IRestartableService, IService, IInitializable, IDisposable, IDeletable, ILateUpdate
	{
		// Token: 0x06006449 RID: 25673 RVA: 0x000209B0 File Offset: 0x0001EBB0
		public SegmentService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x0600644A RID: 25674 RVA: 0x000209B8 File Offset: 0x0001EBB8
		public void Initialize()
		{
		}

		// Token: 0x0600644B RID: 25675 RVA: 0x000209BA File Offset: 0x0001EBBA
		public void Dispose()
		{
		}

		// Token: 0x0600644C RID: 25676 RVA: 0x000209BC File Offset: 0x0001EBBC
		public void FetchSegment()
		{
		}

		// Token: 0x0600644D RID: 25677 RVA: 0x000209BE File Offset: 0x0001EBBE
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x0600644E RID: 25678 RVA: 0x000209C1 File Offset: 0x0001EBC1
		public void DeleteData()
		{
		}

		// Token: 0x0600644F RID: 25679 RVA: 0x000209C3 File Offset: 0x0001EBC3
		public void LateUpdate()
		{
		}

		// Token: 0x06006450 RID: 25680 RVA: 0x000209C5 File Offset: 0x0001EBC5
		public void ChangeUserSegment(string userType, string segment)
		{
		}

		// Token: 0x04003A6B RID: 14955
		private SegmentRemoteService _segmentRemoteService;

		// Token: 0x04003A6C RID: 14956
		private SegmentDataService _segmentDataService;

		// Token: 0x04003A6D RID: 14957
		private bool _isInitialized;
	}
}
