using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.ChampionsLeague.UI.Join
{
	// Token: 0x02000ADA RID: 2778
	public class TryShowChampionsLeagueJoinPopupCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x06005DDB RID: 24027 RVA: 0x0001E832 File Offset: 0x0001CA32
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005DDC RID: 24028 RVA: 0x0001E834 File Offset: 0x0001CA34
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005DDD RID: 24029 RVA: 0x0001E837 File Offset: 0x0001CA37
		private Task Open()
		{
			return null;
		}

		// Token: 0x06005DDE RID: 24030 RVA: 0x0001E83A File Offset: 0x0001CA3A
		private bool CanShowPopup()
		{
			return false;
		}

		// Token: 0x06005DDF RID: 24031 RVA: 0x0001E83D File Offset: 0x0001CA3D
		public void Dispose()
		{
		}

		// Token: 0x06005DE0 RID: 24032 RVA: 0x0001E83F File Offset: 0x0001CA3F
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005DE1 RID: 24033 RVA: 0x0001E842 File Offset: 0x0001CA42
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06005DE2 RID: 24034 RVA: 0x0001E845 File Offset: 0x0001CA45
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06005DE3 RID: 24035 RVA: 0x0001E848 File Offset: 0x0001CA48
		// (set) Token: 0x06005DE4 RID: 24036 RVA: 0x0001E850 File Offset: 0x0001CA50
		public bool IsShowed { get; private set; }

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06005DE5 RID: 24037 RVA: 0x0001E859 File Offset: 0x0001CA59
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040036B2 RID: 14002
		private ChampionsLeagueService _championsLeagueService;
	}
}
