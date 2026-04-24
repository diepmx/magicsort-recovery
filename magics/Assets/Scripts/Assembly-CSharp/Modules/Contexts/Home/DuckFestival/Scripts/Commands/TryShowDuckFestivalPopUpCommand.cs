using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DuckFestival.Scripts.Commands
{
	// Token: 0x02000A48 RID: 2632
	public class TryShowDuckFestivalPopUpCommand : IHomeWelcomingSequenceCommand, ICommand, IReturnToHomeSequenceCommand
	{
		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06005946 RID: 22854 RVA: 0x0001D37E File Offset: 0x0001B57E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06005947 RID: 22855 RVA: 0x0001D381 File Offset: 0x0001B581
		// (set) Token: 0x06005948 RID: 22856 RVA: 0x0001D389 File Offset: 0x0001B589
		public bool IsShowed { get; private set; }

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06005949 RID: 22857 RVA: 0x0001D392 File Offset: 0x0001B592
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600594A RID: 22858 RVA: 0x0001D395 File Offset: 0x0001B595
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600594B RID: 22859 RVA: 0x0001D398 File Offset: 0x0001B598
		public void Dispose()
		{
		}

		// Token: 0x0600594C RID: 22860 RVA: 0x0001D39A File Offset: 0x0001B59A
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x0600594D RID: 22861 RVA: 0x0001D39C File Offset: 0x0001B59C
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600594E RID: 22862 RVA: 0x0001D39E File Offset: 0x0001B59E
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600594F RID: 22863 RVA: 0x0001D3A1 File Offset: 0x0001B5A1
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0400334A RID: 13130
		private DuckFestivalService _duckFestivalService;
	}
}
