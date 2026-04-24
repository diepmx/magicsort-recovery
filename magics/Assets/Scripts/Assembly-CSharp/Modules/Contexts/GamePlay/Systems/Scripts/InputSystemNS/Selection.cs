using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000334 RID: 820
	public class Selection
	{
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00005992 File Offset: 0x00003B92
		public bool IsItMove
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x00005995 File Offset: 0x00003B95
		public bool IsSelectedOriginBottle
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x00005998 File Offset: 0x00003B98
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x000059A0 File Offset: 0x00003BA0
		public BottleItem OriginBottle { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x000059A9 File Offset: 0x00003BA9
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x000059B1 File Offset: 0x00003BB1
		public BottleItem TargetBottle { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x000059BA File Offset: 0x00003BBA
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x000059C2 File Offset: 0x00003BC2
		public bool IsStartedToProcess { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x000059CB File Offset: 0x00003BCB
		public BottleCollection BottleCollection { get; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x000059D3 File Offset: 0x00003BD3
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x000059DB File Offset: 0x00003BDB
		public SelectionResult SelectionResult { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x000059E4 File Offset: 0x00003BE4
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x000059EC File Offset: 0x00003BEC
		public bool IsSelectionCompleted { get; private set; }

		// Token: 0x06000F92 RID: 3986 RVA: 0x000059F5 File Offset: 0x00003BF5
		public Selection(BottleCollection bottleCollection, bool isDaily)
		{
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000059FD File Offset: 0x00003BFD
		public bool CanSelectAsOrigin(BottleItem originBottle)
		{
			return false;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00005A00 File Offset: 0x00003C00
		public void SelectAsOrigin(BottleItem bottleItem)
		{
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00005A02 File Offset: 0x00003C02
		public bool CanSelectAsTarget(BottleItem targetBottle, BottleItem originBottle)
		{
			return false;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00005A05 File Offset: 0x00003C05
		public void SelectAsTarget(BottleItem targetBottle)
		{
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00005A07 File Offset: 0x00003C07
		public void CompleteSelection()
		{
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00005A09 File Offset: 0x00003C09
		public void Deselect()
		{
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00005A0B File Offset: 0x00003C0B
		public void ApplySelection()
		{
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00005A0D File Offset: 0x00003C0D
		public Tween ReverseSelection()
		{
			return null;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00005A10 File Offset: 0x00003C10
		public bool TryCancel()
		{
			return false;
		}

		// Token: 0x0400088C RID: 2188
		private readonly ISelectionAnimationHandler _selectionAnimationHandler;
	}
}
