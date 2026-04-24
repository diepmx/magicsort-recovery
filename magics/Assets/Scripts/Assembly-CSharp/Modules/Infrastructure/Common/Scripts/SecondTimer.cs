using System;
using Modules.Infrastructure.DI;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B8 RID: 440
	public class SecondTimer : ISecondUpdate
	{
		// Token: 0x06000ACC RID: 2764 RVA: 0x00004619 File Offset: 0x00002819
		public SecondTimer(CustomUpdater customUpdater)
		{
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00004621 File Offset: 0x00002821
		public void Start(Action onTimeIsUp, DateTime endTime)
		{
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00004623 File Offset: 0x00002823
		public void Cancel()
		{
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00004625 File Offset: 0x00002825
		private void Stop()
		{
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00004627 File Offset: 0x00002827
		public void SecondUpdate()
		{
		}

		// Token: 0x040005A8 RID: 1448
		private CustomUpdater _customUpdater;

		// Token: 0x040005A9 RID: 1449
		private Action _onTimeIsUp;

		// Token: 0x040005AA RID: 1450
		private DateTime _endTime;

		// Token: 0x040005AB RID: 1451
		private bool _isRunning;
	}
}
