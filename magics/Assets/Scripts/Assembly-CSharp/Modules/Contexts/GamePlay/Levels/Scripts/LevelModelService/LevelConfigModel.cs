using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003AB RID: 939
	[Serializable]
	public class LevelConfigModel
	{
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x000073D5 File Offset: 0x000055D5
		// (set) Token: 0x06001491 RID: 5265 RVA: 0x000073DD File Offset: 0x000055DD
		public List<string> Seeds { get; set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x000073E6 File Offset: 0x000055E6
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x000073EE File Offset: 0x000055EE
		public List<string> DlbSeeds { get; set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x000073F7 File Offset: 0x000055F7
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x000073FF File Offset: 0x000055FF
		public int DlbCap { get; set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x00007408 File Offset: 0x00005608
		// (set) Token: 0x06001497 RID: 5271 RVA: 0x00007410 File Offset: 0x00005610
		public string SlSeed { get; set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x00007419 File Offset: 0x00005619
		// (set) Token: 0x06001499 RID: 5273 RVA: 0x00007421 File Offset: 0x00005621
		public bool IsHard { get; set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0000742A File Offset: 0x0000562A
		// (set) Token: 0x0600149B RID: 5275 RVA: 0x00007432 File Offset: 0x00005632
		public bool IsSuperHard { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x0000743B File Offset: 0x0000563B
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x00007443 File Offset: 0x00005643
		public RewardModel CauldronReward { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x0000744C File Offset: 0x0000564C
		// (set) Token: 0x0600149F RID: 5279 RVA: 0x00007454 File Offset: 0x00005654
		public int Difficulty { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0000745D File Offset: 0x0000565D
		// (set) Token: 0x060014A1 RID: 5281 RVA: 0x00007465 File Offset: 0x00005665
		public bool IsTutorial { get; set; }

		// Token: 0x060014A2 RID: 5282 RVA: 0x00028684 File Offset: 0x00026884
		public LevelDifficultyType GetLevelDifficulty()
		{
			return LevelDifficultyType.Regular;
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0000746E File Offset: 0x0000566E
		public bool HasCauldronReward()
		{
			return false;
		}
	}
}
