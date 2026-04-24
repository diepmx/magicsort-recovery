using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI.FreeLives
{
	// Token: 0x02000594 RID: 1428
	public class FreeLiveViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x0000E5B6 File Offset: 0x0000C7B6
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x0000E5B9 File Offset: 0x0000C7B9
		public void SetViewModels(List<FreeLiveViewModel> viewModels)
		{
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x0000E5BB File Offset: 0x0000C7BB
		public override void Initialize()
		{
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000294E4 File Offset: 0x000276E4
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x0000E5BD File Offset: 0x0000C7BD
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x0000E5C0 File Offset: 0x0000C7C0
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x0000E5C2 File Offset: 0x0000C7C2
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
		public override void Reverse()
		{
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x0000E5C6 File Offset: 0x0000C7C6
		public void RemoveViewModel(int index)
		{
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x0000E5C8 File Offset: 0x0000C7C8
		public int GetIndexOfViewModel(string messageId, string userId)
		{
			return 0;
		}

		// Token: 0x040017AA RID: 6058
		[SerializeField]
		private FreeLiveFactory _freeLiveFactory;

		// Token: 0x040017AB RID: 6059
		private List<FreeLiveViewModel> _viewModels;
	}
}
