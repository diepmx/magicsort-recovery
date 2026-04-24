using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000320 RID: 800
	public class InfoPopupOpener : MonoBehaviour
	{
		// Token: 0x06000F20 RID: 3872 RVA: 0x0000584C File Offset: 0x00003A4C
		private void Awake()
		{
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0000584E File Offset: 0x00003A4E
		private void OpenJetpackRaceInfoPopUp()
		{
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00005850 File Offset: 0x00003A50
		public void OnDestroy()
		{
		}

		// Token: 0x0400082F RID: 2095
		[SerializeField]
		private Button _button;

		// Token: 0x04000830 RID: 2096
		[SerializeField]
		private string _popupName;
	}
}
