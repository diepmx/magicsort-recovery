using System;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Carpet
{
	// Token: 0x020000A6 RID: 166
	public class EditorCarpetItem : EditorABlockerItem
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00002FB7 File Offset: 0x000011B7
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00002FBA File Offset: 0x000011BA
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00002FBD File Offset: 0x000011BD
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00002FBF File Offset: 0x000011BF
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00002FC1 File Offset: 0x000011C1
		public void Prepare(Vector3 localPosition, EditorBottleItem belongingBottle, int id)
		{
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00002FC3 File Offset: 0x000011C3
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00002FC5 File Offset: 0x000011C5
		public override void Show()
		{
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00002FC7 File Offset: 0x000011C7
		public override void Hide()
		{
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00002FC9 File Offset: 0x000011C9
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00002FCC File Offset: 0x000011CC
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00002FCF File Offset: 0x000011CF
		public int GetId()
		{
			return 0;
		}

		// Token: 0x04000262 RID: 610
		private EditorCarpetView _carpetView;

		// Token: 0x04000263 RID: 611
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000264 RID: 612
		private int _id;
	}
}
