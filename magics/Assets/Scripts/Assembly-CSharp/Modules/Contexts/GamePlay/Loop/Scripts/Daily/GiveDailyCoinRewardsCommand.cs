using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x02000386 RID: 902
	public class GiveDailyCoinRewardsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x00006DDF File Offset: 0x00004FDF
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x00006DE2 File Offset: 0x00004FE2
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x00006DE5 File Offset: 0x00004FE5
		// (set) Token: 0x06001357 RID: 4951 RVA: 0x00006DED File Offset: 0x00004FED
		public bool IsShowed { get; private set; }

		// Token: 0x06001358 RID: 4952 RVA: 0x00006DF6 File Offset: 0x00004FF6
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00006DF8 File Offset: 0x00004FF8
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x00006DFB File Offset: 0x00004FFB
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00006DFE File Offset: 0x00004FFE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00006E01 File Offset: 0x00005001
		private Task GiveDailyLevelCoinReward()
		{
			return null;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00006E04 File Offset: 0x00005004
		public void Dispose()
		{
		}

		// Token: 0x04000A52 RID: 2642
		private CancellationToken _cancellationToken;

		// Token: 0x04000A53 RID: 2643
		private Tween _giveNextRewardTween;

		// Token: 0x04000A54 RID: 2644
		private LevelAndLevelConfigModel _lastWinLevelAndLevelConfigModel;
	}
}
