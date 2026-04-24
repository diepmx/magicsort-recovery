using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Boosters.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.DailyLevels;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.Home.Daily.Scripts;

namespace Modules.Contexts.GamePlay.Levels.Scripts
{
	// Token: 0x02000392 RID: 914
	public class LevelStats
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00006F69 File Offset: 0x00005169
		public LevelAndLevelConfigModel LevelAndLevelConfigModel
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00006F6C File Offset: 0x0000516C
		public int PlayOnUsage
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00006F6F File Offset: 0x0000516F
		public LevelStats(BoosterManager boosterManager, BottleCollections bottleCollections, LevelAndLevelConfigModel levelAndLevelConfigModel, LevelTimer levelTimer)
		{
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x00006F77 File Offset: 0x00005177
		private void SubscribeEvents()
		{
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x00006F79 File Offset: 0x00005179
		public void OnStuck(StuckType stuckType)
		{
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00006F7B File Offset: 0x0000517B
		private void OnSelectionApplied()
		{
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00006F7D File Offset: 0x0000517D
		private void OnPlasterOpened()
		{
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00006F7F File Offset: 0x0000517F
		private void OnClayOpened()
		{
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00006F81 File Offset: 0x00005181
		private void OnQuestionMarkOpened()
		{
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00006F83 File Offset: 0x00005183
		private void OnCurtainOpened()
		{
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x00006F85 File Offset: 0x00005185
		private void OnTagOpened()
		{
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x00006F87 File Offset: 0x00005187
		private void OnIceOpened()
		{
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00006F89 File Offset: 0x00005189
		private void OnGeneratorOpened()
		{
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00006F8B File Offset: 0x0000518B
		private void OnWoodboxOpened()
		{
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00006F8D File Offset: 0x0000518D
		private void OnCarpetOpened()
		{
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00006F8F File Offset: 0x0000518F
		private void OnToggleOpened()
		{
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00006F91 File Offset: 0x00005191
		private void OnMagicSealOpened()
		{
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00006F93 File Offset: 0x00005193
		private void OnSafeOpened()
		{
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00006F95 File Offset: 0x00005195
		private void OnCrystalGateOpened()
		{
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00006F97 File Offset: 0x00005197
		private void OnPlayOnUsed()
		{
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00006F99 File Offset: 0x00005199
		public void SetInitialValues()
		{
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00006F9B File Offset: 0x0000519B
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00006F9E File Offset: 0x0000519E
		public Dictionary<string, object> GetLevelStats()
		{
			return null;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00006FA1 File Offset: 0x000051A1
		public Dictionary<string, object> GetDailyLevelStats(LevelState levelState)
		{
			return null;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00006FA4 File Offset: 0x000051A4
		private string GetLevelType()
		{
			return null;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00028624 File Offset: 0x00026824
		public LevelDifficultyType GetLevelDifficulty()
		{
			return LevelDifficultyType.Regular;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00006FA7 File Offset: 0x000051A7
		public void AddMove(Selection selection)
		{
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00006FA9 File Offset: 0x000051A9
		public string GetMovesShorten()
		{
			return null;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x00006FAC File Offset: 0x000051AC
		public float GetLastClickTimeRealtimeSinceStart()
		{
			return 0f;
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x00006FB3 File Offset: 0x000051B3
		public void Deinitialize()
		{
		}

		// Token: 0x04000A7A RID: 2682
		private BoosterManager _boosterManager;

		// Token: 0x04000A7B RID: 2683
		private BottleCollections _bottleCollections;

		// Token: 0x04000A7C RID: 2684
		private LevelAndLevelConfigModel _levelAndLevelConfigModel;

		// Token: 0x04000A7D RID: 2685
		private LevelTimer _levelTimer;

		// Token: 0x04000A7E RID: 2686
		private int _progress;

		// Token: 0x04000A7F RID: 2687
		private int _streakCount;

		// Token: 0x04000A80 RID: 2688
		private int _sessionCount;

		// Token: 0x04000A81 RID: 2689
		private string _levelType;

		// Token: 0x04000A82 RID: 2690
		private int _levelDifficulty;

		// Token: 0x04000A83 RID: 2691
		private string _seedId;

		// Token: 0x04000A84 RID: 2692
		private int _questionMarkCount;

		// Token: 0x04000A85 RID: 2693
		private int _plasterCount;

		// Token: 0x04000A86 RID: 2694
		private int _clayCount;

		// Token: 0x04000A87 RID: 2695
		private int _curtainCount;

		// Token: 0x04000A88 RID: 2696
		private int _tagCount;

		// Token: 0x04000A89 RID: 2697
		private int _iceCount;

		// Token: 0x04000A8A RID: 2698
		private int _generatorCount;

		// Token: 0x04000A8B RID: 2699
		private int _woodboxCount;

		// Token: 0x04000A8C RID: 2700
		private int _carpetCount;

		// Token: 0x04000A8D RID: 2701
		private int _toggleCount;

		// Token: 0x04000A8E RID: 2702
		private int _curtainOpened;

		// Token: 0x04000A8F RID: 2703
		private int _questionMarkOpened;

		// Token: 0x04000A90 RID: 2704
		private int _plasterOpened;

		// Token: 0x04000A91 RID: 2705
		private int _clayOpened;

		// Token: 0x04000A92 RID: 2706
		private int _lockOpened;

		// Token: 0x04000A93 RID: 2707
		private int _tagOpened;

		// Token: 0x04000A94 RID: 2708
		private int _iceOpened;

		// Token: 0x04000A95 RID: 2709
		private int _generatorOpened;

		// Token: 0x04000A96 RID: 2710
		private int _woodboxOpened;

		// Token: 0x04000A97 RID: 2711
		private int _carpetOpened;

		// Token: 0x04000A98 RID: 2712
		private int _toggleOpened;

		// Token: 0x04000A99 RID: 2713
		private int _sealOpened;

		// Token: 0x04000A9A RID: 2714
		private int _crystalOpened;

		// Token: 0x04000A9B RID: 2715
		private int _safeOpened;

		// Token: 0x04000A9C RID: 2716
		private int _totalMoveCount;

		// Token: 0x04000A9D RID: 2717
		private int _emptyBottleCount;

		// Token: 0x04000A9E RID: 2718
		private int _initialEmptyBottleCount;

		// Token: 0x04000A9F RID: 2719
		private int _initialFilledBottleCount;

		// Token: 0x04000AA0 RID: 2720
		private int _playOnUsage;

		// Token: 0x04000AA1 RID: 2721
		private DailyLevelInfo _dailyLevelInfo;

		// Token: 0x04000AA2 RID: 2722
		private bool _isDailyLevel;

		// Token: 0x04000AA3 RID: 2723
		private int _magicBottleProgress;

		// Token: 0x04000AA4 RID: 2724
		private bool _hasMagicBottle;

		// Token: 0x04000AA5 RID: 2725
		private int _snitchProgress;

		// Token: 0x04000AA6 RID: 2726
		private int _lastTimeIsUpStuckRemainingTime;

		// Token: 0x04000AA7 RID: 2727
		private StuckType _lastStuckType;

		// Token: 0x04000AA8 RID: 2728
		private int _attempt;

		// Token: 0x04000AA9 RID: 2729
		private List<int> _moves;

		// Token: 0x04000AAA RID: 2730
		private float _lastClickTimeRealtimeSinceStart;

		// Token: 0x04000AAB RID: 2731
		private bool _isFirstMoveDone;
	}
}
