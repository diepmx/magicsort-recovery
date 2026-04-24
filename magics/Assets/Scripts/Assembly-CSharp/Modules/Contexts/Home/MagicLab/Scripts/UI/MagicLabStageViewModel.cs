using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200093C RID: 2364
	public class MagicLabStageViewModel
	{
		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06004EC7 RID: 20167 RVA: 0x00019AE0 File Offset: 0x00017CE0
		// (set) Token: 0x06004EC8 RID: 20168 RVA: 0x00019AE8 File Offset: 0x00017CE8
		public int Id { get; set; }

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06004EC9 RID: 20169 RVA: 0x00019AF1 File Offset: 0x00017CF1
		// (set) Token: 0x06004ECA RID: 20170 RVA: 0x00019AF9 File Offset: 0x00017CF9
		public RewardModel RewardModel { get; set; }

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06004ECB RID: 20171 RVA: 0x00019B02 File Offset: 0x00017D02
		// (set) Token: 0x06004ECC RID: 20172 RVA: 0x00019B0A File Offset: 0x00017D0A
		public bool IsClaimed { get; set; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06004ECD RID: 20173 RVA: 0x00019B13 File Offset: 0x00017D13
		// (set) Token: 0x06004ECE RID: 20174 RVA: 0x00019B1B File Offset: 0x00017D1B
		public bool IsEligible { get; set; }

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06004ECF RID: 20175 RVA: 0x00019B24 File Offset: 0x00017D24
		// (set) Token: 0x06004ED0 RID: 20176 RVA: 0x00019B2C File Offset: 0x00017D2C
		public bool CompletedSeen { get; set; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06004ED1 RID: 20177 RVA: 0x00019B35 File Offset: 0x00017D35
		// (set) Token: 0x06004ED2 RID: 20178 RVA: 0x00019B3D File Offset: 0x00017D3D
		public List<MagicLabTaskViewModel> MagicLabTaskModels { get; set; }

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06004ED3 RID: 20179 RVA: 0x00019B46 File Offset: 0x00017D46
		public bool ShouldPlayStageCompleteAnimation
		{
			get
			{
				return false;
			}
		}
	}
}
