using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Ice
{
	// Token: 0x02000097 RID: 151
	public class EditorIceItem : EditorABlockerItem
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00002DC2 File Offset: 0x00000FC2
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00002DC5 File Offset: 0x00000FC5
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002DC8 File Offset: 0x00000FC8
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00002DCA File Offset: 0x00000FCA
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00002DCC File Offset: 0x00000FCC
		public void Prepare(Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, int id)
		{
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00002DCE File Offset: 0x00000FCE
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00002DD0 File Offset: 0x00000FD0
		public override void Show()
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002DD2 File Offset: 0x00000FD2
		public override void Hide()
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00002DD7 File Offset: 0x00000FD7
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00002DDA File Offset: 0x00000FDA
		public int GetId()
		{
			return 0;
		}

		// Token: 0x04000234 RID: 564
		private EditorIceView _iceView;

		// Token: 0x04000235 RID: 565
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000236 RID: 566
		private int _id;
	}
}
