using System;
using Modules.Contexts.Home.BroomStreak.Scripts.UI;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby;
using Modules.Contexts.Home.JetpackRace.Scripts.UI;
using Modules.Contexts.Home.MagicBottle.Scripts.UI;
using Modules.Contexts.Home.MagicPass.Scripts.UI;
using Modules.Contexts.Home.MagicStreakGAE.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.LobbyButton;
using Modules.Contexts.Home.MiniGame.Scripts.UI;
using Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI;
using Modules.Contexts.Home.SkyJump.Scripts.UI;
using Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI;
using Modules.Contexts.Home.Snitch.Scripts.UI;
using Modules.Contexts.Home.TeamArena.UI.Lobby;
using Modules.Contexts.Home.TeamQuest.Scripts.UI.LobbyButton;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Contexts.Home.WheelOfFortune.UI;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI.Install;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Common.Scripts
{
	// Token: 0x02000A67 RID: 2663
	public class HomeContextInstaller : MonoInstaller
	{
		// Token: 0x06005A51 RID: 23121 RVA: 0x0001D8DF File Offset: 0x0001BADF
		public override void Install()
		{
		}

		// Token: 0x06005A52 RID: 23122 RVA: 0x0001D8E1 File Offset: 0x0001BAE1
		public override void OnInstallComplete()
		{
		}

		// Token: 0x06005A53 RID: 23123 RVA: 0x0001D8E3 File Offset: 0x0001BAE3
		public override void Dispose()
		{
		}

		// Token: 0x040033B8 RID: 13240
		[SerializeField]
		private UIRoot _uiRoot;

		// Token: 0x040033B9 RID: 13241
		[SerializeField]
		private CameraController _cameraController;

		// Token: 0x040033BA RID: 13242
		[SerializeField]
		private HomeAnimationsConfig _homeAnimationsConfig;

		// Token: 0x040033BB RID: 13243
		[SerializeField]
		private ToolbarService _toolbarService;

		// Token: 0x040033BC RID: 13244
		[SerializeField]
		private LobbyEventsPositionManager _lobbyEventsPositionManager;

		// Token: 0x040033BD RID: 13245
		[SerializeField]
		private MagicStreakTournamentLobbyButtonController _magicStreakTournamentLobbyButtonController;

		// Token: 0x040033BE RID: 13246
		[SerializeField]
		private TowerWinStreakLobbyButton _towerWinStreakLobbyButton;

		// Token: 0x040033BF RID: 13247
		[SerializeField]
		private BroomStreakLobbyButton _broomStreakLobbyButton;

		// Token: 0x040033C0 RID: 13248
		[SerializeField]
		private JetpackRaceLobbyButton _jetpackRaceLobbyButton;

		// Token: 0x040033C1 RID: 13249
		[SerializeField]
		private SkyJumpLobbyButton _skyJumpLobbyButton;

		// Token: 0x040033C2 RID: 13250
		[SerializeField]
		private SkyJumpWithStageLobbyButton _skyJumpWithStageLobbyButton;

		// Token: 0x040033C3 RID: 13251
		[SerializeField]
		private MagicBottleLobbyButton _magicBottleLobbyButton;

		// Token: 0x040033C4 RID: 13252
		[SerializeField]
		private MagicStreakGaeController _magicStreakGaeController;

		// Token: 0x040033C5 RID: 13253
		[SerializeField]
		private ChampionsLeagueLobbyButton _championsLeagueLobbyButton;

		// Token: 0x040033C6 RID: 13254
		[SerializeField]
		private WatchAndWinLobbyButton _watchAndWinLobbyButton;

		// Token: 0x040033C7 RID: 13255
		[SerializeField]
		private HomeIdleDetectionManager _homeIdleDetectionManager;

		// Token: 0x040033C8 RID: 13256
		[SerializeField]
		private SnitchLobbyButton _snitchLobbyButton;

		// Token: 0x040033C9 RID: 13257
		[SerializeField]
		private MagicPassLobbyButton _magicPassLobbyButton;

		// Token: 0x040033CA RID: 13258
		[SerializeField]
		private TeamArenaLobbyButton _teamArenaLobbyButton;

		// Token: 0x040033CB RID: 13259
		[SerializeField]
		private DuckFestivalLobbyButton _duckFestivalLobbyButton;

		// Token: 0x040033CC RID: 13260
		[SerializeField]
		private MiniGameLobbyButton _miniGameLobbyButton;

		// Token: 0x040033CD RID: 13261
		[SerializeField]
		private TeamQuestLobbyButton _teamQuestLobbyButton;

		// Token: 0x040033CE RID: 13262
		[SerializeField]
		private WheelOfFortuneLobbyButton _wheelOfFortuneLobbyButton;
	}
}
