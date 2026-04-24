using System;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A9A RID: 2714
	public class CollectionThemeCompletedPopUpArguments : PopUpArguments
	{
		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06005C3F RID: 23615 RVA: 0x0001E0EF File Offset: 0x0001C2EF
		// (set) Token: 0x06005C40 RID: 23616 RVA: 0x0001E0F7 File Offset: 0x0001C2F7
		public CollectionThemeData ThemeData { get; set; }

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06005C41 RID: 23617 RVA: 0x0001E100 File Offset: 0x0001C300
		// (set) Token: 0x06005C42 RID: 23618 RVA: 0x0001E108 File Offset: 0x0001C308
		public RewardModel ThemeReward { get; set; }

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06005C43 RID: 23619 RVA: 0x0001E111 File Offset: 0x0001C311
		// (set) Token: 0x06005C44 RID: 23620 RVA: 0x0001E119 File Offset: 0x0001C319
		public Sprite ThemeIcon { get; set; }

		// Token: 0x06005C45 RID: 23621 RVA: 0x0001E122 File Offset: 0x0001C322
		public CollectionThemeCompletedPopUpArguments(CollectionThemeData theme, RewardModel themeReward, Sprite themeIcon)
		{
		}
	}
}
