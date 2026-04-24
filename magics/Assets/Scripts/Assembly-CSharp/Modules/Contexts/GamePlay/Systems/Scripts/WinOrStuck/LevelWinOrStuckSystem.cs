using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.DailyLevels;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.GamePlay.Systems.Scripts.WinOrStuck
{
	// Token: 0x0200032D RID: 813
	public class LevelWinOrStuckSystem : IFrameUpdate
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00005914 File Offset: 0x00003B14
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x0000591C File Offset: 0x00003B1C
		public SelectionSystem SelectionSystem { get; set; }

		// Token: 0x06000F5F RID: 3935 RVA: 0x00005925 File Offset: 0x00003B25
		public LevelWinOrStuckSystem(BottleCollections bottleCollections, LevelEntranceHandler levelEntranceHandler, LevelTimer levelTimer)
		{
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0000592D File Offset: 0x00003B2D
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0000592F File Offset: 0x00003B2F
		private void CheckAndApplyTimeIsUp()
		{
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00005931 File Offset: 0x00003B31
		private void CheckAndApplyLevelWinOrHasNoMove()
		{
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00005933 File Offset: 0x00003B33
		public void RequestLevelWinOrStuckCheck()
		{
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00005935 File Offset: 0x00003B35
		private bool IsAlreadyInStuckOrWinOrLoseState()
		{
			return false;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00005938 File Offset: 0x00003B38
		private bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x0000593B File Offset: 0x00003B3B
		public bool IsBoardStopped()
		{
			return false;
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x0000593E File Offset: 0x00003B3E
		private bool IsThereAnyAnimationRunning()
		{
			return false;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00005941 File Offset: 0x00003B41
		public bool HasNoMove()
		{
			return false;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00005944 File Offset: 0x00003B44
		public void Deinitialize()
		{
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00005946 File Offset: 0x00003B46
		public bool IsLevelStuck()
		{
			return false;
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00005949 File Offset: 0x00003B49
		public void TrySolveSpecialStuck()
		{
		}

		// Token: 0x04000868 RID: 2152
		private readonly BottleCollections _bottleCollections;

		// Token: 0x04000869 RID: 2153
		private readonly ILevelManager _levelManager;

		// Token: 0x0400086A RID: 2154
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x0400086B RID: 2155
		private readonly LevelEntranceHandler _levelEntranceHandler;

		// Token: 0x0400086C RID: 2156
		private readonly LevelTimer _levelTimer;

		// Token: 0x0400086D RID: 2157
		private CustomUpdater _customUpdater;

		// Token: 0x0400086E RID: 2158
		private bool _isLevelWinOrHasNoMoveRequested;
	}
}
