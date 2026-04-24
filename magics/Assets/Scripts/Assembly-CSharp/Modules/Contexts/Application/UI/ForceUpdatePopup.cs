using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Application.UI
{
	// Token: 0x02000B53 RID: 2899
	public class ForceUpdatePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060063BC RID: 25532 RVA: 0x0002074A File Offset: 0x0001E94A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060063BD RID: 25533 RVA: 0x0002074C File Offset: 0x0001E94C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060063BE RID: 25534 RVA: 0x0002074F File Offset: 0x0001E94F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060063BF RID: 25535 RVA: 0x00020752 File Offset: 0x0001E952
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060063C0 RID: 25536 RVA: 0x00020755 File Offset: 0x0001E955
		private void Awake()
		{
		}

		// Token: 0x060063C1 RID: 25537 RVA: 0x00020757 File Offset: 0x0001E957
		private void OnDestroy()
		{
		}

		// Token: 0x060063C2 RID: 25538 RVA: 0x00020759 File Offset: 0x0001E959
		private void OnUpdateButtonSelected()
		{
		}

		// Token: 0x040039AE RID: 14766
		[SerializeField]
		private Button[] _updateButtons;

		// Token: 0x040039AF RID: 14767
		private TaskCompletionSource<bool> _tcs;
	}
}
