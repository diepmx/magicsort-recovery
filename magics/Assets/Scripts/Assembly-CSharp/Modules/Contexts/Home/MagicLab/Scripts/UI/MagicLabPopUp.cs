using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000933 RID: 2355
	public class MagicLabPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004E7D RID: 20093 RVA: 0x00019994 File Offset: 0x00017B94
		private void Awake()
		{
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x00019996 File Offset: 0x00017B96
		private void OpenInfoPopUp()
		{
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x00019998 File Offset: 0x00017B98
		private void OnDestroy()
		{
		}

		// Token: 0x06004E80 RID: 20096 RVA: 0x0001999A File Offset: 0x00017B9A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004E81 RID: 20097 RVA: 0x0001999C File Offset: 0x00017B9C
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x0001999E File Offset: 0x00017B9E
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x06004E83 RID: 20099 RVA: 0x000199A1 File Offset: 0x00017BA1
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x000199A4 File Offset: 0x00017BA4
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x000199A7 File Offset: 0x00017BA7
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002D24 RID: 11556
		[SerializeField]
		private Button _infoPopupButton;

		// Token: 0x04002D25 RID: 11557
		[SerializeField]
		private MagicLabController _magicLabController;

		// Token: 0x04002D26 RID: 11558
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002D27 RID: 11559
		private Sequence _sequence;
	}
}
