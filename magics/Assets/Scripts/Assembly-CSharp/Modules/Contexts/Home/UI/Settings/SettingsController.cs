using System;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Contexts.Application.Vibration.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ToggleNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Settings
{
	// Token: 0x020006F0 RID: 1776
	public class SettingsController : MonoBehaviour
	{
		// Token: 0x060037EF RID: 14319 RVA: 0x000128F5 File Offset: 0x00010AF5
		public void Awake()
		{
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x000128F7 File Offset: 0x00010AF7
		private void OnSoundToggleChanged(bool toggle)
		{
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x000128F9 File Offset: 0x00010AF9
		private void OnMusicToggleChanged(bool toggle)
		{
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x000128FB File Offset: 0x00010AFB
		private void OnVibrationToggleChanged(bool toggle)
		{
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x000128FD File Offset: 0x00010AFD
		private void OnNotificationToggleChanged(bool toggle)
		{
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x000128FF File Offset: 0x00010AFF
		private void OnDestroy()
		{
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x00012901 File Offset: 0x00010B01
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001F82 RID: 8066
		[SerializeField]
		private SimpleToggle _soundToggle;

		// Token: 0x04001F83 RID: 8067
		[SerializeField]
		private SimpleToggle _vibrationToggle;

		// Token: 0x04001F84 RID: 8068
		[SerializeField]
		private RadioToggle _notificationToggle;

		// Token: 0x04001F85 RID: 8069
		private SoundService _soundService;

		// Token: 0x04001F86 RID: 8070
		private VibrationService _vibrationService;

		// Token: 0x04001F87 RID: 8071
		private NotificationService _notificationService;

		// Token: 0x04001F88 RID: 8072
		[SerializeField]
		private Transform _soundToggleMiddlePosition;

		// Token: 0x04001F89 RID: 8073
		[SerializeField]
		private Transform _soundTransform;

		// Token: 0x04001F8A RID: 8074
		[SerializeField]
		private Transform _vibrationTransform;
	}
}
