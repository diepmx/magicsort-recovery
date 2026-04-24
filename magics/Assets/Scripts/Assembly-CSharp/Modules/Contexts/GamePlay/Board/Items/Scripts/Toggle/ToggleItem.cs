using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Toggle
{
	// Token: 0x0200043B RID: 1083
	public class ToggleItem : ABlockerItem, ISpecialStuckResolver
	{
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x0000959A File Offset: 0x0000779A
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0000959D File Offset: 0x0000779D
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0000959F File Offset: 0x0000779F
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000095A1 File Offset: 0x000077A1
		public void Prepare(Vector3 viewOffset, BottleItem belongingBottle, bool isOn)
		{
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000095A3 File Offset: 0x000077A3
		public override void OnAnyMoveStarted(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x000095A5 File Offset: 0x000077A5
		private bool ShouldMakeMove(BottleItem originBottle, BottleItem targetBottle)
		{
			return false;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000095A8 File Offset: 0x000077A8
		private bool ShouldMakeInstantMove()
		{
			return false;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x000095AB File Offset: 0x000077AB
		private bool CheckMoveIsRepetitive(BottleItem originBottle, BottleItem targetBottle)
		{
			return false;
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000095AE File Offset: 0x000077AE
		private bool ShouldWaitBeforeToggleAnimation()
		{
			return false;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000095B1 File Offset: 0x000077B1
		private bool ShouldWaitForBottleAnimation()
		{
			return false;
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000095B4 File Offset: 0x000077B4
		private bool ShouldWaitForOverlayItemToReveal()
		{
			return false;
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000095B7 File Offset: 0x000077B7
		private bool ShouldWaitOverboardItemToReveal()
		{
			return false;
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000095BA File Offset: 0x000077BA
		private void IncreasePendingToggleRequests()
		{
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x000095BC File Offset: 0x000077BC
		private bool ShouldWaitForOverboardItemToReveal()
		{
			return false;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x000095BF File Offset: 0x000077BF
		public void TryPlayToggleAnimation()
		{
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x000095C1 File Offset: 0x000077C1
		private bool ShouldPlayToggleAnimation()
		{
			return false;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000095C4 File Offset: 0x000077C4
		private void ResetPendingToggleRequests()
		{
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000095C6 File Offset: 0x000077C6
		public override void OnBottleCompleted()
		{
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000095C8 File Offset: 0x000077C8
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x000095CA File Offset: 0x000077CA
		public override void OnBottleMove(int pourableHeight, bool isLeft, float animationDuration)
		{
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000095CC File Offset: 0x000077CC
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x000095CF File Offset: 0x000077CF
		public override bool IsSelectableAsTarget(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000095D2 File Offset: 0x000077D2
		public override void Show()
		{
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x000095D4 File Offset: 0x000077D4
		private void MakeInstantMove()
		{
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x000095D6 File Offset: 0x000077D6
		public override void Hide()
		{
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x000095D8 File Offset: 0x000077D8
		private void Complete()
		{
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000095DA File Offset: 0x000077DA
		private void OpenToggleAndComplete()
		{
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x000095DC File Offset: 0x000077DC
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000095DE File Offset: 0x000077DE
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x000095E1 File Offset: 0x000077E1
		public override void UndoBlockerBehavior(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000095E3 File Offset: 0x000077E3
		public override bool IsAllowShuffle()
		{
			return false;
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x000095E6 File Offset: 0x000077E6
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x000095E9 File Offset: 0x000077E9
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x00028C0C File Offset: 0x00026E0C
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x000095EB File Offset: 0x000077EB
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x000095EE File Offset: 0x000077EE
		public override void OnOriginBottleReturnToInitialPosition(Selection selection)
		{
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000095F0 File Offset: 0x000077F0
		public override void OnOverlayItemRevealed()
		{
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000095F2 File Offset: 0x000077F2
		public override void OnOverBoardItemRevealed()
		{
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000095F4 File Offset: 0x000077F4
		public void ResolveSpecialStuck()
		{
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000095F6 File Offset: 0x000077F6
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x04000EB8 RID: 3768
		private ToggleView _toggleView;

		// Token: 0x04000EB9 RID: 3769
		private BottleItem _belongingBottle;

		// Token: 0x04000EBA RID: 3770
		private bool _isOn;

		// Token: 0x04000EBB RID: 3771
		private int _pendingToggleRequests;

		// Token: 0x04000EBC RID: 3772
		private SortingService _sortingService;

		// Token: 0x04000EBD RID: 3773
		private Sequence _toggleSequence;

		// Token: 0x04000EBE RID: 3774
		private bool _waitForOverlayItemToReveal;

		// Token: 0x04000EBF RID: 3775
		private bool _waitForOverboardItemToReveal;

		// Token: 0x04000EC0 RID: 3776
		private bool _validMove;

		// Token: 0x04000EC1 RID: 3777
		private bool _isOverlayItemRevealed;
	}
}
