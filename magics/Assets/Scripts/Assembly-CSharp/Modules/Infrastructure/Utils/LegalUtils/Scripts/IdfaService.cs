using System;
using System.Threading.Tasks;

namespace Modules.Infrastructure.Utils.LegalUtils.Scripts
{
	// Token: 0x020000C8 RID: 200
	public class IdfaService
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x0000328E File Offset: 0x0000148E
		public string GetIdfa()
		{
			return null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00003291 File Offset: 0x00001491
		public bool IsIdfaCached()
		{
			return false;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00003294 File Offset: 0x00001494
		public Task RequestATTAndCacheIdfa()
		{
			return null;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00003297 File Offset: 0x00001497
		private void OnGoogleAdIdReceived(string googleAdId)
		{
		}

		// Token: 0x040002A9 RID: 681
		private string _cachedIdfa;

		// Token: 0x040002AA RID: 682
		private bool _isIdfaCached;

		// Token: 0x040002AB RID: 683
		private bool _requestedForGoogleAdId;

		// Token: 0x040002AC RID: 684
		private TaskCompletionSource<bool> _responseReceived;
	}
}
