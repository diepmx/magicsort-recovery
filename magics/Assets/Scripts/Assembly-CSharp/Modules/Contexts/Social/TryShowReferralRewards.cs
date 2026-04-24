using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.Social;

namespace Modules.Contexts.Social
{
	// Token: 0x020002CC RID: 716
	public class TryShowReferralRewards : IHomeWelcomingSequenceCommand, ICommand, IReturnToHomeSequenceCommand
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x000050D0 File Offset: 0x000032D0
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x000050D8 File Offset: 0x000032D8
		public bool ShouldShowForce { get; private set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x000050E1 File Offset: 0x000032E1
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x000050E9 File Offset: 0x000032E9
		public bool IsShowed { get; private set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x000050F2 File Offset: 0x000032F2
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x000050F5 File Offset: 0x000032F5
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000050F7 File Offset: 0x000032F7
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x000050F9 File Offset: 0x000032F9
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000050FC File Offset: 0x000032FC
		public void Dispose()
		{
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x000050FE File Offset: 0x000032FE
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00005101 File Offset: 0x00003301
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00005104 File Offset: 0x00003304
		private Task ClaimReferralRewards()
		{
			return null;
		}

		// Token: 0x0400060C RID: 1548
		private ReferralService _referralService;

		// Token: 0x0400060D RID: 1549
		private RewardService _rewardService;
	}
}
