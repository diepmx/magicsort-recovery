using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Boosters.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.GamePlay.Systems.Scripts.TimeNS;
using Modules.Contexts.GamePlay.Systems.Scripts.WinOrStuck;

namespace Modules.Contexts.GamePlay.Levels.Scripts
{
	// Token: 0x0200038C RID: 908
	public abstract class ALevel
	{
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x00006EB5 File Offset: 0x000050B5
		// (set) Token: 0x06001387 RID: 4999 RVA: 0x00006EBD File Offset: 0x000050BD
		public LevelWinOrStuckSystem LevelWinOrStuckSystem { get; protected set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x00006EC6 File Offset: 0x000050C6
		// (set) Token: 0x06001389 RID: 5001 RVA: 0x00006ECE File Offset: 0x000050CE
		public BoosterManager BoosterManager { get; protected set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x00006ED7 File Offset: 0x000050D7
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x00006EDF File Offset: 0x000050DF
		public LevelStats LevelStats { get; protected set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x00006EE8 File Offset: 0x000050E8
		// (set) Token: 0x0600138D RID: 5005 RVA: 0x00006EF0 File Offset: 0x000050F0
		public LevelTimeTracker LevelTimeTracker { get; protected set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x00006EF9 File Offset: 0x000050F9
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x00006F01 File Offset: 0x00005101
		public SelectionSystem SelectionSystem { get; protected set; }

		// Token: 0x06001390 RID: 5008
		public abstract void Start(LevelAndLevelConfigModel levelAndLevelConfigModel);

		// Token: 0x06001391 RID: 5009
		public abstract void Stuck(StuckType stuckType);

		// Token: 0x06001392 RID: 5010
		public abstract void Pause();

		// Token: 0x06001393 RID: 5011
		public abstract void Resume();

		// Token: 0x06001394 RID: 5012
		public abstract void PlayOn(List<PlayOnBehaviourType> behaviours);

		// Token: 0x06001395 RID: 5013
		public abstract StuckType GetLastStuckType();

		// Token: 0x06001396 RID: 5014
		public abstract void End();

		// Token: 0x06001397 RID: 5015 RVA: 0x00006F0A File Offset: 0x0000510A
		public bool TryUsePlayOn()
		{
			return false;
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x00006F0D File Offset: 0x0000510D
		public Task<bool> TryUsePlayOnWithRewarded()
		{
			return null;
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x00006F10 File Offset: 0x00005110
		public int GetCurrentPlayOnPrice()
		{
			return 0;
		}

		// Token: 0x04000A62 RID: 2658
		protected PlayOnManager PlayOnManager;

		// Token: 0x04000A63 RID: 2659
		protected BottleCollections BottleCollections;
	}
}
