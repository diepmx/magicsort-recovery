using System;
using UnityEngine;

namespace Modules.Infrastructure.DI.Injection
{
	// Token: 0x0200014D RID: 333
	[DefaultExecutionOrder(-30001)]
	public class SceneContext : MonoBehaviour
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00003D82 File Offset: 0x00001F82
		public Container Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00003D85 File Offset: 0x00001F85
		public void SetContextAsChild(SceneContext sceneContext)
		{
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00003D87 File Offset: 0x00001F87
		public void SetContextAsParent(SceneContext sceneContext)
		{
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00003D89 File Offset: 0x00001F89
		public void Dispose()
		{
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00003D8B File Offset: 0x00001F8B
		public void OnDestroy()
		{
		}

		// Token: 0x04000449 RID: 1097
		private Container _container;
	}
}
