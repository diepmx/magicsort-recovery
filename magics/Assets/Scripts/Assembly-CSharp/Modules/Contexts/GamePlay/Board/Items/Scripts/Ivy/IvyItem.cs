using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Ivy
{
	// Token: 0x02000459 RID: 1113
	public class IvyItem : ABlockerItem
	{
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x00009F58 File Offset: 0x00008158
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x00009F5B File Offset: 0x0000815B
		public int Height
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x00009F5E File Offset: 0x0000815E
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00009F60 File Offset: 0x00008160
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x00009F62 File Offset: 0x00008162
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x00009F64 File Offset: 0x00008164
		public override void OnAnyMoveStarted(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x00009F66 File Offset: 0x00008166
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x00009F69 File Offset: 0x00008169
		public override bool IsSelectableAsTarget(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x00009F6C File Offset: 0x0000816C
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00009F6E File Offset: 0x0000816E
		public override void Show()
		{
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00009F70 File Offset: 0x00008170
		public override void Hide()
		{
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00009F72 File Offset: 0x00008172
		private void Complete()
		{
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x00009F74 File Offset: 0x00008174
		private void RemoveFromCells()
		{
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00009F76 File Offset: 0x00008176
		private void CompleteBySnitch()
		{
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00009F78 File Offset: 0x00008178
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00009F7A File Offset: 0x0000817A
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00009F7D File Offset: 0x0000817D
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00009F7F File Offset: 0x0000817F
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x04000FC7 RID: 4039
		private IvyView _ivyView;

		// Token: 0x04000FC8 RID: 4040
		private BottleItem _belongingBottle;

		// Token: 0x04000FC9 RID: 4041
		private Vector3 _viewOffset;

		// Token: 0x04000FCA RID: 4042
		private bool _isOnQuestionMark;

		// Token: 0x04000FCB RID: 4043
		private int _state;

		// Token: 0x04000FCC RID: 4044
		private ColorId _colorId;
	}
}
