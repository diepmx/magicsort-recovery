using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.UI.Common.Scripts.Cauldron
{
	// Token: 0x02000713 RID: 1811
	public class SortingGroupSetter : MonoBehaviour
	{
		// Token: 0x060038F6 RID: 14582 RVA: 0x00012DC4 File Offset: 0x00010FC4
		public void SetFrontSortingOrder()
		{
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x00012DC6 File Offset: 0x00010FC6
		public void SetBackSortingOrder()
		{
		}

		// Token: 0x0400206A RID: 8298
		[SerializeField]
		private int _sortingOrderBack;

		// Token: 0x0400206B RID: 8299
		[SerializeField]
		private int _sortingOrderFront;

		// Token: 0x0400206C RID: 8300
		[SerializeField]
		private SortingGroup _sortingGroup;
	}
}
