using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000568 RID: 1384
	public class JoinRequestViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060029CB RID: 10699 RVA: 0x0000E0C9 File Offset: 0x0000C2C9
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x0000E0CC File Offset: 0x0000C2CC
		public void SetRequests(List<TeamJoinRequestInfo> requests)
		{
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x0000E0CE File Offset: 0x0000C2CE
		public override void Initialize()
		{
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x0002940C File Offset: 0x0002760C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x0000E0D3 File Offset: 0x0000C2D3
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x0000E0D7 File Offset: 0x0000C2D7
		public override void Reverse()
		{
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x0000E0D9 File Offset: 0x0000C2D9
		public int GetIndexByRequestId(string requestId)
		{
			return 0;
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x0000E0DC File Offset: 0x0000C2DC
		public void RemoveRequest(int index)
		{
		}

		// Token: 0x0400168C RID: 5772
		[SerializeField]
		private RequestViewFactory _factory;

		// Token: 0x0400168D RID: 5773
		private List<TeamJoinRequestInfo> _requests;
	}
}
