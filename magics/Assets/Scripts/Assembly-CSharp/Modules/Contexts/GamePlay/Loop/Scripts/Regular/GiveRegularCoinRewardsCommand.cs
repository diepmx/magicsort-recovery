using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000364 RID: 868
	public class GiveRegularCoinRewardsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x00006C01 File Offset: 0x00004E01
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x00006C04 File Offset: 0x00004E04
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x00006C07 File Offset: 0x00004E07
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x00006C0F File Offset: 0x00004E0F
		public bool IsShowed { get; private set; }

		// Token: 0x060012BF RID: 4799 RVA: 0x00006C18 File Offset: 0x00004E18
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00006C1A File Offset: 0x00004E1A
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00006C1D File Offset: 0x00004E1D
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00006C20 File Offset: 0x00004E20
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00006C23 File Offset: 0x00004E23
		private Task GiveRegularLevelCoinReward()
		{
			return null;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00006C26 File Offset: 0x00004E26
		public void Dispose()
		{
		}

		// Token: 0x04000A31 RID: 2609
		private CancellationToken _cancellationToken;

		// Token: 0x04000A32 RID: 2610
		private Tween _giveNextRewardTween;
	}
}
