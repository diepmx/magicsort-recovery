using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000DD RID: 221
	public class FacebookLoginResponseModel
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000348E File Offset: 0x0000168E
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00003496 File Offset: 0x00001696
		public FacebookLoginResult Result { get; private set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0000349F File Offset: 0x0000169F
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x000034A7 File Offset: 0x000016A7
		public string Id { get; private set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000034B0 File Offset: 0x000016B0
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x000034B8 File Offset: 0x000016B8
		public string ImageUrl { get; private set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000034C1 File Offset: 0x000016C1
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x000034C9 File Offset: 0x000016C9
		public string Name { get; private set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000034D2 File Offset: 0x000016D2
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000034DA File Offset: 0x000016DA
		public List<string> Friends { get; private set; }

		// Token: 0x060005AD RID: 1453 RVA: 0x000034E3 File Offset: 0x000016E3
		public FacebookLoginResponseModel(FacebookLoginResult result, string id, string imageUrl, string name, List<string> friends)
		{
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000034EB File Offset: 0x000016EB
		public static FacebookLoginResponseModel CreateFailResponseModel()
		{
			return null;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000034EE File Offset: 0x000016EE
		public static FacebookLoginResponseModel CreateCancelResponseModel()
		{
			return null;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x000034F1 File Offset: 0x000016F1
		public static FacebookLoginResponseModel CreateSuccessResponseModel(string id, string imageUrl, string name, List<string> friends)
		{
			return null;
		}
	}
}
