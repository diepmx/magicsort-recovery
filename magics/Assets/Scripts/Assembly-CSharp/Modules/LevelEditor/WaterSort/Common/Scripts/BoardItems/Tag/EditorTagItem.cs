using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Tag
{
	// Token: 0x02000089 RID: 137
	public class EditorTagItem : EditorABlockerItem
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00002BFC File Offset: 0x00000DFC
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00002BFF File Offset: 0x00000DFF
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00002C02 File Offset: 0x00000E02
		protected override void OnInitialize()
		{
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00002C04 File Offset: 0x00000E04
		protected override void OnSpawn()
		{
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00002C06 File Offset: 0x00000E06
		public void Prepare(Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00002C08 File Offset: 0x00000E08
		protected override void OnRecycle()
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00002C0A File Offset: 0x00000E0A
		public override void Show()
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00002C0C File Offset: 0x00000E0C
		public override void Hide()
		{
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00002C0E File Offset: 0x00000E0E
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00002C11 File Offset: 0x00000E11
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000278BC File Offset: 0x00025ABC
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x04000206 RID: 518
		private EditorTagView _tagView;

		// Token: 0x04000207 RID: 519
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000208 RID: 520
		private ColorId _colorId;
	}
}
