using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x02000173 RID: 371
	public interface IDraggable
	{
		// Token: 0x060008F2 RID: 2290
		void OnDragStart(Vector2 position);

		// Token: 0x060008F3 RID: 2291
		void OnDrag(Vector2 position);

		// Token: 0x060008F4 RID: 2292
		bool IsDragging();
	}
}
