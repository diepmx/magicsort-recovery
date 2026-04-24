using System;
using Unity.VisualScripting;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x02000176 RID: 374
	public interface IScrollAdapter : IInitializable
	{
		// Token: 0x06000903 RID: 2307
		ScrollElement GetScrollElementAt(int index);

		// Token: 0x06000904 RID: 2308
		int GetScrollElementsCount();

		// Token: 0x06000905 RID: 2309
		void SetInvisibleAt(int index);

		// Token: 0x06000906 RID: 2310
		void SetVisibleAt(int index);

		// Token: 0x06000907 RID: 2311
		MaxMin GetLocalLimit();

		// Token: 0x06000908 RID: 2312
		bool IsReversed();

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000909 RID: 2313
		Orientation Orientation { get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600090A RID: 2314
		Direction ElementPlacementDirection { get; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600090B RID: 2315
		Direction ContentMoveDirection { get; }

		// Token: 0x0600090C RID: 2316
		float GetScrollContentSize();

		// Token: 0x0600090D RID: 2317
		void Dispose();
	}
}
