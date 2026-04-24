using System;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF6 RID: 2806
	[Serializable]
	public class BroomStreakStepConfigModelCache
	{
		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06006005 RID: 24581 RVA: 0x0001F5BF File Offset: 0x0001D7BF
		// (set) Token: 0x06006006 RID: 24582 RVA: 0x0001F5C7 File Offset: 0x0001D7C7
		public int Step { get; set; }

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06006007 RID: 24583 RVA: 0x0001F5D0 File Offset: 0x0001D7D0
		// (set) Token: 0x06006008 RID: 24584 RVA: 0x0001F5D8 File Offset: 0x0001D7D8
		public bool IsCheckpoint { get; set; }

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06006009 RID: 24585 RVA: 0x0001F5E1 File Offset: 0x0001D7E1
		// (set) Token: 0x0600600A RID: 24586 RVA: 0x0001F5E9 File Offset: 0x0001D7E9
		public int ChestViewType { get; set; }
	}
}
