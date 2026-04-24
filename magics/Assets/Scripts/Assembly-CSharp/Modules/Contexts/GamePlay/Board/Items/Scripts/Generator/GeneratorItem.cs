using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Generator
{
	// Token: 0x02000460 RID: 1120
	public class GeneratorItem : ABlockerItem
	{
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x0000A04A File Offset: 0x0000824A
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x0000A04D File Offset: 0x0000824D
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0000A04F File Offset: 0x0000824F
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0000A051 File Offset: 0x00008251
		public void Prepare(Vector3 viewOffset, Sorting frontSorting, Sorting backSorting, BottleItem belongingBottle, Stack<ColorId> colorIds)
		{
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0000A053 File Offset: 0x00008253
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0000A055 File Offset: 0x00008255
		public override void OnShuffleSelected()
		{
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0000A057 File Offset: 0x00008257
		public override void OnShuffleDeselected()
		{
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0000A059 File Offset: 0x00008259
		public override void OnBottleSelectedAsOrigin()
		{
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0000A05B File Offset: 0x0000825B
		public override void OnBottleDeselectedAsOrigin()
		{
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0000A05D File Offset: 0x0000825D
		public override void OnOriginBottleReturnToInitialPosition(Selection selection)
		{
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0000A05F File Offset: 0x0000825F
		public void PlayFillAnimation(int previousWaterHeight, ColorId colorId)
		{
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0000A061 File Offset: 0x00008261
		public Tween PlayExplosionAnimation(int previousWaterHeight, ColorId colorId)
		{
			return null;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x00028E54 File Offset: 0x00027054
		private SoundType GetSoundType()
		{
			return SoundType.None;
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0000A064 File Offset: 0x00008264
		public void PlayShuffleAnimation()
		{
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0000A066 File Offset: 0x00008266
		public void ResetExplosion()
		{
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0000A068 File Offset: 0x00008268
		private void Complete(int previousWaterHeight, ColorId colorId)
		{
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0000A06A File Offset: 0x0000826A
		public override void OnBeforeUndoLastWaterPour(int waterHeight, ColorId topWaterColorId)
		{
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0000A06C File Offset: 0x0000826C
		public override bool IsAllowShuffle()
		{
			return false;
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0000A06F File Offset: 0x0000826F
		public Stack<ColorId> GetWaterColorIds()
		{
			return null;
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0000A072 File Offset: 0x00008272
		public int GetWaterHeight()
		{
			return 0;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0000A075 File Offset: 0x00008275
		public void AddWaterColorId(int height, ColorId colorId)
		{
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0000A077 File Offset: 0x00008277
		public void RemoveWaterColorIds()
		{
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0000A079 File Offset: 0x00008279
		public override bool HasHidingWaters()
		{
			return false;
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x0000A07C File Offset: 0x0000827C
		public override bool IsIntersect(Vector3 worldPosition)
		{
			return false;
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0000A07F File Offset: 0x0000827F
		public override void UpdateBounds()
		{
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0000A081 File Offset: 0x00008281
		public override bool HasReturnOffset()
		{
			return false;
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x00028E6C File Offset: 0x0002706C
		public override Vector3 GetBottleReturnOffset()
		{
			return default(Vector3);
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x0000A084 File Offset: 0x00008284
		public override void Show()
		{
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x0000A086 File Offset: 0x00008286
		public override void Hide()
		{
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x0000A088 File Offset: 0x00008288
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x04000FF8 RID: 4088
		private GeneratorView _generatorView;

		// Token: 0x04000FF9 RID: 4089
		private BottleItem _belongingBottle;

		// Token: 0x04000FFA RID: 4090
		private Stack<ColorId> _colorIds;

		// Token: 0x04000FFB RID: 4091
		private SortingService _sortingService;

		// Token: 0x04000FFC RID: 4092
		private Bounds _bounds;
	}
}
