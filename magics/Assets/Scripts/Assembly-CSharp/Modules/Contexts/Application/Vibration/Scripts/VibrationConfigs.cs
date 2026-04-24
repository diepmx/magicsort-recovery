using System;
using UnityEngine;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B4C RID: 2892
	[CreateAssetMenu(fileName = "VibrationConfigs", menuName = "Configs/VibrationConfigs")]
	public class VibrationConfigs : ScriptableObject
	{
		// Token: 0x060063A9 RID: 25513 RVA: 0x000206FB File Offset: 0x0001E8FB
		public Vibration GetVibration(VibrationType vibrationType)
		{
			return null;
		}

		// Token: 0x04003980 RID: 14720
		public Vibration ButtonClick;

		// Token: 0x04003981 RID: 14721
		public Vibration BottleSelect;

		// Token: 0x04003982 RID: 14722
		public Vibration BottleFillStart;

		// Token: 0x04003983 RID: 14723
		public Vibration BottleFillEnd;

		// Token: 0x04003984 RID: 14724
		public Vibration BottleDeselect;

		// Token: 0x04003985 RID: 14725
		public Vibration LevelWin;

		// Token: 0x04003986 RID: 14726
		public Vibration LevelLose;

		// Token: 0x04003987 RID: 14727
		public Vibration LevelStart;

		// Token: 0x04003988 RID: 14728
		public Vibration RewardSitToPosition;

		// Token: 0x04003989 RID: 14729
		public Vibration CauldronSmoke;

		// Token: 0x0400398A RID: 14730
		public Vibration CauldronBottleWaterFallComplete;

		// Token: 0x0400398B RID: 14731
		public Vibration CurtainReveal;

		// Token: 0x0400398C RID: 14732
		public Vibration BlockerBreak;

		// Token: 0x0400398D RID: 14733
		public Vibration BlockerGenerator;

		// Token: 0x0400398E RID: 14734
		public Vibration BlockerGeneratorExplosion;

		// Token: 0x0400398F RID: 14735
		public Vibration DrillStep;
	}
}
