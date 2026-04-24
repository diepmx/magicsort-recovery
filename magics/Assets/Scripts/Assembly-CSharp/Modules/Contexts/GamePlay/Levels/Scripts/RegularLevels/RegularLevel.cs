using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Events.Scripts;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.MagicBottle.Scripts;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Contexts.GamePlay.Snitch.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using Modules.Infrastructure.Input;

namespace Modules.Contexts.GamePlay.Levels.Scripts.RegularLevels
{
	// Token: 0x0200039B RID: 923
	public class RegularLevel : ALevel
	{
		// Token: 0x06001417 RID: 5143 RVA: 0x00007199 File Offset: 0x00005399
		public override void Start(LevelAndLevelConfigModel levelAndLevelConfigModel)
		{
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0000719B File Offset: 0x0000539B
		public override void Stuck(StuckType stuckType)
		{
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0000719D File Offset: 0x0000539D
		public override void Pause()
		{
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x0000719F File Offset: 0x0000539F
		public override void PlayOn(List<PlayOnBehaviourType> behaviours)
		{
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x000071A1 File Offset: 0x000053A1
		public override void Resume()
		{
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0002863C File Offset: 0x0002683C
		public override StuckType GetLastStuckType()
		{
			return StuckType.None;
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x000071A3 File Offset: 0x000053A3
		public void TryIntroduceNewBlocker()
		{
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x000071A5 File Offset: 0x000053A5
		public bool HasNewBlockerToIntroduce()
		{
			return false;
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00028654 File Offset: 0x00026854
		private ItemType GetNewBlockerToIntroduce()
		{
			return ItemType.None;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x000071A8 File Offset: 0x000053A8
		private void ReverseLastSelection()
		{
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x000071AA File Offset: 0x000053AA
		public override void End()
		{
		}

		// Token: 0x04000AC9 RID: 2761
		private InputService _inputService;

		// Token: 0x04000ACA RID: 2762
		private MagicBottleInGameManager _magicBottleInGameManager;

		// Token: 0x04000ACB RID: 2763
		private GameplayInputSystem _gameplayInputSystem;

		// Token: 0x04000ACC RID: 2764
		private TutorialSystem _tutorialSystem;

		// Token: 0x04000ACD RID: 2765
		private TutorialEventHandler _tutorialEventHandler;

		// Token: 0x04000ACE RID: 2766
		private LevelEntranceHandler _levelEntranceHandler;

		// Token: 0x04000ACF RID: 2767
		private BasicGameObject _basicGameObject;

		// Token: 0x04000AD0 RID: 2768
		private SnitchInGameManager _snitchInGameManager;
	}
}
