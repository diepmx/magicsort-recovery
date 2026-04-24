using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A0D RID: 2573
	public class FriendsScrollViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x060056C9 RID: 22217 RVA: 0x0001C672 File Offset: 0x0001A872
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x060056CA RID: 22218 RVA: 0x0001C675 File Offset: 0x0001A875
		public List<IFriendScrollElementViewModel> ViewModels
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060056CB RID: 22219 RVA: 0x0001C678 File Offset: 0x0001A878
		public void SetViewModels(List<IFriendScrollElementViewModel> viewModels)
		{
		}

		// Token: 0x060056CC RID: 22220 RVA: 0x0001C67A File Offset: 0x0001A87A
		public override void Initialize()
		{
		}

		// Token: 0x060056CD RID: 22221 RVA: 0x0002A42C File Offset: 0x0002862C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x060056CE RID: 22222 RVA: 0x0002A444 File Offset: 0x00028644
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x060056CF RID: 22223 RVA: 0x0001C67C File Offset: 0x0001A87C
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x060056D0 RID: 22224 RVA: 0x0001C67F File Offset: 0x0001A87F
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x060056D1 RID: 22225 RVA: 0x0001C681 File Offset: 0x0001A881
		public override void UpdateView(BasicView view, object viewModel)
		{
		}

		// Token: 0x060056D2 RID: 22226 RVA: 0x0001C683 File Offset: 0x0001A883
		public override void Reverse()
		{
		}

		// Token: 0x060056D3 RID: 22227 RVA: 0x0001C685 File Offset: 0x0001A885
		private int GetViewIdByIndex(int index)
		{
			return 0;
		}

		// Token: 0x060056D4 RID: 22228 RVA: 0x0001C688 File Offset: 0x0001A888
		public void AddFriendViewModel(FriendElementViewModel friendViewModel, int index)
		{
		}

		// Token: 0x060056D5 RID: 22229 RVA: 0x0001C68A File Offset: 0x0001A88A
		public void RemoveViewModelAt(int removeIndex)
		{
		}

		// Token: 0x060056D6 RID: 22230 RVA: 0x0001C68C File Offset: 0x0001A88C
		public int GetIndexOf(IFriendScrollElementViewModel vm)
		{
			return 0;
		}

		// Token: 0x060056D7 RID: 22231 RVA: 0x0001C68F File Offset: 0x0001A88F
		public int GetIndexByUserId(string userId)
		{
			return 0;
		}

		// Token: 0x040031B4 RID: 12724
		[SerializeField]
		private FriendsScrollViewFactory _factory;

		// Token: 0x040031B5 RID: 12725
		private List<IFriendScrollElementViewModel> _viewModels;

		// Token: 0x040031B6 RID: 12726
		private Dictionary<int, Vector3> _elementSizeCache;
	}
}
