using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009D7 RID: 2519
	public class FriendsModel
	{
		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06005541 RID: 21825 RVA: 0x0001BD4C File Offset: 0x00019F4C
		// (set) Token: 0x06005542 RID: 21826 RVA: 0x0001BD54 File Offset: 0x00019F54
		public List<string> IncomingRequestIds { get; set; }

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06005543 RID: 21827 RVA: 0x0001BD5D File Offset: 0x00019F5D
		// (set) Token: 0x06005544 RID: 21828 RVA: 0x0001BD65 File Offset: 0x00019F65
		public bool HasUnseenRequests { get; set; }

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06005545 RID: 21829 RVA: 0x0001BD6E File Offset: 0x00019F6E
		// (set) Token: 0x06005546 RID: 21830 RVA: 0x0001BD76 File Offset: 0x00019F76
		public FriendsSyncModel SyncModel { get; set; }
	}
}
