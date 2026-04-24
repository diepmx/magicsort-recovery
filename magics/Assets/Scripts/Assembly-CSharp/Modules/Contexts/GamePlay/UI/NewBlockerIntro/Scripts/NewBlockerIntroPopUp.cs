using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EasyButtons;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.NewBlockerIntro.Scripts
{
	// Token: 0x020002E9 RID: 745
	public class NewBlockerIntroPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D97 RID: 3479 RVA: 0x00005363 File Offset: 0x00003563
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00005365 File Offset: 0x00003565
		[Button]
		public void ShowItem(ItemType itemType)
		{
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00005367 File Offset: 0x00003567
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0000536A File Offset: 0x0000356A
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0000536D File Offset: 0x0000356D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04000694 RID: 1684
		[SerializeField]
		private List<BoardItemTypeAndGameObject> _boardItemTypeAndGameObjects;

		// Token: 0x04000695 RID: 1685
		[SerializeField]
		private TextMeshPro _descriptionText;

		// Token: 0x04000696 RID: 1686
		[SerializeField]
		private TextMeshPro _titleText;
	}
}
