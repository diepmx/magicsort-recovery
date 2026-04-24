using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x02000157 RID: 343
	public interface IUIRoot
	{
		// Token: 0x06000824 RID: 2084
		void Show();

		// Token: 0x06000825 RID: 2085
		void Hide();

		// Token: 0x06000826 RID: 2086
		void Initialize();

		// Token: 0x06000827 RID: 2087
		void Dispose();

		// Token: 0x06000828 RID: 2088
		void SetInnerAndOuterOrtho(float ortho);

		// Token: 0x06000829 RID: 2089
		Vector2 GetOuterInnerScaleRatio();

		// Token: 0x0600082A RID: 2090
		Vector2 GetInnerByReferenceScaleRatio();
	}
}
