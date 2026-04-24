using System;
using EasyButtons;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Tag
{
	// Token: 0x02000441 RID: 1089
	public class TagView : AItemView
	{
		// Token: 0x06001BF7 RID: 7159 RVA: 0x00009A24 File Offset: 0x00007C24
		public override void Initialize()
		{
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x00009A26 File Offset: 0x00007C26
		public override void Spawn()
		{
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x00009A28 File Offset: 0x00007C28
		public void Prepare(Sorting sorting, ColorId colorId)
		{
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00009A2A File Offset: 0x00007C2A
		public override void Recycle()
		{
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x00009A2C File Offset: 0x00007C2C
		public void PlayTagShakeAnimation()
		{
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x00009A2E File Offset: 0x00007C2E
		public void PlayBottleMoveTagAnimation(int pourCount, bool isLeft)
		{
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00009A30 File Offset: 0x00007C30
		public override void Show()
		{
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x00009A32 File Offset: 0x00007C32
		public override void Hide()
		{
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x00009A34 File Offset: 0x00007C34
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x00009A36 File Offset: 0x00007C36
		public void PlayLevelEntranceTagAnimation()
		{
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x00009A38 File Offset: 0x00007C38
		[Button]
		public void PlayTagColorFilledOnOtherBottleAnimation()
		{
		}

		// Token: 0x04000F14 RID: 3860
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000F15 RID: 3861
		[SerializeField]
		private TagItemAssets _tagItemAssets;

		// Token: 0x04000F16 RID: 3862
		[SerializeField]
		private SpriteRenderer _rope1Renderer;

		// Token: 0x04000F17 RID: 3863
		[SerializeField]
		private SpriteRenderer _rope2Renderer;

		// Token: 0x04000F18 RID: 3864
		[SerializeField]
		private SpriteRenderer _tagRenderer;

		// Token: 0x04000F19 RID: 3865
		[SerializeField]
		private Animation _tagAnimation;
	}
}
