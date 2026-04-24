using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RemoteAsset
{
	// Token: 0x020001A2 RID: 418
	public class RemoteBundleReferenceHolder : MonoBehaviour
	{
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x000043E0 File Offset: 0x000025E0
		public List<RemoteBundleReference> References
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x000043E3 File Offset: 0x000025E3
		public void SetReferences(List<RemoteBundleReference> references)
		{
		}

		// Token: 0x0400056E RID: 1390
		[SerializeField]
		private List<RemoteBundleReference> _references;
	}
}
