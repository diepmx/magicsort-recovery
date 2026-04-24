using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Contexts.Application.Vibration.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.ToggleNS;
using UnityEngine;

namespace Modules.Contexts.Home.SettingsPopUp.Scripts
{
	// Token: 0x020006DB RID: 1755
	public class SettingsPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600370A RID: 14090 RVA: 0x0001245C File Offset: 0x0001065C
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x0001245E File Offset: 0x0001065E
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x00012461 File Offset: 0x00010661
		private void OnSoundToggleChanged(bool toggle)
		{
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x00012463 File Offset: 0x00010663
		private void OnMusicToggleChanged(bool toggle)
		{
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x00012465 File Offset: 0x00010665
		private void OnVibrationToggleChanged(bool toggle)
		{
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x00012467 File Offset: 0x00010667
		private void OnNotificationToggleChanged(bool toggle)
		{
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x00012469 File Offset: 0x00010669
		private void OnGameCenterButtonClicked()
		{
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x0001246B File Offset: 0x0001066B
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x0001246E File Offset: 0x0001066E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001EE9 RID: 7913
		[SerializeField]
		private SimpleToggle _soundToggle;

		// Token: 0x04001EEA RID: 7914
		[SerializeField]
		private SimpleToggle _musicToggle;

		// Token: 0x04001EEB RID: 7915
		[SerializeField]
		private SimpleToggle _vibrationToggle;

		// Token: 0x04001EEC RID: 7916
		[SerializeField]
		private RadioToggle _notificationToggle;

		// Token: 0x04001EED RID: 7917
		[SerializeField]
		private SettingsPopupFeedbackView _settingsPopupFeedbackView;

		// Token: 0x04001EEE RID: 7918
		[SerializeField]
		private Button _gameCenterButton;

		// Token: 0x04001EEF RID: 7919
		[SerializeField]
		private GameObject _gameCenterButtonContainer;

		// Token: 0x04001EF0 RID: 7920
		[SerializeField]
		private GameObject _bottomContainer;

		// Token: 0x04001EF1 RID: 7921
		[SerializeField]
		private float _bottomContainerDefaultYPosition;

		// Token: 0x04001EF2 RID: 7922
		[SerializeField]
		private GameObject _loginContainerBigBackground;

		// Token: 0x04001EF3 RID: 7923
		[SerializeField]
		private GameObject _loginContainerSmallBackground;

		// Token: 0x04001EF4 RID: 7924
		[SerializeField]
		private Transform _miscContainer;

		// Token: 0x04001EF5 RID: 7925
		[SerializeField]
		private float _miscContainerDefaultYPosition;

		// Token: 0x04001EF6 RID: 7926
		[SerializeField]
		private GameObject _appleButtonContainer;

		// Token: 0x04001EF7 RID: 7927
		private SoundService _soundService;

		// Token: 0x04001EF8 RID: 7928
		private VibrationService _vibrationService;

		// Token: 0x04001EF9 RID: 7929
		private NotificationService _notificationService;

		// Token: 0x04001EFA RID: 7930
		private bool _isSignedInToGameCenter;
	}
}
