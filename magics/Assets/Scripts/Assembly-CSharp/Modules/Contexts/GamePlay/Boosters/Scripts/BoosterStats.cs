using System;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003BB RID: 955
	public class BoosterStats
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x00007733 File Offset: 0x00005933
		// (set) Token: 0x06001533 RID: 5427 RVA: 0x0000773B File Offset: 0x0000593B
		public int UndoUsage { get; private set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x00007744 File Offset: 0x00005944
		// (set) Token: 0x06001535 RID: 5429 RVA: 0x0000774C File Offset: 0x0000594C
		public int ShuffleUsage { get; private set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x00007755 File Offset: 0x00005955
		// (set) Token: 0x06001537 RID: 5431 RVA: 0x0000775D File Offset: 0x0000595D
		public int ExtraBottleUsage { get; private set; }

		// Token: 0x06001538 RID: 5432 RVA: 0x00007766 File Offset: 0x00005966
		public void IncreaseUndoUsage()
		{
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x00007768 File Offset: 0x00005968
		public void IncreaseShuffleUsage()
		{
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0000776A File Offset: 0x0000596A
		public void IncreaseExtraBottleUsage()
		{
		}
	}
}
