using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009D6 RID: 2518
	public class FriendsConfigModel
	{
		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x0001BD00 File Offset: 0x00019F00
		// (set) Token: 0x06005539 RID: 21817 RVA: 0x0001BD08 File Offset: 0x00019F08
		public bool IsEnabled { get; set; }

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x0600553A RID: 21818 RVA: 0x0001BD11 File Offset: 0x00019F11
		// (set) Token: 0x0600553B RID: 21819 RVA: 0x0001BD19 File Offset: 0x00019F19
		public int MaxFriendCount { get; set; }

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x0600553C RID: 21820 RVA: 0x0001BD22 File Offset: 0x00019F22
		// (set) Token: 0x0600553D RID: 21821 RVA: 0x0001BD2A File Offset: 0x00019F2A
		public RewardModel FbConnectReward { get; set; }

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x0600553E RID: 21822 RVA: 0x0001BD33 File Offset: 0x00019F33
		// (set) Token: 0x0600553F RID: 21823 RVA: 0x0001BD3B File Offset: 0x00019F3B
		public bool IsFacebookFriendsEnabled { get; set; }
	}
}
