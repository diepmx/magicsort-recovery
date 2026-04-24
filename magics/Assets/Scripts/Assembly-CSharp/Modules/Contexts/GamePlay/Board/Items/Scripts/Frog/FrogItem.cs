using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.ItemParts.Scripts.FrogPath;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Frog
{
	// Token: 0x02000464 RID: 1124
	public class FrogItem : ABlockerItem
	{
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x0000A0DC File Offset: 0x000082DC
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x0000A0DF File Offset: 0x000082DF
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x0000A0E1 File Offset: 0x000082E1
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x0000A0E3 File Offset: 0x000082E3
		public void Prepare(Vector3 viewOffset, Sorting sorting, List<BottleItem> belongingBottles, FrogType frogType)
		{
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x0000A0E5 File Offset: 0x000082E5
		public override void OnAnyMoveStarted(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x0000A0E7 File Offset: 0x000082E7
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x0000A0EA File Offset: 0x000082EA
		public override bool IsSelectableAsTarget(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x0000A0ED File Offset: 0x000082ED
		public void AddFrogPathItemToBottle(BottleItem currentBottle, FrogPathItem frogPathItem)
		{
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x0000A0EF File Offset: 0x000082EF
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x0000A0F1 File Offset: 0x000082F1
		public override void Show()
		{
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x0000A0F3 File Offset: 0x000082F3
		public override void Hide()
		{
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x0000A0F5 File Offset: 0x000082F5
		private void Complete()
		{
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x0000A0F7 File Offset: 0x000082F7
		private void RemoveFromCells()
		{
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x0000A0F9 File Offset: 0x000082F9
		private void CompleteBySnitch()
		{
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x0000A0FB File Offset: 0x000082FB
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x0000A0FD File Offset: 0x000082FD
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x0000A100 File Offset: 0x00008300
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0000A102 File Offset: 0x00008302
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0400100E RID: 4110
		private FrogView _view;

		// Token: 0x0400100F RID: 4111
		private BottleItem _currentBottle;

		// Token: 0x04001010 RID: 4112
		private int _currentBottleIndex;

		// Token: 0x04001011 RID: 4113
		private List<BottleItem> _belongingBottles;

		// Token: 0x04001012 RID: 4114
		private Vector3 _viewOffset;

		// Token: 0x04001013 RID: 4115
		private bool _isOnQuestionMark;

		// Token: 0x04001014 RID: 4116
		private FrogType _frogType;

		// Token: 0x04001015 RID: 4117
		private BottleCollection _bottleCollection;

		// Token: 0x04001016 RID: 4118
		private int _direction;

		// Token: 0x04001017 RID: 4119
		private List<FrogPathItem> _frogPathItems;
	}
}
