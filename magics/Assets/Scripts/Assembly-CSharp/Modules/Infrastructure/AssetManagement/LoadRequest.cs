using System;
using UnityEngine;

namespace Modules.Infrastructure.AssetManagement
{
	// Token: 0x020001AA RID: 426
	public class LoadRequest
	{
		// Token: 0x06000A60 RID: 2656 RVA: 0x00004448 File Offset: 0x00002648
		public LoadRequest(string id, int priority)
		{
		}

		// Token: 0x04000581 RID: 1409
		public string Id;

		// Token: 0x04000582 RID: 1410
		public bool DidRequestSent;

		// Token: 0x04000583 RID: 1411
		public AssetBundle AssetBundle;

		// Token: 0x04000584 RID: 1412
		public GameObject GameObject;

		// Token: 0x04000585 RID: 1413
		public int Priority;
	}
}
