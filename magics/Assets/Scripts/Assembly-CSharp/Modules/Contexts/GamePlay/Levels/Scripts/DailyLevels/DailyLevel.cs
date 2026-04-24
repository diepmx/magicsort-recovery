using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.Input;

namespace Modules.Contexts.GamePlay.Levels.Scripts.DailyLevels
{
	// Token: 0x020003B2 RID: 946
	public class DailyLevel : ALevel
	{
		// Token: 0x060014E1 RID: 5345 RVA: 0x000075E1 File Offset: 0x000057E1
		public override void Start(LevelAndLevelConfigModel levelAndLevelConfigModel)
		{
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000075E3 File Offset: 0x000057E3
		public override void Stuck(StuckType stuckType)
		{
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x000075E5 File Offset: 0x000057E5
		public override void Pause()
		{
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x000075E7 File Offset: 0x000057E7
		public override void PlayOn(List<PlayOnBehaviourType> behaviours)
		{
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x000075E9 File Offset: 0x000057E9
		public override void Resume()
		{
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x000286B4 File Offset: 0x000268B4
		public override StuckType GetLastStuckType()
		{
			return StuckType.None;
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x000075EB File Offset: 0x000057EB
		public override void End()
		{
		}

		// Token: 0x04000B4F RID: 2895
		private InputService _inputService;

		// Token: 0x04000B50 RID: 2896
		private GameplayInputSystem _gameplayInputSystem;

		// Token: 0x04000B51 RID: 2897
		private LevelEntranceHandler _levelEntranceHandler;

		// Token: 0x04000B52 RID: 2898
		private LevelTimer _levelTimer;

		// Token: 0x04000B53 RID: 2899
		private StuckType _stuckType;
	}
}
