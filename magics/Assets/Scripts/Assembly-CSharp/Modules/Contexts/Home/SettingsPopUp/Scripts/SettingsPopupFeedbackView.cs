using System;
using UnityEngine;

namespace Modules.Contexts.Home.SettingsPopUp.Scripts
{
	// Token: 0x020006DC RID: 1756
	public class SettingsPopupFeedbackView : MonoBehaviour
	{
		// Token: 0x06003714 RID: 14100 RVA: 0x00012479 File Offset: 0x00010679
		public void ShowSoundAndVibrationToggles()
		{
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x0001247B File Offset: 0x0001067B
		public void ShowSoundToggle()
		{
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x0001247D File Offset: 0x0001067D
		public void ShowSoundAndMusicToggles()
		{
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x0001247F File Offset: 0x0001067F
		public void ShowSoundAndVibrationAndMusicToggles()
		{
		}

		// Token: 0x04001EFB RID: 7931
		[SerializeField]
		private Transform _soundToggle;

		// Token: 0x04001EFC RID: 7932
		[SerializeField]
		private Transform _vibrationToggle;

		// Token: 0x04001EFD RID: 7933
		[SerializeField]
		private Transform _musicToggle;
	}
}
