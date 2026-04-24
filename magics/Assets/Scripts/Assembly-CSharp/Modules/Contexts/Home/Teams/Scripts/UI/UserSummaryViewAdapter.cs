using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200058D RID: 1421
	public class UserSummaryViewAdapter : ScrollViewAdapter
	{
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x0000E4B7 File Offset: 0x0000C6B7
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x0000E4BA File Offset: 0x0000C6BA
		public override void Initialize()
		{
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x0000E4BC File Offset: 0x0000C6BC
		public void SetViewModels(List<TeamMemberViewModel> viewModels, bool showHelp)
		{
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000294B4 File Offset: 0x000276B4
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x0000E4BE File Offset: 0x0000C6BE
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x0000E4C1 File Offset: 0x0000C6C1
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x0000E4C3 File Offset: 0x0000C6C3
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x0000E4C5 File Offset: 0x0000C6C5
		public override void Reverse()
		{
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x0000E4C7 File Offset: 0x0000C6C7
		public void GetIndexByUserId(string userId, out int index)
		{
			index = 0;
		}

		// Token: 0x04001788 RID: 6024
		[SerializeField]
		private UserSummaryViewFactory _factory;

		// Token: 0x04001789 RID: 6025
		private List<TeamMemberViewModel> _viewModels;

		// Token: 0x0400178A RID: 6026
		private bool _showHelp;
	}
}
