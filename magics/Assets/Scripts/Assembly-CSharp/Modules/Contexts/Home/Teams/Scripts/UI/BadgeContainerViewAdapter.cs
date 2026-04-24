using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000550 RID: 1360
	public class BadgeContainerViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x0000DEAE File Offset: 0x0000C0AE
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x0000DEB1 File Offset: 0x0000C0B1
		public override void Initialize()
		{
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x0000DEB3 File Offset: 0x0000C0B3
		public void SetViewModels(List<BadgeContainerViewModel> viewModels)
		{
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x00029394 File Offset: 0x00027594
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x0000DEB5 File Offset: 0x0000C0B5
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x0000DEB8 File Offset: 0x0000C0B8
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x0000DEBA File Offset: 0x0000C0BA
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x0000DEBC File Offset: 0x0000C0BC
		public override void Reverse()
		{
		}

		// Token: 0x040015E4 RID: 5604
		[SerializeField]
		private BadgeContainerViewFactory _factory;

		// Token: 0x040015E5 RID: 5605
		private List<BadgeContainerViewModel> _viewModels;
	}
}
