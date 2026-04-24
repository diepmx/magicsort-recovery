using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.UI.ProgressScroll.Scripts
{
	// Token: 0x020006F3 RID: 1779
	public class ProgressScrollViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x00012931 File Offset: 0x00010B31
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x00012934 File Offset: 0x00010B34
		public override void Initialize()
		{
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x00012936 File Offset: 0x00010B36
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x00012939 File Offset: 0x00010B39
		public override void UpdateView(BasicView basicView, int index)
		{
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x0001293B File Offset: 0x00010B3B
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x0001293D File Offset: 0x00010B3D
		public override void Reverse()
		{
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x00029ACC File Offset: 0x00027CCC
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x04001F91 RID: 8081
		[SerializeField]
		private ProgressScrollViewFactory _factory;

		// Token: 0x04001F92 RID: 8082
		private List<ProgressScrollViewModel> _viewModels;
	}
}
