using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004C0 RID: 1216
	public class WheelOfFortuneViewAdapter : MonoBehaviour
	{
		// Token: 0x060022CB RID: 8907 RVA: 0x0000BC34 File Offset: 0x00009E34
		public void InitializeViews(WheelOfFortuneViewModel viewModel)
		{
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x0000BC36 File Offset: 0x00009E36
		public void UpdateViews(WheelOfFortuneViewModel viewModel)
		{
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x0000BC38 File Offset: 0x00009E38
		public void UpdateCurrentView(int index)
		{
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x0000BC3A File Offset: 0x00009E3A
		public int GetCurrentlyOpenedStageIndex()
		{
			return 0;
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x0000BC3D File Offset: 0x00009E3D
		public WheelOfFortuneStageView GetCurrentlyOpenedStage()
		{
			return null;
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x0000BC40 File Offset: 0x00009E40
		public WheelOfFortuneStageView GetNextStage()
		{
			return null;
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x0000BC43 File Offset: 0x00009E43
		public int GetScrollElementsCount()
		{
			return 0;
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0000BC46 File Offset: 0x00009E46
		public WheelOfFortuneStageView GetStageView(int index)
		{
			return null;
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0000BC49 File Offset: 0x00009E49
		public void Dispose()
		{
		}

		// Token: 0x0400129A RID: 4762
		[SerializeField]
		private List<WheelOfFortuneStageView> _stageViews;

		// Token: 0x0400129B RID: 4763
		private WheelOfFortuneStageView _currentStage;

		// Token: 0x0400129C RID: 4764
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x0400129D RID: 4765
		private int _currentlyShowingStage;
	}
}
