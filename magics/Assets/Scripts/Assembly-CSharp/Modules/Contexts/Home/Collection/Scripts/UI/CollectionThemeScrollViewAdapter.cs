using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A9D RID: 2717
	public class CollectionThemeScrollViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06005C5F RID: 23647 RVA: 0x0001E17D File Offset: 0x0001C37D
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06005C60 RID: 23648 RVA: 0x0001E180 File Offset: 0x0001C380
		public override void Initialize()
		{
		}

		// Token: 0x06005C61 RID: 23649 RVA: 0x0001E182 File Offset: 0x0001C382
		public void SetView(CollectionThemeScrollContainerView view)
		{
		}

		// Token: 0x06005C62 RID: 23650 RVA: 0x0001E184 File Offset: 0x0001C384
		public override BasicView GetView(int index)
		{
			return null;
		}

		// Token: 0x06005C63 RID: 23651 RVA: 0x0001E187 File Offset: 0x0001C387
		public override void UpdateView(BasicView basicView, int index)
		{
		}

		// Token: 0x06005C64 RID: 23652 RVA: 0x0001E189 File Offset: 0x0001C389
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06005C65 RID: 23653 RVA: 0x0001E18B File Offset: 0x0001C38B
		public override void Reverse()
		{
		}

		// Token: 0x06005C66 RID: 23654 RVA: 0x0002A63C File Offset: 0x0002883C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x0400359A RID: 13722
		private CollectionThemeScrollContainerView _view;
	}
}
