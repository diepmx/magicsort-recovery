using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x02000430 RID: 1072
	public class WoodboxKeyItem : ABlockerItem, IRevealableItem
	{
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x000092B7 File Offset: 0x000074B7
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x000092BA File Offset: 0x000074BA
		// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x000092C2 File Offset: 0x000074C2
		public bool IsRevealed { get; private set; }

		// Token: 0x06001AAA RID: 6826 RVA: 0x000092CB File Offset: 0x000074CB
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000092CD File Offset: 0x000074CD
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000092CF File Offset: 0x000074CF
		public void Prepare(Vector3 viewOffset, Sorting sorting, Cell belongingCell, WoodboxItem belongingWoodbox, WoodboxKeyType woodboxKeyType, BottleItem belongingBottle, int blockerVariant)
		{
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000092D1 File Offset: 0x000074D1
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00028BC4 File Offset: 0x00026DC4
		public WoodboxKeyType GetWoodboxKeyType()
		{
			return (WoodboxKeyType)0;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000092D3 File Offset: 0x000074D3
		public override void OnWaterRotate(float rotation, Vector3 rotationRelatedWorldPosition, int index)
		{
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000092D5 File Offset: 0x000074D5
		public override void OnBottleWatersUpdated(WaterItem topWaterItem)
		{
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000092D7 File Offset: 0x000074D7
		private void Complete()
		{
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000092D9 File Offset: 0x000074D9
		private void CompleteBySnitch()
		{
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000092DB File Offset: 0x000074DB
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000092DD File Offset: 0x000074DD
		private void RevealItem()
		{
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000092DF File Offset: 0x000074DF
		public override void Show()
		{
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000092E1 File Offset: 0x000074E1
		public override void Hide()
		{
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000092E3 File Offset: 0x000074E3
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000092E6 File Offset: 0x000074E6
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000092E8 File Offset: 0x000074E8
		public int GetBelongingWoodboxSize()
		{
			return 0;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000092EB File Offset: 0x000074EB
		public WoodboxItem GetBelongingWoodbox()
		{
			return null;
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x000092EE File Offset: 0x000074EE
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000092F1 File Offset: 0x000074F1
		public void MarkAsBelongingWoodboxLockedBySnitch()
		{
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000092F3 File Offset: 0x000074F3
		private void PlayCompletedBySnitch()
		{
		}

		// Token: 0x04000E62 RID: 3682
		private WoodboxKeyView _woodboxKeyView;

		// Token: 0x04000E63 RID: 3683
		private WoodboxItem _belongingWoodbox;

		// Token: 0x04000E64 RID: 3684
		private Cell _belongingCell;

		// Token: 0x04000E65 RID: 3685
		private BottleItem _belongingBottle;

		// Token: 0x04000E66 RID: 3686
		private WoodboxKeyType _woodboxKeyType;

		// Token: 0x04000E67 RID: 3687
		private readonly Quaternion _initialRotation;

		// Token: 0x04000E68 RID: 3688
		private Vector3 _viewOffset;

		// Token: 0x04000E69 RID: 3689
		private bool _isOnQuestionMark;

		// Token: 0x04000E6A RID: 3690
		private const float QuestionMarkKeyRevealDelay = 0.4f;

		// Token: 0x04000E6B RID: 3691
		private bool _isBelongingWoodboxTargetedBySnitch;
	}
}
