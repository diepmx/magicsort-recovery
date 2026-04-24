using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle
{
	// Token: 0x020000A9 RID: 169
	public class EditorBottleView : EditorAItemView
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00003078 File Offset: 0x00001278
		public float BottleBoundsHeightOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0000307F File Offset: 0x0000127F
		public float BottleBoundsHeightExtraMargin
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00003086 File Offset: 0x00001286
		public override void Initialize()
		{
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00003088 File Offset: 0x00001288
		public override void Show()
		{
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000308A File Offset: 0x0000128A
		public override void Hide()
		{
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000308C File Offset: 0x0000128C
		public override void Spawn()
		{
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000308E File Offset: 0x0000128E
		public void Prepare(int height, int bottleAndWaterVariant, int frontSortOrder, int backSortOrder)
		{
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00003090 File Offset: 0x00001290
		public override void Recycle()
		{
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00003092 File Offset: 0x00001292
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00003094 File Offset: 0x00001294
		private void SetBottleHeightAndVariant(int height, int variant)
		{
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00003096 File Offset: 0x00001296
		private void EnableBottleVisuals(BottleByHeight bottleByHeight)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00003098 File Offset: 0x00001298
		private void DisableBottleVisuals(BottleByHeight bottleByHeight)
		{
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000309A File Offset: 0x0000129A
		public void HideBottle()
		{
		}

		// Token: 0x04000273 RID: 627
		[SerializeField]
		private SpriteRenderer _spriteRendererFront;

		// Token: 0x04000274 RID: 628
		[SerializeField]
		private List<BottleByHeight> _bottleByHeights;

		// Token: 0x04000275 RID: 629
		private BottleByHeight _bottleByHeight;

		// Token: 0x04000276 RID: 630
		private float _bottleBoundsHeightOffset;

		// Token: 0x04000277 RID: 631
		private float _bottleBoundsHeightExtraMargin;
	}
}
