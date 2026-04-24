using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001AF RID: 431
	public class CameraService : IService, IInitializable, IDisposable
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x000044C4 File Offset: 0x000026C4
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x000044CC File Offset: 0x000026CC
		public Camera ApplicationContextCamera { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x000044D5 File Offset: 0x000026D5
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x000044DD File Offset: 0x000026DD
		public Camera HomeContextCamera { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x000044E6 File Offset: 0x000026E6
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x000044EE File Offset: 0x000026EE
		public Camera GamePlayContextCamera { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x000044F7 File Offset: 0x000026F7
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x000044FF File Offset: 0x000026FF
		public Camera DailyContextCamera { get; set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00004508 File Offset: 0x00002708
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x00004510 File Offset: 0x00002710
		public Camera EditorContextCamera { get; set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00004519 File Offset: 0x00002719
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00004521 File Offset: 0x00002721
		public Camera CurrentCamera { get; private set; }

		// Token: 0x06000A92 RID: 2706 RVA: 0x0000452A File Offset: 0x0000272A
		public void Initialize()
		{
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0000452C File Offset: 0x0000272C
		public void Dispose()
		{
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0000452E File Offset: 0x0000272E
		public void ShowApplicationCameraAndShowLoadingView()
		{
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00004530 File Offset: 0x00002730
		public void ShowGameplayCameraAndEnableInput()
		{
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00004532 File Offset: 0x00002732
		public void ShowDailyCameraAndEnableInput()
		{
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00004534 File Offset: 0x00002734
		public void ShowHomeCameraAndEnableInput()
		{
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00004536 File Offset: 0x00002736
		public void ShowEditorCameraAndEnableInput()
		{
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00004538 File Offset: 0x00002738
		private float GetOrthoSize(Bounds bounds, bool is3Row, BottleCollectionCameraConfig bottleCollectionCameraConfig)
		{
			return 0f;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0000453F File Offset: 0x0000273F
		public float GetWidth()
		{
			return 0f;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00004546 File Offset: 0x00002746
		public void UpdateInGameCamera(Bounds bounds, bool is3Row, BottleCollectionCameraConfig bottleCollectionCameraConfig)
		{
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00004548 File Offset: 0x00002748
		public void UpdateInGameCamera(Bounds bounds, bool is3Row, BottleCollectionCameraConfig bottleCollectionCameraConfig, float duration, float delay)
		{
		}
	}
}
