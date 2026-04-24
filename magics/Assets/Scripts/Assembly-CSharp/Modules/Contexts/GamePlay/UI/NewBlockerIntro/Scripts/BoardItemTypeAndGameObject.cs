using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.NewBlockerIntro.Scripts
{
	// Token: 0x020002E8 RID: 744
	[Serializable]
	public class BoardItemTypeAndGameObject
	{
		// Token: 0x0400068E RID: 1678
		public ItemType _itemType;

		// Token: 0x0400068F RID: 1679
		public GameObject _gameObject;

		// Token: 0x04000690 RID: 1680
		public bool _hasVariant;

		// Token: 0x04000691 RID: 1681
		public BlockerIntroVariant _blockerIntroVariant;

		// Token: 0x04000692 RID: 1682
		public string DescriptionKey;

		// Token: 0x04000693 RID: 1683
		public string TitleKey;
	}
}
