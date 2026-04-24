using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200051E RID: 1310
	[Serializable]
	public class TeamFreeLifeModel
	{
		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x0000D4F9 File Offset: 0x0000B6F9
		// (set) Token: 0x0600275D RID: 10077 RVA: 0x0000D501 File Offset: 0x0000B701
		public bool Claimed { get; set; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600275E RID: 10078 RVA: 0x0000D50A File Offset: 0x0000B70A
		// (set) Token: 0x0600275F RID: 10079 RVA: 0x0000D512 File Offset: 0x0000B712
		public string MessageId { get; set; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002760 RID: 10080 RVA: 0x0000D51B File Offset: 0x0000B71B
		// (set) Token: 0x06002761 RID: 10081 RVA: 0x0000D523 File Offset: 0x0000B723
		public string SenderId { get; set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x0000D52C File Offset: 0x0000B72C
		// (set) Token: 0x06002763 RID: 10083 RVA: 0x0000D534 File Offset: 0x0000B734
		public string UserName { get; set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x0000D53D File Offset: 0x0000B73D
		// (set) Token: 0x06002765 RID: 10085 RVA: 0x0000D545 File Offset: 0x0000B745
		public string AvatarId { get; set; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x0000D54E File Offset: 0x0000B74E
		// (set) Token: 0x06002767 RID: 10087 RVA: 0x0000D556 File Offset: 0x0000B756
		public string FrameId { get; set; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0000D55F File Offset: 0x0000B75F
		// (set) Token: 0x06002769 RID: 10089 RVA: 0x0000D567 File Offset: 0x0000B767
		public string NameStyleId { get; set; }
	}
}
