using System;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A92 RID: 2706
	public class CollectionCompletedPopUpArguments : PopUpArguments
	{
		// Token: 0x06005BE7 RID: 23527 RVA: 0x0001DFE8 File Offset: 0x0001C1E8
		public CollectionCompletedPopUpArguments(string collectionName, string tokenName, RewardModel collectionReward, Sprite tokenSprite)
		{
		}

		// Token: 0x04003518 RID: 13592
		public readonly string CollectionName;

		// Token: 0x04003519 RID: 13593
		public readonly string TokenName;

		// Token: 0x0400351A RID: 13594
		public readonly RewardModel CollectionReward;

		// Token: 0x0400351B RID: 13595
		public readonly Sprite TokenSprite;
	}
}
