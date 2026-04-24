using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A85 RID: 2693
	public class CollectionBonusChestBuyButton : MonoBehaviour
	{
		// Token: 0x06005B90 RID: 23440 RVA: 0x0001DEAE File Offset: 0x0001C0AE
		public void Initialize(int chestIndex, int starCount, bool isActive)
		{
		}

		// Token: 0x06005B91 RID: 23441 RVA: 0x0001DEB0 File Offset: 0x0001C0B0
		private void OnButtonClicked()
		{
		}

		// Token: 0x040034B9 RID: 13497
		[SerializeField]
		private Button _button;

		// Token: 0x040034BA RID: 13498
		[SerializeField]
		private TextMeshPro _starCountText;

		// Token: 0x040034BB RID: 13499
		[SerializeField]
		private Transform _activeButtonTransform;

		// Token: 0x040034BC RID: 13500
		[SerializeField]
		private Transform _inactiveButtonTransform;

		// Token: 0x040034BD RID: 13501
		private int _chestIndex;

		// Token: 0x040034BE RID: 13502
		private int _chestStarCount;

		// Token: 0x040034BF RID: 13503
		private bool _isActive;
	}
}
