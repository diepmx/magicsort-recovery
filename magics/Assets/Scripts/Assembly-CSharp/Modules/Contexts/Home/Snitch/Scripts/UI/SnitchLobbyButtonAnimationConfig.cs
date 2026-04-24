using System;
using UnityEngine;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000666 RID: 1638
	[CreateAssetMenu(fileName = "SnitchLobbyButtonAnimationConfig", menuName = "Configs/SnitchLobbyButtonAnimationConfig", order = 1)]
	public class SnitchLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x060030FF RID: 12543 RVA: 0x000101D8 File Offset: 0x0000E3D8
		public float CircleProgressBarAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x000101DF File Offset: 0x0000E3DF
		public AnimationCurve CircleProgressBarAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06003101 RID: 12545 RVA: 0x000101E2 File Offset: 0x0000E3E2
		public float CircleProgressBarAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x000101E9 File Offset: 0x0000E3E9
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x000101F1 File Offset: 0x0000E3F1
		public Vector3 PunchRotation { get; private set; }

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x000101FA File Offset: 0x0000E3FA
		// (set) Token: 0x06003105 RID: 12549 RVA: 0x00010202 File Offset: 0x0000E402
		public float PunchDelay { get; private set; }

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x0001020B File Offset: 0x0000E40B
		// (set) Token: 0x06003107 RID: 12551 RVA: 0x00010213 File Offset: 0x0000E413
		public float PunchDuration { get; private set; }

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x0001021C File Offset: 0x0000E41C
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x00010224 File Offset: 0x0000E424
		public int PunchVibraton { get; private set; }

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x0001022D File Offset: 0x0000E42D
		// (set) Token: 0x0600310B RID: 12555 RVA: 0x00010235 File Offset: 0x0000E435
		public float PunchElasticity { get; private set; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x0001023E File Offset: 0x0000E43E
		// (set) Token: 0x0600310D RID: 12557 RVA: 0x00010246 File Offset: 0x0000E446
		public AnimationCurve PunchCurve { get; private set; }

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x0001024F File Offset: 0x0000E44F
		// (set) Token: 0x0600310F RID: 12559 RVA: 0x00010257 File Offset: 0x0000E457
		public Vector3 SitPosition { get; private set; }

		// Token: 0x04001BCC RID: 7116
		[SerializeField]
		private float _circleProgressBarAnimationDuration;

		// Token: 0x04001BCD RID: 7117
		[SerializeField]
		private AnimationCurve _circleProgressBarAnimationCurve;

		// Token: 0x04001BCE RID: 7118
		[SerializeField]
		private float _circleProgressBarAnimationDelay;
	}
}
