using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200054A RID: 1354
	public class TeamsAskCardThemeViewAdapter : ScrollViewAdapter
	{
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060028F4 RID: 10484 RVA: 0x0000DE25 File Offset: 0x0000C025
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x0000DE28 File Offset: 0x0000C028
		public void SetViewModels(List<TeamsAskCardThemeViewModel> viewModels)
		{
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x0000DE2A File Offset: 0x0000C02A
		public override void Initialize()
		{
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x0002934C File Offset: 0x0002754C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x0000DE2C File Offset: 0x0000C02C
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x0000DE2F File Offset: 0x0000C02F
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x0000DE31 File Offset: 0x0000C031
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x0000DE33 File Offset: 0x0000C033
		public override void Reverse()
		{
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x00029364 File Offset: 0x00027564
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x040015D2 RID: 5586
		[SerializeField]
		private TeamsAskCardThemeViewFactory _viewFactory;

		// Token: 0x040015D3 RID: 5587
		private List<TeamsAskCardThemeViewModel> _viewModels;
	}
}
