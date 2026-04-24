using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.Commands
{
	// Token: 0x02000789 RID: 1929
	public class TryToShowWatchAndWinLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x00014099 File Offset: 0x00012299
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06003CE9 RID: 15593 RVA: 0x0001409C File Offset: 0x0001229C
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06003CEA RID: 15594 RVA: 0x0001409F File Offset: 0x0001229F
		// (set) Token: 0x06003CEB RID: 15595 RVA: 0x000140A7 File Offset: 0x000122A7
		public bool IsShowed { get; private set; }

		// Token: 0x06003CEC RID: 15596 RVA: 0x000140B0 File Offset: 0x000122B0
		public TryToShowWatchAndWinLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x000140B8 File Offset: 0x000122B8
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x000140BA File Offset: 0x000122BA
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x000140BD File Offset: 0x000122BD
		public void Dispose()
		{
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x000140BF File Offset: 0x000122BF
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x000140C2 File Offset: 0x000122C2
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040022EC RID: 8940
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
