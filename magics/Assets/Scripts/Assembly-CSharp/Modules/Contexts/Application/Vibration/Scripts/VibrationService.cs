using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B50 RID: 2896
	public class VibrationService : IService, IInitializable, IDisposable, ILateUpdate, IInitializeForNewDownload
	{
		// Token: 0x060063B1 RID: 25521 RVA: 0x00020726 File Offset: 0x0001E926
		public VibrationService(SaveLoad<VibrationModel> saveLoad, RemoteConfigs remoteConfigs, VibrationConfigs vibrationConfigs)
		{
		}

		// Token: 0x060063B2 RID: 25522 RVA: 0x0002072E File Offset: 0x0001E92E
		public void Initialize()
		{
		}

		// Token: 0x060063B3 RID: 25523 RVA: 0x00020730 File Offset: 0x0001E930
		public void InitializeForNewDownload()
		{
		}

		// Token: 0x060063B4 RID: 25524 RVA: 0x00020732 File Offset: 0x0001E932
		private void OnVibrationPreferenceChanged(bool isOn)
		{
		}

		// Token: 0x060063B5 RID: 25525 RVA: 0x00020734 File Offset: 0x0001E934
		public bool IsVibrationSupported()
		{
			return false;
		}

		// Token: 0x060063B6 RID: 25526 RVA: 0x00020737 File Offset: 0x0001E937
		private void OnPlayVibration(VibrationType vibrationType)
		{
		}

		// Token: 0x060063B7 RID: 25527 RVA: 0x00020739 File Offset: 0x0001E939
		public bool GetVibrationPreference()
		{
			return false;
		}

		// Token: 0x060063B8 RID: 25528 RVA: 0x0002073C File Offset: 0x0001E93C
		public void Dispose()
		{
		}

		// Token: 0x060063B9 RID: 25529 RVA: 0x0002073E File Offset: 0x0001E93E
		public void LateUpdate()
		{
		}

		// Token: 0x060063BA RID: 25530 RVA: 0x00020740 File Offset: 0x0001E940
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x04003995 RID: 14741
		private ISaveLoad<VibrationModel> _saveLoad;

		// Token: 0x04003996 RID: 14742
		private VibrationModel _model;

		// Token: 0x04003997 RID: 14743
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003998 RID: 14744
		private bool _isMarkedForLateUpdate;

		// Token: 0x04003999 RID: 14745
		private VibrationConfigs _vibrationConfigs;

		// Token: 0x0400399A RID: 14746
		private FeedbackRunner _feedbackRunner;
	}
}
