using System;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B8 RID: 1208
	public class WheelOfFortuneScrollController : MonoBehaviour
	{
		// Token: 0x06002292 RID: 8850 RVA: 0x0000BB96 File Offset: 0x00009D96
		public void Initialize(WheelOfFortuneViewModel viewModel)
		{
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x0000BB98 File Offset: 0x00009D98
		private void ScrollInstant(int index)
		{
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x0000BB9A File Offset: 0x00009D9A
		public void ScrollToStage(int index)
		{
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x0000BB9C File Offset: 0x00009D9C
		private void InitializeScrollBar()
		{
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x0000BB9E File Offset: 0x00009D9E
		private void OnSelectedIndexChanged(int index)
		{
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0000BBA0 File Offset: 0x00009DA0
		public void Dispose()
		{
		}

		// Token: 0x0400126D RID: 4717
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x0400126E RID: 4718
		[SerializeField]
		private WheelOfFortuneScrollIndexClamper _scrollBarIndexClamper;

		// Token: 0x0400126F RID: 4719
		[SerializeField]
		private WheelOfFortuneSliderViewController _sliderViewController;

		// Token: 0x04001270 RID: 4720
		[SerializeField]
		private WheelOfFortuneViewAdapter _viewAdapter;

		// Token: 0x04001271 RID: 4721
		[SerializeField]
		private WheelOfFortuneAnimationConfig _config;

		// Token: 0x04001272 RID: 4722
		private WheelOfFortuneViewModel _viewModel;
	}
}
