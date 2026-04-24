using System;
using Modules.Infrastructure.DI;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B6 RID: 438
	public class NewSecondTimer : ISecondUpdate
	{
		// Token: 0x06000ABF RID: 2751 RVA: 0x000045F2 File Offset: 0x000027F2
		public NewSecondTimer(CustomUpdater customUpdater)
		{
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000045FA File Offset: 0x000027FA
		public void Start(Action onTimeIsUp, DateTime endTime)
		{
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x000045FC File Offset: 0x000027FC
		public void Cancel()
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000045FE File Offset: 0x000027FE
		private void Stop()
		{
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00004600 File Offset: 0x00002800
		public void SecondUpdate()
		{
		}

		// Token: 0x040005A3 RID: 1443
		private readonly CustomUpdater _customUpdater;

		// Token: 0x040005A4 RID: 1444
		private Action _onTimeIsUp;

		// Token: 0x040005A5 RID: 1445
		private DateTime _endTime;

		// Token: 0x040005A6 RID: 1446
		private bool _isRunning;
	}
}
