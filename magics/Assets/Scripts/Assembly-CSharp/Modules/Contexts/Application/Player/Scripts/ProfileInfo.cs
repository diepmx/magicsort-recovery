using System;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B99 RID: 2969
	public class ProfileInfo
	{
		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x060065EB RID: 26091 RVA: 0x0002105A File Offset: 0x0001F25A
		// (set) Token: 0x060065EC RID: 26092 RVA: 0x00021062 File Offset: 0x0001F262
		public string imageId { get; set; }

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x060065ED RID: 26093 RVA: 0x0002106B File Offset: 0x0001F26B
		// (set) Token: 0x060065EE RID: 26094 RVA: 0x00021073 File Offset: 0x0001F273
		public string userName { get; set; }

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x060065EF RID: 26095 RVA: 0x0002107C File Offset: 0x0001F27C
		// (set) Token: 0x060065F0 RID: 26096 RVA: 0x00021084 File Offset: 0x0001F284
		public string tokenId { get; set; }

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x060065F1 RID: 26097 RVA: 0x0002108D File Offset: 0x0001F28D
		// (set) Token: 0x060065F2 RID: 26098 RVA: 0x00021095 File Offset: 0x0001F295
		public ProfileFrameInfo frameInfo { get; set; }

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x060065F3 RID: 26099 RVA: 0x0002109E File Offset: 0x0001F29E
		// (set) Token: 0x060065F4 RID: 26100 RVA: 0x000210A6 File Offset: 0x0001F2A6
		public ProfileNameStyleInfo nameStyleInfo { get; set; }

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x060065F5 RID: 26101 RVA: 0x000210AF File Offset: 0x0001F2AF
		public string frameId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x060065F6 RID: 26102 RVA: 0x000210B2 File Offset: 0x0001F2B2
		public string nameStyleId
		{
			get
			{
				return null;
			}
		}
	}
}
