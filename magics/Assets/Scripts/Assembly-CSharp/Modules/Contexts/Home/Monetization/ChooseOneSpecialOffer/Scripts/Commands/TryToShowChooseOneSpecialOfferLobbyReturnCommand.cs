using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.Commands
{
	// Token: 0x02000837 RID: 2103
	public class TryToShowChooseOneSpecialOfferLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06004389 RID: 17289 RVA: 0x00016428 File Offset: 0x00014628
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x0600438A RID: 17290 RVA: 0x0001642B File Offset: 0x0001462B
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600438B RID: 17291 RVA: 0x0001642E File Offset: 0x0001462E
		// (set) Token: 0x0600438C RID: 17292 RVA: 0x00016436 File Offset: 0x00014636
		public bool IsShowed { get; private set; }

		// Token: 0x0600438D RID: 17293 RVA: 0x0001643F File Offset: 0x0001463F
		public TryToShowChooseOneSpecialOfferLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x0600438E RID: 17294 RVA: 0x00016447 File Offset: 0x00014647
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x00016449 File Offset: 0x00014649
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x0001644C File Offset: 0x0001464C
		public void Dispose()
		{
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x0001644E File Offset: 0x0001464E
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004392 RID: 17298 RVA: 0x00016451 File Offset: 0x00014651
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04002672 RID: 9842
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
