using System;
using AppleAuth.Interfaces;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000D3 RID: 211
	public class ApplePlatformUserIdentification
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x00003366 File Offset: 0x00001566
		public ApplePlatformUserIdentification(IAppleIDCredential credential)
		{
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0000336E File Offset: 0x0000156E
		public ApplePlatformUserIdentification()
		{
		}

		// Token: 0x040002E8 RID: 744
		public string FirstName;

		// Token: 0x040002E9 RID: 745
		public string LastName;

		// Token: 0x040002EA RID: 746
		public string Email;
	}
}
