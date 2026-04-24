using System;
using Modules.Infrastructure.Social;

namespace Modules.Social
{
	// Token: 0x020000AA RID: 170
	public class InitializeFacebookCommand
	{
		// Token: 0x0600049B RID: 1179 RVA: 0x000030A4 File Offset: 0x000012A4
		public void Execute(FacebookLoginService facebookLoginService)
		{
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000030A6 File Offset: 0x000012A6
		private void FbInitialized()
		{
		}

		// Token: 0x04000278 RID: 632
		private FacebookLoginService _facebookLoginService;
	}
}
