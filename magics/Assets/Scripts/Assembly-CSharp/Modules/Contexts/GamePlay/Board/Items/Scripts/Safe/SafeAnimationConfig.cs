using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Safe
{
	// Token: 0x0200044B RID: 1099
	[CreateAssetMenu(fileName = "SafeAnimationConfig", menuName = "Configs/SafeAnimationConfig")]
	public class SafeAnimationConfig : ScriptableObject
	{
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x00009BE4 File Offset: 0x00007DE4
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x00009BEC File Offset: 0x00007DEC
		public AnimationCurve LockDoubleMoveRotateCurve { get; private set; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001C74 RID: 7284 RVA: 0x00009BF5 File Offset: 0x00007DF5
		// (set) Token: 0x06001C75 RID: 7285 RVA: 0x00009BFD File Offset: 0x00007DFD
		public float BottleScaleDuration { get; private set; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x00009C06 File Offset: 0x00007E06
		// (set) Token: 0x06001C77 RID: 7287 RVA: 0x00009C0E File Offset: 0x00007E0E
		public AnimationCurve BottleScaleCurve { get; private set; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x00009C17 File Offset: 0x00007E17
		// (set) Token: 0x06001C79 RID: 7289 RVA: 0x00009C1F File Offset: 0x00007E1F
		public Vector3 BottleStartScale { get; private set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x00009C28 File Offset: 0x00007E28
		// (set) Token: 0x06001C7B RID: 7291 RVA: 0x00009C30 File Offset: 0x00007E30
		public Vector3 BottlePunchRotationTarget { get; private set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001C7C RID: 7292 RVA: 0x00009C39 File Offset: 0x00007E39
		// (set) Token: 0x06001C7D RID: 7293 RVA: 0x00009C41 File Offset: 0x00007E41
		public float BottlePunchRotationDuration { get; private set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x00009C4A File Offset: 0x00007E4A
		// (set) Token: 0x06001C7F RID: 7295 RVA: 0x00009C52 File Offset: 0x00007E52
		public int BottlePunchRotationVibrato { get; private set; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001C80 RID: 7296 RVA: 0x00009C5B File Offset: 0x00007E5B
		// (set) Token: 0x06001C81 RID: 7297 RVA: 0x00009C63 File Offset: 0x00007E63
		public float RandomOffsetTimeBetweenBottles { get; private set; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x00009C6C File Offset: 0x00007E6C
		// (set) Token: 0x06001C83 RID: 7299 RVA: 0x00009C74 File Offset: 0x00007E74
		public float BottleWaterShakeDelay { get; private set; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x00009C7D File Offset: 0x00007E7D
		// (set) Token: 0x06001C85 RID: 7301 RVA: 0x00009C85 File Offset: 0x00007E85
		public float BottleYMoveTarget { get; set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x00009C8E File Offset: 0x00007E8E
		// (set) Token: 0x06001C87 RID: 7303 RVA: 0x00009C96 File Offset: 0x00007E96
		public float BottleYMoveDuration { get; set; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001C88 RID: 7304 RVA: 0x00009C9F File Offset: 0x00007E9F
		// (set) Token: 0x06001C89 RID: 7305 RVA: 0x00009CA7 File Offset: 0x00007EA7
		public AnimationCurve BottleMoveYCurve { get; set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x00009CB0 File Offset: 0x00007EB0
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x00009CB8 File Offset: 0x00007EB8
		public float SafeHideTime { get; set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x00009CC1 File Offset: 0x00007EC1
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x00009CC9 File Offset: 0x00007EC9
		public List<SafeConfigsForSize> SafeConfigs { get; set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001C8E RID: 7310 RVA: 0x00009CD2 File Offset: 0x00007ED2
		// (set) Token: 0x06001C8F RID: 7311 RVA: 0x00009CDA File Offset: 0x00007EDA
		public float RotationCompleteClipDuration { get; set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x00009CE3 File Offset: 0x00007EE3
		// (set) Token: 0x06001C91 RID: 7313 RVA: 0x00009CEB File Offset: 0x00007EEB
		public float CompleteT0 { get; set; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x00009CF4 File Offset: 0x00007EF4
		// (set) Token: 0x06001C93 RID: 7315 RVA: 0x00009CFC File Offset: 0x00007EFC
		public float CompleteT1 { get; set; }

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x00009D05 File Offset: 0x00007F05
		// (set) Token: 0x06001C95 RID: 7317 RVA: 0x00009D0D File Offset: 0x00007F0D
		public float CompleteT2 { get; set; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x00009D16 File Offset: 0x00007F16
		// (set) Token: 0x06001C97 RID: 7319 RVA: 0x00009D1E File Offset: 0x00007F1E
		public float CompleteT3 { get; set; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x00009D27 File Offset: 0x00007F27
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x00009D2F File Offset: 0x00007F2F
		public float LockProgressRotateDurationWithDelay { get; private set; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x00009D38 File Offset: 0x00007F38
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x00009D40 File Offset: 0x00007F40
		public AnimationCurve LockProgressCountCurveComplete { get; private set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x00009D49 File Offset: 0x00007F49
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x00009D51 File Offset: 0x00007F51
		public AnimationCurve LockDefaultProgressCountCurveComplete { get; private set; }

		// Token: 0x06001C9E RID: 7326 RVA: 0x00009D5A File Offset: 0x00007F5A
		public SafeConfigsForSize GetSafeConfigsForSize(int size)
		{
			return null;
		}

		// Token: 0x04000F5A RID: 3930
		public float LockProgressRotateDuration;

		// Token: 0x04000F5B RID: 3931
		public AnimationCurve LockProgressRotateCurve;

		// Token: 0x04000F5C RID: 3932
		public AnimationCurve LockProgressDoubleRotateCurve;

		// Token: 0x04000F5D RID: 3933
		public AnimationCurve LockCountRotateCurve;

		// Token: 0x04000F5E RID: 3934
		public float LockProgressAnimationRotationAmount;

		// Token: 0x04000F5F RID: 3935
		public float LockProgressStartDelay;

		// Token: 0x04000F60 RID: 3936
		public float LockProgressCountChangeTime;

		// Token: 0x04000F61 RID: 3937
		public float LockCounterFinishedTime;

		// Token: 0x04000F62 RID: 3938
		public float LockCounterFinishedOverTime;

		// Token: 0x04000F63 RID: 3939
		public float LockCounterFinishedOverBackTime;

		// Token: 0x04000F64 RID: 3940
		public float LockCountChangeOffset;
	}
}
