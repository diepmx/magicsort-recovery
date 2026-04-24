using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.ItemParts.Scripts.FrogPath;
using Modules.Contexts.GamePlay.Board.ItemParts.Scripts.Shadow;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Frog;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.Blob;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x02000409 RID: 1033
	public class ItemPartFactory : IService, IInitializable, IDisposable
	{
		// Token: 0x0600193F RID: 6463 RVA: 0x00008ADF File Offset: 0x00006CDF
		public ItemPartFactory(ItemPartPairs itemPartPairs)
		{
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x00008AE7 File Offset: 0x00006CE7
		public void Initialize()
		{
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00008AE9 File Offset: 0x00006CE9
		public ShadowItemPart GetShadowItem()
		{
			return null;
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00008AEC File Offset: 0x00006CEC
		public FrogPathItem GetFrogPathItem(FrogType frogType)
		{
			return null;
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00008AEF File Offset: 0x00006CEF
		public WaterLineItemPart GetWaterLineItemPart(Color color)
		{
			return null;
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x00008AF2 File Offset: 0x00006CF2
		public BlobItemPart GetBlobItemPart(int sortOrder)
		{
			return null;
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00008AF5 File Offset: 0x00006CF5
		private AItemPart GetItemPart(ItemPartType itemPartType)
		{
			return null;
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00008AF8 File Offset: 0x00006CF8
		private void ReturnItemPart(AItemPart itemPart)
		{
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00008AFA File Offset: 0x00006CFA
		public void Dispose()
		{
		}

		// Token: 0x04000D94 RID: 3476
		private readonly ItemPartPairs _itemPartPairs;

		// Token: 0x04000D95 RID: 3477
		private Dictionary<ItemPartType, IPool<AItemPart>> _itemPartPools;

		// Token: 0x04000D96 RID: 3478
		private BasicGameObject _itemPartPoolsParent;
	}
}
