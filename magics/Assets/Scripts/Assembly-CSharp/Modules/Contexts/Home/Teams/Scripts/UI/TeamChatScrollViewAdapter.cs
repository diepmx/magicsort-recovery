using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200055C RID: 1372
	public class TeamChatScrollViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x0000DFB0 File Offset: 0x0000C1B0
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x0000DFB3 File Offset: 0x0000C1B3
		public void SetMessages(List<TeamsChatMessageViewModel> messages, bool insertEmptyMessageToTop)
		{
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x0000DFB5 File Offset: 0x0000C1B5
		public void AddMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x0000DFB7 File Offset: 0x0000C1B7
		public void RemoveMessage(int index)
		{
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x0000DFB9 File Offset: 0x0000C1B9
		public int GetIndexOf(string messageId)
		{
			return 0;
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		public override void Initialize()
		{
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000293AC File Offset: 0x000275AC
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x0000DFBE File Offset: 0x0000C1BE
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x0000DFC1 File Offset: 0x0000C1C1
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x0000DFC3 File Offset: 0x0000C1C3
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x0000DFC5 File Offset: 0x0000C1C5
		public override void Reverse()
		{
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000293C4 File Offset: 0x000275C4
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x0000DFC7 File Offset: 0x0000C1C7
		public bool IsElementHelpableAt(int i)
		{
			return false;
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x0000DFCA File Offset: 0x0000C1CA
		public bool HasElementClaimableTicketAt(int i)
		{
			return false;
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x0000DFCD File Offset: 0x0000C1CD
		public bool TryInsertEmptyMessageTop()
		{
			return false;
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		public bool TryRemoveEmptyMessageFromTop()
		{
			return false;
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x0000DFD3 File Offset: 0x0000C1D3
		private int GetPrefabTypeByIndex(int index)
		{
			return 0;
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x0000DFD6 File Offset: 0x0000C1D6
		public void Clear()
		{
		}

		// Token: 0x0400162E RID: 5678
		[SerializeField]
		private TeamChatMessageViewFactory _factory;

		// Token: 0x0400162F RID: 5679
		[SerializeField]
		private TeamTextChatMessageView _sentMessage;

		// Token: 0x04001630 RID: 5680
		[SerializeField]
		private TeamTextChatMessageView _receivedMessage;

		// Token: 0x04001631 RID: 5681
		[SerializeField]
		private TMP_FontAsset[] _fonts;

		// Token: 0x04001632 RID: 5682
		private List<TeamsChatMessageViewModel> _messages;

		// Token: 0x04001633 RID: 5683
		private Dictionary<int, Vector3> _elementLookUp;
	}
}
