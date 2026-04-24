using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B0F RID: 2831
	[CreateAssetMenu(fileName = "BroomStreakLobbyButtonAnimationConfig", menuName = "Configs/BroomStreakLobbyButtonAnimationConfig", order = 1)]
	public class BroomStreakLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x0600616A RID: 24938 RVA: 0x0001FCF3 File Offset: 0x0001DEF3
		public float CircleProgressBarAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x0600616B RID: 24939 RVA: 0x0001FCFA File Offset: 0x0001DEFA
		public AnimationCurve CircleProgressBarAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x0600616C RID: 24940 RVA: 0x0001FCFD File Offset: 0x0001DEFD
		public float CircleProgressBarAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x0600616D RID: 24941 RVA: 0x0001FD04 File Offset: 0x0001DF04
		// (set) Token: 0x0600616E RID: 24942 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		public Vector3 PunchRotation { get; private set; }

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x0600616F RID: 24943 RVA: 0x0001FD15 File Offset: 0x0001DF15
		// (set) Token: 0x06006170 RID: 24944 RVA: 0x0001FD1D File Offset: 0x0001DF1D
		public float BroomPunchDelay { get; private set; }

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x06006171 RID: 24945 RVA: 0x0001FD26 File Offset: 0x0001DF26
		// (set) Token: 0x06006172 RID: 24946 RVA: 0x0001FD2E File Offset: 0x0001DF2E
		public float BroomPunchDuration { get; private set; }

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06006173 RID: 24947 RVA: 0x0001FD37 File Offset: 0x0001DF37
		// (set) Token: 0x06006174 RID: 24948 RVA: 0x0001FD3F File Offset: 0x0001DF3F
		public int BroomPunchVibrato { get; private set; }

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06006175 RID: 24949 RVA: 0x0001FD48 File Offset: 0x0001DF48
		// (set) Token: 0x06006176 RID: 24950 RVA: 0x0001FD50 File Offset: 0x0001DF50
		public float BroomPunchElasticity { get; private set; }

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06006177 RID: 24951 RVA: 0x0001FD59 File Offset: 0x0001DF59
		// (set) Token: 0x06006178 RID: 24952 RVA: 0x0001FD61 File Offset: 0x0001DF61
		public AnimationCurve BroomPunchCurve { get; private set; }

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06006179 RID: 24953 RVA: 0x0001FD6A File Offset: 0x0001DF6A
		// (set) Token: 0x0600617A RID: 24954 RVA: 0x0001FD72 File Offset: 0x0001DF72
		public Vector3 BroomSitPosition { get; private set; }

		// Token: 0x0400383C RID: 14396
		[SerializeField]
		private float _circleProgressBarAnimationDuration;

		// Token: 0x0400383D RID: 14397
		[SerializeField]
		private AnimationCurve _circleProgressBarAnimationCurve;

		// Token: 0x0400383E RID: 14398
		[SerializeField]
		private float _circleProgressBarAnimationDelay;
	}
}
