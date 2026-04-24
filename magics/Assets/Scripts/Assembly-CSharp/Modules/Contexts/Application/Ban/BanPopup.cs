using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C13 RID: 3091
	public class BanPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06006CA1 RID: 27809 RVA: 0x00022D87 File Offset: 0x00020F87
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006CA2 RID: 27810 RVA: 0x00022D89 File Offset: 0x00020F89
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006CA3 RID: 27811 RVA: 0x00022D8C File Offset: 0x00020F8C
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06006CA4 RID: 27812 RVA: 0x00022D8F File Offset: 0x00020F8F
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06006CA5 RID: 27813 RVA: 0x00022D92 File Offset: 0x00020F92
		private void Awake()
		{
		}

		// Token: 0x06006CA6 RID: 27814 RVA: 0x00022D94 File Offset: 0x00020F94
		private void OnDestroy()
		{
		}

		// Token: 0x06006CA7 RID: 27815 RVA: 0x00022D96 File Offset: 0x00020F96
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x04003E1F RID: 15903
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x04003E20 RID: 15904
		private TaskCompletionSource<bool> _tcs;
	}
}
