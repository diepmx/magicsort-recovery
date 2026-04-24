using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B28 RID: 2856
	[CreateAssetMenu(fileName = "DailyAnimationConfig", menuName = "Configs/DailyAnimationConfig")]
	public class DailyAnimationConfig : ScriptableObject
	{
		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06006279 RID: 25209 RVA: 0x000201A8 File Offset: 0x0001E3A8
		// (set) Token: 0x0600627A RID: 25210 RVA: 0x000201B0 File Offset: 0x0001E3B0
		public AnimationCurve ProgressBarMoveCurve { get; private set; }

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x0600627B RID: 25211 RVA: 0x000201B9 File Offset: 0x0001E3B9
		// (set) Token: 0x0600627C RID: 25212 RVA: 0x000201C1 File Offset: 0x0001E3C1
		public float ProgressBarMoveDuration { get; private set; }

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x0600627D RID: 25213 RVA: 0x000201CA File Offset: 0x0001E3CA
		// (set) Token: 0x0600627E RID: 25214 RVA: 0x000201D2 File Offset: 0x0001E3D2
		public Vector3 GreenTickStartScale { get; private set; }

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x0600627F RID: 25215 RVA: 0x000201DB File Offset: 0x0001E3DB
		// (set) Token: 0x06006280 RID: 25216 RVA: 0x000201E3 File Offset: 0x0001E3E3
		public Vector3 GreenTickEndScale { get; private set; }

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06006281 RID: 25217 RVA: 0x000201EC File Offset: 0x0001E3EC
		// (set) Token: 0x06006282 RID: 25218 RVA: 0x000201F4 File Offset: 0x0001E3F4
		public float GreenTickScaleDuration { get; private set; }

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06006283 RID: 25219 RVA: 0x000201FD File Offset: 0x0001E3FD
		// (set) Token: 0x06006284 RID: 25220 RVA: 0x00020205 File Offset: 0x0001E405
		public AnimationCurve GreenTickScaleCurve { get; private set; }

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06006285 RID: 25221 RVA: 0x0002020E File Offset: 0x0001E40E
		// (set) Token: 0x06006286 RID: 25222 RVA: 0x00020216 File Offset: 0x0001E416
		public float ProgressStepParticleHitTime { get; private set; }

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06006287 RID: 25223 RVA: 0x0002021F File Offset: 0x0001E41F
		// (set) Token: 0x06006288 RID: 25224 RVA: 0x00020227 File Offset: 0x0001E427
		public float DailyDateCompleteConsecutiveDelay { get; private set; }

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06006289 RID: 25225 RVA: 0x00020230 File Offset: 0x0001E430
		// (set) Token: 0x0600628A RID: 25226 RVA: 0x00020238 File Offset: 0x0001E438
		public Vector3 DailyDateGreenTickStartScale { get; private set; }

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x0600628B RID: 25227 RVA: 0x00020241 File Offset: 0x0001E441
		// (set) Token: 0x0600628C RID: 25228 RVA: 0x00020249 File Offset: 0x0001E449
		public Vector3 DailyDateGreenTickEndScale { get; private set; }

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x0600628D RID: 25229 RVA: 0x00020252 File Offset: 0x0001E452
		// (set) Token: 0x0600628E RID: 25230 RVA: 0x0002025A File Offset: 0x0001E45A
		public float DailyDateGreenTickScaleDuration { get; private set; }

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x0600628F RID: 25231 RVA: 0x00020263 File Offset: 0x0001E463
		// (set) Token: 0x06006290 RID: 25232 RVA: 0x0002026B File Offset: 0x0001E46B
		public AnimationCurve DailyDateGreenTickCurve { get; private set; }

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06006291 RID: 25233 RVA: 0x00020274 File Offset: 0x0001E474
		// (set) Token: 0x06006292 RID: 25234 RVA: 0x0002027C File Offset: 0x0001E47C
		public float DailyDateGreenTickHitTime { get; private set; }

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06006293 RID: 25235 RVA: 0x00020285 File Offset: 0x0001E485
		// (set) Token: 0x06006294 RID: 25236 RVA: 0x0002028D File Offset: 0x0001E48D
		public Vector3 PunchScaleTarget { get; private set; }

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06006295 RID: 25237 RVA: 0x00020296 File Offset: 0x0001E496
		// (set) Token: 0x06006296 RID: 25238 RVA: 0x0002029E File Offset: 0x0001E49E
		public float PunchScaleDuration { get; private set; }

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06006297 RID: 25239 RVA: 0x000202A7 File Offset: 0x0001E4A7
		// (set) Token: 0x06006298 RID: 25240 RVA: 0x000202AF File Offset: 0x0001E4AF
		public int Vibrato { get; private set; }

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06006299 RID: 25241 RVA: 0x000202B8 File Offset: 0x0001E4B8
		// (set) Token: 0x0600629A RID: 25242 RVA: 0x000202C0 File Offset: 0x0001E4C0
		public float Elasticity { get; private set; }

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x0600629B RID: 25243 RVA: 0x000202C9 File Offset: 0x0001E4C9
		// (set) Token: 0x0600629C RID: 25244 RVA: 0x000202D1 File Offset: 0x0001E4D1
		public List<float> DailyRewardScales { get; private set; }
	}
}
