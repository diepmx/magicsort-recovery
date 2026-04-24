using System;

namespace Modules.Infrastructure.UI.Common.Scripts.Touch
{
	// Token: 0x02000162 RID: 354
	public interface IRaycastable
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000870 RID: 2160
		int RaycastOrder { get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000871 RID: 2161
		bool IsRaycastable { get; }
	}
}
