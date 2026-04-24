using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.MagicBottle.Scripts;
using Modules.Contexts.GamePlay.Snitch.Scripts;

namespace Modules.Contexts.GamePlay.Levels.Scripts
{
	// Token: 0x02000390 RID: 912
	public class LevelEntranceHandler
	{
		// Token: 0x060013B0 RID: 5040 RVA: 0x00006F4D File Offset: 0x0000514D
		public LevelEntranceHandler(BottleCollections bottleCollections, LevelAndLevelConfigModel levelAndLevelConfigModel, MagicBottleInGameManager magicBottleInGameManager, SnitchInGameManager snitchInGameManager)
		{
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00006F55 File Offset: 0x00005155
		public void EnterTheLevel()
		{
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00006F57 File Offset: 0x00005157
		private void BeforeAnimationsStart()
		{
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00006F59 File Offset: 0x00005159
		private void OnAnimationsCompleted()
		{
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00006F5B File Offset: 0x0000515B
		private bool ShouldAddMagicBottle()
		{
			return false;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00006F5E File Offset: 0x0000515E
		private bool IsSnitchActive()
		{
			return false;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00006F61 File Offset: 0x00005161
		private Tween PlayMagicBottleAnimations(int bottleRowCount, int highestBottleCountInOneRow)
		{
			return null;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00006F64 File Offset: 0x00005164
		private Sequence MoveBottlesToInLevelPosition(BottleCollection bottleCollection)
		{
			return null;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00006F67 File Offset: 0x00005167
		public void PlayBoardMoveAnimation()
		{
		}

		// Token: 0x04000A6B RID: 2667
		private readonly BottleCollections _bottleCollections;

		// Token: 0x04000A6C RID: 2668
		private readonly LevelEntranceAnimationConfig _levelEntranceAnimationConfig;

		// Token: 0x04000A6D RID: 2669
		private readonly LevelAndLevelConfigModel _levelAndLevelConfigModel;

		// Token: 0x04000A6E RID: 2670
		private readonly MagicBottleInGameManager _magicBottleInGameManager;

		// Token: 0x04000A6F RID: 2671
		private readonly SnitchInGameManager _snitchInGameManager;

		// Token: 0x04000A70 RID: 2672
		private BottleCollection _currentBottleCollection;
	}
}
