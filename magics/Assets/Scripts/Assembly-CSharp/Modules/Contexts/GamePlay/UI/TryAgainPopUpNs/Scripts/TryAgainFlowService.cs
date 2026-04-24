using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D5 RID: 725
	public class TryAgainFlowService : IService, IInitializable, IDisposable
	{
		// Token: 0x06000D23 RID: 3363 RVA: 0x000051B9 File Offset: 0x000033B9
		public TryAgainFlowService(RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x000051C1 File Offset: 0x000033C1
		public void Initialize()
		{
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x000051C3 File Offset: 0x000033C3
		public void SkyJumpFallDown()
		{
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000051C5 File Offset: 0x000033C5
		public void SkyJumpWithStageFallDown()
		{
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x000051C7 File Offset: 0x000033C7
		public void TowerFallDown(int lastScoreBeforeFail)
		{
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x000051C9 File Offset: 0x000033C9
		public void BroomFallDown(int lastBroomScore)
		{
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x000051CB File Offset: 0x000033CB
		public void JetpackFallDown()
		{
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x000051CD File Offset: 0x000033CD
		public void JetpackWithStageFallDown()
		{
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x000051CF File Offset: 0x000033CF
		public void SetTryAgainOpenPlace(TryAgainPopupOpenPlace tryAgainPopupOpenPlace)
		{
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x000051D1 File Offset: 0x000033D1
		public void Execute()
		{
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x000051D3 File Offset: 0x000033D3
		private Task ExecuteAsync(List<ITryAgainCommand> commands)
		{
			return null;
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x000051D6 File Offset: 0x000033D6
		public void Clear()
		{
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000051D8 File Offset: 0x000033D8
		public void Dispose()
		{
		}

		// Token: 0x04000620 RID: 1568
		private CancellationTokenSource _cancellationTokenSource;

		// Token: 0x04000621 RID: 1569
		private List<ITryAgainCommand> _preTryAgainCommands;

		// Token: 0x04000622 RID: 1570
		private TryAgainPopupOpenPlace _tryAgainPopupOpenPlace;

		// Token: 0x04000623 RID: 1571
		private RemoteConfigs _remoteConfigs;
	}
}
