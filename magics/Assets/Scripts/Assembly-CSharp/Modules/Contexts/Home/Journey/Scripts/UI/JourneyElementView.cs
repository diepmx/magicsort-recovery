using System;
using Modules.Infrastructure.AssetManagement;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000968 RID: 2408
	public abstract class JourneyElementView : BasicView
	{
		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06005036 RID: 20534 RVA: 0x0002A1EC File Offset: 0x000283EC
		public Vector3 ProgressBarStartPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06005037 RID: 20535 RVA: 0x0002A204 File Offset: 0x00028404
		public Vector3 ProgressBarEndPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x0001A22F File Offset: 0x0001842F
		// (set) Token: 0x06005039 RID: 20537 RVA: 0x0001A237 File Offset: 0x00018437
		public override int Id { get; set; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x0600503A RID: 20538 RVA: 0x0002A21C File Offset: 0x0002841C
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600503B RID: 20539
		public abstract void SetModel(IJourneyItemViewModel journeyItemViewModel);

		// Token: 0x0600503C RID: 20540 RVA: 0x0001A240 File Offset: 0x00018440
		public override void Recycle()
		{
		}

		// Token: 0x04002E1A RID: 11802
		[SerializeField]
		protected UIElement _uiElement;

		// Token: 0x04002E1B RID: 11803
		[SerializeField]
		private Transform _progressBarStartPosition;

		// Token: 0x04002E1C RID: 11804
		[SerializeField]
		private Transform _progressBarEndPosition;

		// Token: 0x04002E1D RID: 11805
		protected AssetManager _assetManager;

		// Token: 0x04002E1E RID: 11806
		protected JourneyService _journeyService;
	}
}
