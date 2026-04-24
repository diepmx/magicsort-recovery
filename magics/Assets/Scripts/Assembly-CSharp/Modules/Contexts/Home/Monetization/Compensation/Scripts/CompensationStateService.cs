using System;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x0200081A RID: 2074
	public class CompensationStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06004296 RID: 17046 RVA: 0x00015F57 File Offset: 0x00014157
		private CompensationService Service { get; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06004297 RID: 17047 RVA: 0x00015F5F File Offset: 0x0001415F
		private CompensationDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x00015F62 File Offset: 0x00014162
		public CompensationStateService(CompensationService service)
		{
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x00015F6A File Offset: 0x0001416A
		public void Initialize()
		{
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x00015F6C File Offset: 0x0001416C
		public void Dispose()
		{
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x00015F6E File Offset: 0x0001416E
		public void UpdateState()
		{
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x00029D84 File Offset: 0x00027F84
		private CompensationStateService.CompensationState GetState()
		{
			return CompensationStateService.CompensationState.AllClaimed;
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x00015F70 File Offset: 0x00014170
		public bool CanClaimReward()
		{
			return false;
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x00015F73 File Offset: 0x00014173
		public bool ShouldShowPopup()
		{
			return false;
		}

		// Token: 0x040025EA RID: 9706
		private CompensationStateService.CompensationState _lastState;

		// Token: 0x0200100A RID: 4106
		private enum CompensationState
		{
			// Token: 0x04004BB1 RID: 19377
			AllClaimed,
			// Token: 0x04004BB2 RID: 19378
			ShouldClaim
		}
	}
}
