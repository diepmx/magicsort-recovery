using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Infrastructure.Common.Scripts.Component;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x02000342 RID: 834
	public class SnitchTargetFinder
	{
		// Token: 0x0600111A RID: 4378 RVA: 0x000063CF File Offset: 0x000045CF
		public SnitchTargetFinder(BottleCollections bottleCollections)
		{
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000063D7 File Offset: 0x000045D7
		public SnitchTarget GetNormalSnitchTarget(SnitchItem normalSnitch = null)
		{
			return null;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000063DA File Offset: 0x000045DA
		public SnitchTarget GetExternalNormalSnitchTarget(ExternalSnitchObject normalSnitch)
		{
			return null;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000063DD File Offset: 0x000045DD
		private SnitchTarget GetFixedNormalSnitchTarget(List<int> fixedTargetBottles, List<int> targetCellIndices)
		{
			return null;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000063E0 File Offset: 0x000045E0
		private SnitchTarget GetRandomNormalSnitchTarget(SnitchItem snitchItem = null)
		{
			return null;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x000063E3 File Offset: 0x000045E3
		private SnitchTarget GetDummyNormalSnitchTarget(ExternalSnitchObject normalSnitch = null)
		{
			return null;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x000063E6 File Offset: 0x000045E6
		public AItem GetRedSnitchTargetItem(SnitchItem redSnitch = null)
		{
			return null;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x000063E9 File Offset: 0x000045E9
		public AItem GetExternalRedSnitchTargetItem(ExternalSnitchObject redSnitch)
		{
			return null;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x000063EC File Offset: 0x000045EC
		private List<ABlockerItem> GetRedSnitchTargetBlockers(bool forceTarget)
		{
			return null;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x000063EF File Offset: 0x000045EF
		private List<ABlockerItem> GetRedSnitchTargetBlockersByBottleIndices(IEnumerable<int> bottleIndices, bool onlyVisibleBlockers, bool forceTarget)
		{
			return null;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x000063F2 File Offset: 0x000045F2
		private List<ABlockerItem> GetRedSnitchTargetBlockersByBottle(BottleItem bottleItem, bool onlyVisibleBlockers = true)
		{
			return null;
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x000063F5 File Offset: 0x000045F5
		private List<ABlockerItem> GetRedSnitchTargetOverlayBlockers(ExternalSnitchObject redSnitch)
		{
			return null;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x000063F8 File Offset: 0x000045F8
		private void SortBlockers(List<ABlockerItem> blockers, bool forceTarget)
		{
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x000063FA File Offset: 0x000045FA
		private int GetBlockerPriorityScore(ABlockerItem blocker, bool forceTarget)
		{
			return 0;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x000063FD File Offset: 0x000045FD
		private BottleItem GetMaxQuestionMarkBottle()
		{
			return null;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00006400 File Offset: 0x00004600
		private BottleItem GetMaxQuestionMarkBottle(IEnumerable<int> bottleIndices)
		{
			return null;
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00006403 File Offset: 0x00004603
		private BottleItem GetBottleFromIndex(int index)
		{
			return null;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00006406 File Offset: 0x00004606
		private bool IsBottleUnderBlocker(BottleItem bottleItem)
		{
			return false;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00006409 File Offset: 0x00004609
		public void LockItem(AItem item)
		{
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0000640B File Offset: 0x0000460B
		public void UnlockItem(AItem item)
		{
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x0000640D File Offset: 0x0000460D
		public void AddSelectedBlockerType(ItemType type)
		{
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0002836C File Offset: 0x0002656C
		public ValueTuple<Cell, BottleItem> GetRandomFallbackSnitchSpawnTarget(bool includeQuestionMarkCells)
		{
			return default(ValueTuple<Cell, BottleItem>);
		}

		// Token: 0x04000986 RID: 2438
		private BottleCollections _bottleCollections;

		// Token: 0x04000987 RID: 2439
		private List<ItemType> _selectedBlockerTypes;

		// Token: 0x04000988 RID: 2440
		private List<AItem> _lockedSnitchTargets;
	}
}
