using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.Commands
{
	// Token: 0x020007DE RID: 2014
	public class TryToShowNoAdsOfferLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x00015205 File Offset: 0x00013405
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06004047 RID: 16455 RVA: 0x00015208 File Offset: 0x00013408
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06004048 RID: 16456 RVA: 0x0001520B File Offset: 0x0001340B
		// (set) Token: 0x06004049 RID: 16457 RVA: 0x00015213 File Offset: 0x00013413
		public bool IsShowed { get; private set; }

		// Token: 0x0600404A RID: 16458 RVA: 0x0001521C File Offset: 0x0001341C
		public TryToShowNoAdsOfferLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x0600404B RID: 16459 RVA: 0x00015224 File Offset: 0x00013424
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600404C RID: 16460 RVA: 0x00015226 File Offset: 0x00013426
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x00015229 File Offset: 0x00013429
		public void Dispose()
		{
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x0001522B File Offset: 0x0001342B
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x0001522E File Offset: 0x0001342E
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040024A9 RID: 9385
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
