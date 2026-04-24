using System;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby
{
	// Token: 0x02000A38 RID: 2616
	public class DuckFestivalLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x060058B2 RID: 22706 RVA: 0x0001D0BF File Offset: 0x0001B2BF
		public float CircleProgressBarAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x060058B3 RID: 22707 RVA: 0x0001D0C6 File Offset: 0x0001B2C6
		public AnimationCurve CircleProgressBarAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x060058B4 RID: 22708 RVA: 0x0001D0C9 File Offset: 0x0001B2C9
		public float CircleProgressBarAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x060058B5 RID: 22709 RVA: 0x0001D0D0 File Offset: 0x0001B2D0
		// (set) Token: 0x060058B6 RID: 22710 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		public Vector3 PunchRotation { get; private set; }

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x060058B7 RID: 22711 RVA: 0x0001D0E1 File Offset: 0x0001B2E1
		// (set) Token: 0x060058B8 RID: 22712 RVA: 0x0001D0E9 File Offset: 0x0001B2E9
		public float BroomPunchDelay { get; private set; }

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x060058B9 RID: 22713 RVA: 0x0001D0F2 File Offset: 0x0001B2F2
		// (set) Token: 0x060058BA RID: 22714 RVA: 0x0001D0FA File Offset: 0x0001B2FA
		public float BroomPunchDuration { get; private set; }

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x060058BB RID: 22715 RVA: 0x0001D103 File Offset: 0x0001B303
		// (set) Token: 0x060058BC RID: 22716 RVA: 0x0001D10B File Offset: 0x0001B30B
		public int BroomPunchVibrato { get; private set; }

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x060058BD RID: 22717 RVA: 0x0001D114 File Offset: 0x0001B314
		// (set) Token: 0x060058BE RID: 22718 RVA: 0x0001D11C File Offset: 0x0001B31C
		public float BroomPunchElasticity { get; private set; }

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x060058BF RID: 22719 RVA: 0x0001D125 File Offset: 0x0001B325
		// (set) Token: 0x060058C0 RID: 22720 RVA: 0x0001D12D File Offset: 0x0001B32D
		public AnimationCurve BroomPunchCurve { get; private set; }

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060058C1 RID: 22721 RVA: 0x0001D136 File Offset: 0x0001B336
		// (set) Token: 0x060058C2 RID: 22722 RVA: 0x0001D13E File Offset: 0x0001B33E
		public Vector3 BroomSitPosition { get; private set; }

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060058C3 RID: 22723 RVA: 0x0001D147 File Offset: 0x0001B347
		// (set) Token: 0x060058C4 RID: 22724 RVA: 0x0001D14F File Offset: 0x0001B34F
		public float DelayBetweenCollections { get; private set; }

		// Token: 0x040032E1 RID: 13025
		[SerializeField]
		private float _circleProgressBarAnimationDuration;

		// Token: 0x040032E2 RID: 13026
		[SerializeField]
		private AnimationCurve _circleProgressBarAnimationCurve;

		// Token: 0x040032E3 RID: 13027
		[SerializeField]
		private float _circleProgressBarAnimationDelay;

		// Token: 0x040032E4 RID: 13028
		public float CollectedKeyCountFadeInDuration;

		// Token: 0x040032E5 RID: 13029
		public float CollectedKeyCountFadeOutDuration;

		// Token: 0x040032E6 RID: 13030
		public float CollectedKeyCountDisableDuration;

		// Token: 0x040032E7 RID: 13031
		public float CollectedKeyCountMoveAmount;

		// Token: 0x040032E8 RID: 13032
		public AnimationCurve CollectedKeyCountMoveCurve;

		// Token: 0x040032E9 RID: 13033
		public AnimationCurve CollectedKeyCountFadeOutCurve;
	}
}
