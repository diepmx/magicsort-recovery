using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000514 RID: 1300
	[CreateAssetMenu(fileName = "TowerWinStreakLobbyButtonAnimationConfig", menuName = "Configs/TowerWinStreakLobbyButtonAnimationConfig", order = 1)]
	public class TowerWinStreakLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x0000D1F0 File Offset: 0x0000B3F0
		public float CircleProgressBarAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x0000D1F7 File Offset: 0x0000B3F7
		public AnimationCurve CircleProgressBarAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060026D3 RID: 9939 RVA: 0x0000D1FA File Offset: 0x0000B3FA
		public float CircleProgressBarAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x0000D201 File Offset: 0x0000B401
		// (set) Token: 0x060026D5 RID: 9941 RVA: 0x0000D209 File Offset: 0x0000B409
		public Vector3 PunchRotation { get; private set; }

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x0000D212 File Offset: 0x0000B412
		// (set) Token: 0x060026D7 RID: 9943 RVA: 0x0000D21A File Offset: 0x0000B41A
		public float BroomPunchDelay { get; private set; }

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060026D8 RID: 9944 RVA: 0x0000D223 File Offset: 0x0000B423
		// (set) Token: 0x060026D9 RID: 9945 RVA: 0x0000D22B File Offset: 0x0000B42B
		public float BroomPunchDuration { get; private set; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x0000D234 File Offset: 0x0000B434
		// (set) Token: 0x060026DB RID: 9947 RVA: 0x0000D23C File Offset: 0x0000B43C
		public int BroomPunchVibrato { get; private set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x0000D245 File Offset: 0x0000B445
		// (set) Token: 0x060026DD RID: 9949 RVA: 0x0000D24D File Offset: 0x0000B44D
		public float BroomPunchElasticity { get; private set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x0000D256 File Offset: 0x0000B456
		// (set) Token: 0x060026DF RID: 9951 RVA: 0x0000D25E File Offset: 0x0000B45E
		public AnimationCurve BroomPunchCurve { get; private set; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x0000D267 File Offset: 0x0000B467
		// (set) Token: 0x060026E1 RID: 9953 RVA: 0x0000D26F File Offset: 0x0000B46F
		public Vector3 BroomSitPosition { get; private set; }

		// Token: 0x040014C2 RID: 5314
		[SerializeField]
		private float _circleProgressBarAnimationDuration;

		// Token: 0x040014C3 RID: 5315
		[SerializeField]
		private AnimationCurve _circleProgressBarAnimationCurve;

		// Token: 0x040014C4 RID: 5316
		[SerializeField]
		private float _circleProgressBarAnimationDelay;
	}
}
