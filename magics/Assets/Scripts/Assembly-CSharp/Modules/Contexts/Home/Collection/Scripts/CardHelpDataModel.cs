using System;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A77 RID: 2679
	[Serializable]
	public class CardHelpDataModel
	{
		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06005AAF RID: 23215 RVA: 0x0001DBA7 File Offset: 0x0001BDA7
		// (set) Token: 0x06005AB0 RID: 23216 RVA: 0x0001DBAF File Offset: 0x0001BDAF
		public string CardId { get; set; }

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06005AB1 RID: 23217 RVA: 0x0001DBB8 File Offset: 0x0001BDB8
		// (set) Token: 0x06005AB2 RID: 23218 RVA: 0x0001DBC0 File Offset: 0x0001BDC0
		public string MessageId { get; set; }

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06005AB3 RID: 23219 RVA: 0x0001DBC9 File Offset: 0x0001BDC9
		// (set) Token: 0x06005AB4 RID: 23220 RVA: 0x0001DBD1 File Offset: 0x0001BDD1
		public string SenderImageId { get; set; }

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06005AB5 RID: 23221 RVA: 0x0001DBDA File Offset: 0x0001BDDA
		// (set) Token: 0x06005AB6 RID: 23222 RVA: 0x0001DBE2 File Offset: 0x0001BDE2
		public string SenderImageUrl { get; set; }

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06005AB7 RID: 23223 RVA: 0x0001DBEB File Offset: 0x0001BDEB
		// (set) Token: 0x06005AB8 RID: 23224 RVA: 0x0001DBF3 File Offset: 0x0001BDF3
		public string SenderUserName { get; set; }

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06005AB9 RID: 23225 RVA: 0x0001DBFC File Offset: 0x0001BDFC
		// (set) Token: 0x06005ABA RID: 23226 RVA: 0x0001DC04 File Offset: 0x0001BE04
		public string SenderUserId { get; set; }

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06005ABB RID: 23227 RVA: 0x0001DC0D File Offset: 0x0001BE0D
		// (set) Token: 0x06005ABC RID: 23228 RVA: 0x0001DC15 File Offset: 0x0001BE15
		public string SenderFrameId { get; set; }

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06005ABD RID: 23229 RVA: 0x0001DC1E File Offset: 0x0001BE1E
		// (set) Token: 0x06005ABE RID: 23230 RVA: 0x0001DC26 File Offset: 0x0001BE26
		public string SenderNameStyleId { get; set; }

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06005ABF RID: 23231 RVA: 0x0001DC2F File Offset: 0x0001BE2F
		// (set) Token: 0x06005AC0 RID: 23232 RVA: 0x0001DC37 File Offset: 0x0001BE37
		public bool IsClaimed { get; set; }
	}
}
