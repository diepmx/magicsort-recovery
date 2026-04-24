using System;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200093D RID: 2365
	public class MagicLabTaskViewModel
	{
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06004ED5 RID: 20181 RVA: 0x00019B51 File Offset: 0x00017D51
		// (set) Token: 0x06004ED6 RID: 20182 RVA: 0x00019B59 File Offset: 0x00017D59
		public MagicLabTaskType MagicLabTaskType { get; set; }

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06004ED7 RID: 20183 RVA: 0x00019B62 File Offset: 0x00017D62
		// (set) Token: 0x06004ED8 RID: 20184 RVA: 0x00019B6A File Offset: 0x00017D6A
		public int RequiredAmount { get; set; }

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06004ED9 RID: 20185 RVA: 0x00019B73 File Offset: 0x00017D73
		// (set) Token: 0x06004EDA RID: 20186 RVA: 0x00019B7B File Offset: 0x00017D7B
		public int CurrentAmount { get; set; }

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06004EDB RID: 20187 RVA: 0x00019B84 File Offset: 0x00017D84
		// (set) Token: 0x06004EDC RID: 20188 RVA: 0x00019B8C File Offset: 0x00017D8C
		public bool CompletedSeen { get; set; }

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06004EDD RID: 20189 RVA: 0x00019B95 File Offset: 0x00017D95
		public bool IsCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06004EDE RID: 20190 RVA: 0x00019B98 File Offset: 0x00017D98
		public bool ShouldPlayTaskCompleteAnimation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06004EDF RID: 20191 RVA: 0x00019B9B File Offset: 0x00017D9B
		// (set) Token: 0x06004EE0 RID: 20192 RVA: 0x00019BA3 File Offset: 0x00017DA3
		public bool IsStageOfTaskComplete { get; set; }
	}
}
