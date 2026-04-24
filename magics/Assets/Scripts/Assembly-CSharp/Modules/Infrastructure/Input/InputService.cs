using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.Input
{
	// Token: 0x02000120 RID: 288
	public class InputService : IFrameUpdate, IHomeIdleInterrupter
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00003B8F File Offset: 0x00001D8F
		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00003B92 File Offset: 0x00001D92
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x00003B9A File Offset: 0x00001D9A
		public IInputSystem CurrentInputSystem { get; set; }

		// Token: 0x0600075D RID: 1885 RVA: 0x00003BA3 File Offset: 0x00001DA3
		public InputService(UIRaycaster uiRaycaster, CameraService cameraService, IPopUpService popUpService)
		{
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00003BAB File Offset: 0x00001DAB
		public void SetRemoteConfigs(RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00003BAD File Offset: 0x00001DAD
		public void Initialize()
		{
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00003BAF File Offset: 0x00001DAF
		private void Refresh()
		{
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00003BB1 File Offset: 0x00001DB1
		private void ActivateAfterDisableInteraction()
		{
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00003BB3 File Offset: 0x00001DB3
		private void ActivateOnlyForPlayButtonAfterDisableInteraction()
		{
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00003BB5 File Offset: 0x00001DB5
		private void ActivateOnlyForDailyPlayButtonAfterDisableInteraction()
		{
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00003BB7 File Offset: 0x00001DB7
		public void Deactivate()
		{
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00003BB9 File Offset: 0x00001DB9
		private void TouchDown(Vector3 position)
		{
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00003BBB File Offset: 0x00001DBB
		private void MouseMove(Vector3 position)
		{
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00003BBD File Offset: 0x00001DBD
		private void TouchMove(Vector3 position)
		{
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00003BBF File Offset: 0x00001DBF
		private void CancelTouchedElementsExceptDragging(Vector3 worldPosition)
		{
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00003BC1 File Offset: 0x00001DC1
		private void CancelTouchDownElementsIfPointerIsNotOverThem(Vector3 position, Vector3 worldPosition)
		{
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00003BC3 File Offset: 0x00001DC3
		private void TouchUp(Vector3 position)
		{
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00027B14 File Offset: 0x00025D14
		private Vector3 GetWorldPosition(Vector3 screenPosition)
		{
			return default(Vector3);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00003BC5 File Offset: 0x00001DC5
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00003BC7 File Offset: 0x00001DC7
		private void UpdateSystem()
		{
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00003BC9 File Offset: 0x00001DC9
		private bool HasInternetConnection()
		{
			return false;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00003BCC File Offset: 0x00001DCC
		public void Dispose()
		{
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00003BCE File Offset: 0x00001DCE
		public string GetInputHistory()
		{
			return null;
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00003BD1 File Offset: 0x00001DD1
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04000406 RID: 1030
		private readonly UIRaycaster _uiRaycaster;

		// Token: 0x04000407 RID: 1031
		private readonly CameraService _cameraService;

		// Token: 0x04000408 RID: 1032
		private List<IUIRoot> _activeUIRoots;

		// Token: 0x04000409 RID: 1033
		private List<UITouchableElement> _touchDownUIElements;

		// Token: 0x0400040A RID: 1034
		private List<UITouchableElement> _rayCastedUITouchableElements;

		// Token: 0x0400040B RID: 1035
		private List<UITouchableElement> _canceledTouchDownUIElements;

		// Token: 0x0400040C RID: 1036
		private bool _isActive;

		// Token: 0x0400040D RID: 1037
		private bool _isDragging;

		// Token: 0x0400040E RID: 1038
		private bool _isTouching;

		// Token: 0x0400040F RID: 1039
		private Vector3 _touchDownPosition;

		// Token: 0x04000410 RID: 1040
		private float _dragThreshold;

		// Token: 0x04000411 RID: 1041
		private IDraggable _draggingTouchElement;

		// Token: 0x04000412 RID: 1042
		private IPopUpService _popUpService;

		// Token: 0x04000413 RID: 1043
		private InputHistory _inputHistory;

		// Token: 0x04000414 RID: 1044
		private float _lastUpdateTime;

		// Token: 0x04000415 RID: 1045
		private RemoteConfigs _remoteConfigs;
	}
}
