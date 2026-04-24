using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000971 RID: 2417
	public class JourneyScrollViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x0600507B RID: 20603 RVA: 0x0001A309 File Offset: 0x00018509
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600507C RID: 20604 RVA: 0x0001A30C File Offset: 0x0001850C
		public override void Initialize()
		{
		}

		// Token: 0x0600507D RID: 20605 RVA: 0x0001A30E File Offset: 0x0001850E
		public void SuppressViewModelUpdate()
		{
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x0001A310 File Offset: 0x00018510
		public void ResumeViewModelUpdate()
		{
		}

		// Token: 0x0600507F RID: 20607 RVA: 0x0001A312 File Offset: 0x00018512
		public void SetViewModel(JourneyViewModel journeyViewModel)
		{
		}

		// Token: 0x06005080 RID: 20608 RVA: 0x0002A234 File Offset: 0x00028434
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x0002A24C File Offset: 0x0002844C
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06005082 RID: 20610 RVA: 0x0001A314 File Offset: 0x00018514
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06005083 RID: 20611 RVA: 0x0001A317 File Offset: 0x00018517
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06005084 RID: 20612 RVA: 0x0001A319 File Offset: 0x00018519
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x0001A31B File Offset: 0x0001851B
		public override void Reverse()
		{
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x0002A264 File Offset: 0x00028464
		public Vector3 GetProgressBarStartPosByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x0002A27C File Offset: 0x0002847C
		public Vector3 GetProgressBarEndPosByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x04002E69 RID: 11881
		[SerializeField]
		private JourneyElementViewFactory _factory;

		// Token: 0x04002E6A RID: 11882
		private JourneyViewModel _journeyViewModel;

		// Token: 0x04002E6B RID: 11883
		private Dictionary<Type, ExtraElementInfo> _elementSizeByType;

		// Token: 0x04002E6C RID: 11884
		private bool _isViewModelUpdateSupressed;
	}
}
