using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.WheelOfFortune.Commands
{
	// Token: 0x020004C9 RID: 1225
	public class TryShowWheelOfFortuneCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x0000BEDE File Offset: 0x0000A0DE
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x0000BEE1 File Offset: 0x0000A0E1
		// (set) Token: 0x06002349 RID: 9033 RVA: 0x0000BEE9 File Offset: 0x0000A0E9
		public bool IsShowed { get; private set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x0000BEF2 File Offset: 0x0000A0F2
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x0000BEF5 File Offset: 0x0000A0F5
		public TryShowWheelOfFortuneCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x0000BEFD File Offset: 0x0000A0FD
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x0000BF00 File Offset: 0x0000A100
		public void Dispose()
		{
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x0000BF02 File Offset: 0x0000A102
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x0000BF04 File Offset: 0x0000A104
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x0000BF07 File Offset: 0x0000A107
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x0000BF0A File Offset: 0x0000A10A
		private bool ShouldShow()
		{
			return false;
		}

		// Token: 0x040012E0 RID: 4832
		private WheelOfFortuneService _wheelOfFortuneService;

		// Token: 0x040012E1 RID: 4833
		private readonly ReturnToHomeSequenceService _returnHomeService;

		// Token: 0x040012E2 RID: 4834
		private bool _isSkippable;
	}
}
