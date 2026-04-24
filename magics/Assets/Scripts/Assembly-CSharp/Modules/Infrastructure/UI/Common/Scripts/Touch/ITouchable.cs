using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Touch
{
	// Token: 0x02000163 RID: 355
	public interface ITouchable
	{
		// Token: 0x06000872 RID: 2162
		void OnTouchDown(Vector2 position);

		// Token: 0x06000873 RID: 2163
		void OnTouchUp(Vector2 position);

		// Token: 0x06000874 RID: 2164
		void OnTouchCancel(Vector2 position);
	}
}
