using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Application.UI
{
	// Token: 0x02000B54 RID: 2900
	public class SoftUpdatePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060063C4 RID: 25540 RVA: 0x00020763 File Offset: 0x0001E963
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060063C5 RID: 25541 RVA: 0x00020765 File Offset: 0x0001E965
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060063C6 RID: 25542 RVA: 0x00020768 File Offset: 0x0001E968
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060063C7 RID: 25543 RVA: 0x0002076B File Offset: 0x0001E96B
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060063C8 RID: 25544 RVA: 0x0002076E File Offset: 0x0001E96E
		private void Awake()
		{
		}

		// Token: 0x060063C9 RID: 25545 RVA: 0x00020770 File Offset: 0x0001E970
		private void OnDestroy()
		{
		}

		// Token: 0x060063CA RID: 25546 RVA: 0x00020772 File Offset: 0x0001E972
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x060063CB RID: 25547 RVA: 0x00020774 File Offset: 0x0001E974
		private void OnUpdateButtonSelected()
		{
		}

		// Token: 0x040039B0 RID: 14768
		[SerializeField]
		private Button[] _updateButtons;

		// Token: 0x040039B1 RID: 14769
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x040039B2 RID: 14770
		private TaskCompletionSource<bool> _tcs;
	}
}
