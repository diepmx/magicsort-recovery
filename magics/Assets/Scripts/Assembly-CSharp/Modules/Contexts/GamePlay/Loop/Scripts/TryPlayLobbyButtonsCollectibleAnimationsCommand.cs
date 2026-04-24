using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000359 RID: 857
	public class TryPlayLobbyButtonsCollectibleAnimationsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x00006A35 File Offset: 0x00004C35
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x00006A38 File Offset: 0x00004C38
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x00006A3B File Offset: 0x00004C3B
		// (set) Token: 0x06001252 RID: 4690 RVA: 0x00006A43 File Offset: 0x00004C43
		public bool IsShowed { get; private set; }

		// Token: 0x06001253 RID: 4691 RVA: 0x00006A4C File Offset: 0x00004C4C
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00006A4E File Offset: 0x00004C4E
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00006A51 File Offset: 0x00004C51
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00006A54 File Offset: 0x00004C54
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00006A57 File Offset: 0x00004C57
		private Task MagicStreakTournamentEarnHats()
		{
			return null;
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00006A5A File Offset: 0x00004C5A
		private Task TowerWinStreakEarnBroomAnimations()
		{
			return null;
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00006A5D File Offset: 0x00004C5D
		private Task BroomStreakEarnBroomAnimations()
		{
			return null;
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00006A60 File Offset: 0x00004C60
		private Task JetpackRaceEarnRocketAnimations()
		{
			return null;
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00006A63 File Offset: 0x00004C63
		private Task MagicBottleEarnBottleAnimations()
		{
			return null;
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00006A66 File Offset: 0x00004C66
		private Task ChampionsLeagueEarnCrownAnimations()
		{
			return null;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00006A69 File Offset: 0x00004C69
		private Task SnitchProgressAnimations()
		{
			return null;
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00006A6C File Offset: 0x00004C6C
		private Task WheelOfFortuneProgressAnimations()
		{
			return null;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00006A6F File Offset: 0x00004C6F
		private Task MagicPassProgressAnimations()
		{
			return null;
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00006A72 File Offset: 0x00004C72
		private Task DuckFestivalProgressAnimations()
		{
			return null;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00006A75 File Offset: 0x00004C75
		private Task TeamArenaEarnWandAnimations()
		{
			return null;
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x00006A78 File Offset: 0x00004C78
		private Task TeamQuestProgressAnimations()
		{
			return null;
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00006A7B File Offset: 0x00004C7B
		private Task MiniGameProgressAnimations()
		{
			return null;
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00006A7E File Offset: 0x00004C7E
		public void Dispose()
		{
		}

		// Token: 0x04000A06 RID: 2566
		private Tween _hatAnimationTween;

		// Token: 0x04000A07 RID: 2567
		private Tween _towerWinStreakAnimationTween;

		// Token: 0x04000A08 RID: 2568
		private Tween _broomStreakAnimationTween;

		// Token: 0x04000A09 RID: 2569
		private Tween _jetpackRaceAnimationTween;

		// Token: 0x04000A0A RID: 2570
		private Tween _magicBottleAnimationTween;

		// Token: 0x04000A0B RID: 2571
		private Tween _championsLeagueAnimationTween;

		// Token: 0x04000A0C RID: 2572
		private Tween _snitchAnimationTween;

		// Token: 0x04000A0D RID: 2573
		private Tween _wheelOfFortuneAnimationTween;

		// Token: 0x04000A0E RID: 2574
		private Tween _magicPassAnimationTween;

		// Token: 0x04000A0F RID: 2575
		private Tween _duckFestivalAnimationTween;

		// Token: 0x04000A10 RID: 2576
		private Tween _teamArenaEarnWandAnimationTween;

		// Token: 0x04000A11 RID: 2577
		private Tween _miniGameAnimationTween;

		// Token: 0x04000A12 RID: 2578
		private Tween _teamQuestAnimationTween;

		// Token: 0x04000A13 RID: 2579
		private CancellationToken _cancellationToken;
	}
}
