using System;

namespace Modules.Infrastructure.Common.Scripts.Generation.Basic
{
	// Token: 0x020002C8 RID: 712
	public class BaseViewFactory<T> : ViewFactory<T> where T : BasicView
	{
		// Token: 0x06000CD6 RID: 3286 RVA: 0x0002827C File Offset: 0x0002647C
		public override T Get(int id)
		{
			return default(T);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00005097 File Offset: 0x00003297
		private void ReturnBasicView(BasicView basicView)
		{
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00005099 File Offset: 0x00003299
		public override void Return(T item)
		{
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0000509B File Offset: 0x0000329B
		public override void Dispose()
		{
		}
	}
}
