using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200093B RID: 2363
	public class MagicLabViewModel
	{
		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06004EB7 RID: 20151 RVA: 0x00019A69 File Offset: 0x00017C69
		// (set) Token: 0x06004EB8 RID: 20152 RVA: 0x00019A71 File Offset: 0x00017C71
		public List<MagicLabStageViewModel> MagicLabStages { get; set; }

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06004EB9 RID: 20153 RVA: 0x00019A7A File Offset: 0x00017C7A
		// (set) Token: 0x06004EBA RID: 20154 RVA: 0x00019A82 File Offset: 0x00017C82
		public int LastSeenStageId { get; set; }

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06004EBB RID: 20155 RVA: 0x00019A8B File Offset: 0x00017C8B
		// (set) Token: 0x06004EBC RID: 20156 RVA: 0x00019A93 File Offset: 0x00017C93
		public int CurrentStageId { get; set; }

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06004EBD RID: 20157 RVA: 0x00019A9C File Offset: 0x00017C9C
		// (set) Token: 0x06004EBE RID: 20158 RVA: 0x00019AA4 File Offset: 0x00017CA4
		public DateTime StartTime { get; set; }

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06004EBF RID: 20159 RVA: 0x00019AAD File Offset: 0x00017CAD
		// (set) Token: 0x06004EC0 RID: 20160 RVA: 0x00019AB5 File Offset: 0x00017CB5
		public DateTime FinishTime { get; set; }

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06004EC1 RID: 20161 RVA: 0x00019ABE File Offset: 0x00017CBE
		// (set) Token: 0x06004EC2 RID: 20162 RVA: 0x00019AC6 File Offset: 0x00017CC6
		public MagicLabPopUpState MagicLabPopUpState { get; set; }

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06004EC3 RID: 20163 RVA: 0x00019ACF File Offset: 0x00017CCF
		public bool ShouldPlayStageCompleteAnimation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004EC4 RID: 20164 RVA: 0x00019AD2 File Offset: 0x00017CD2
		public bool ShouldPlayTaskCompleteAnimation()
		{
			return false;
		}
	}
}
