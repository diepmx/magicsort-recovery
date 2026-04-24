using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.ChampionsLeague.UI.Leaderboard
{
	// Token: 0x02000AD9 RID: 2777
	public class TryShowChampionsLeagueLeaderboardPopupCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x06005DCE RID: 24014 RVA: 0x0001E7FD File Offset: 0x0001C9FD
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005DCF RID: 24015 RVA: 0x0001E7FF File Offset: 0x0001C9FF
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005DD0 RID: 24016 RVA: 0x0001E802 File Offset: 0x0001CA02
		private Task Open()
		{
			return null;
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x0001E805 File Offset: 0x0001CA05
		private bool CanShowPopup()
		{
			return false;
		}

		// Token: 0x06005DD2 RID: 24018 RVA: 0x0001E808 File Offset: 0x0001CA08
		private bool ShouldShowIncreaseLeaderboardAnimation()
		{
			return false;
		}

		// Token: 0x06005DD3 RID: 24019 RVA: 0x0001E80B File Offset: 0x0001CA0B
		public void Dispose()
		{
		}

		// Token: 0x06005DD4 RID: 24020 RVA: 0x0001E80D File Offset: 0x0001CA0D
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005DD5 RID: 24021 RVA: 0x0001E810 File Offset: 0x0001CA10
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06005DD6 RID: 24022 RVA: 0x0001E813 File Offset: 0x0001CA13
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06005DD7 RID: 24023 RVA: 0x0001E816 File Offset: 0x0001CA16
		// (set) Token: 0x06005DD8 RID: 24024 RVA: 0x0001E81E File Offset: 0x0001CA1E
		public bool IsShowed { get; private set; }

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06005DD9 RID: 24025 RVA: 0x0001E827 File Offset: 0x0001CA27
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040036B0 RID: 14000
		private ChampionsLeagueService _championsLeagueService;
	}
}
