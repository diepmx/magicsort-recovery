using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A96 RID: 2710
	public class CollectionMoreInformationPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005C1D RID: 23581 RVA: 0x0001E078 File Offset: 0x0001C278
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005C1E RID: 23582 RVA: 0x0001E07A File Offset: 0x0001C27A
		private void OnLearnMoreButtonClicked()
		{
		}

		// Token: 0x06005C1F RID: 23583 RVA: 0x0001E07C File Offset: 0x0001C27C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005C20 RID: 23584 RVA: 0x0001E07F File Offset: 0x0001C27F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x0001E082 File Offset: 0x0001C282
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003567 RID: 13671
		[SerializeField]
		private Button _learnMoreButton;

		// Token: 0x04003568 RID: 13672
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
