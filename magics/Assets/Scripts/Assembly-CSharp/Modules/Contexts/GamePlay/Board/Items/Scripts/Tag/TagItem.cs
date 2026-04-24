using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Tag
{
	// Token: 0x0200043E RID: 1086
	public class TagItem : ABlockerItem
	{
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x0000965E File Offset: 0x0000785E
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00009661 File Offset: 0x00007861
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x00009663 File Offset: 0x00007863
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00009665 File Offset: 0x00007865
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x00009667 File Offset: 0x00007867
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x00009669 File Offset: 0x00007869
		public override void PlayLevelEntranceAnimation()
		{
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0000966B File Offset: 0x0000786B
		public override void OnBottleMove(int pourableHeight, bool isLeft, float animationDuration)
		{
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x0000966D File Offset: 0x0000786D
		public override void OnAnyBottleCompleted(BottleItem completedBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x0000966F File Offset: 0x0000786F
		public override void OnBottleCompleted()
		{
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00009671 File Offset: 0x00007871
		public override void UndoComplete()
		{
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00009673 File Offset: 0x00007873
		private void Complete(bool undoable)
		{
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00009675 File Offset: 0x00007875
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00009678 File Offset: 0x00007878
		public override bool IsAllowShuffle()
		{
			return false;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00028CA8 File Offset: 0x00026EA8
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x0000967B File Offset: 0x0000787B
		public override void Show()
		{
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x0000967D File Offset: 0x0000787D
		public override void Hide()
		{
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x0000967F File Offset: 0x0000787F
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00009682 File Offset: 0x00007882
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00009685 File Offset: 0x00007885
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00009687 File Offset: 0x00007887
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x0000968A File Offset: 0x0000788A
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x04000EDD RID: 3805
		private TagView _tagView;

		// Token: 0x04000EDE RID: 3806
		private BottleItem _belongingBottle;

		// Token: 0x04000EDF RID: 3807
		private ColorId _colorId;
	}
}
