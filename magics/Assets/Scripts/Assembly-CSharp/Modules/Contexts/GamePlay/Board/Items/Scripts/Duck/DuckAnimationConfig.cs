using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000468 RID: 1128
	[CreateAssetMenu(fileName = "DuckAnimationConfig", menuName = "Configs/DuckAnimationConfig")]
	public class DuckAnimationConfig : ScriptableObject
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x0000A12F File Offset: 0x0000832F
		// (set) Token: 0x06001DD9 RID: 7641 RVA: 0x0000A137 File Offset: 0x00008337
		public float BezierDuration { get; private set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x0000A140 File Offset: 0x00008340
		// (set) Token: 0x06001DDB RID: 7643 RVA: 0x0000A148 File Offset: 0x00008348
		public float BezierMoveTime { get; private set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x0000A151 File Offset: 0x00008351
		// (set) Token: 0x06001DDD RID: 7645 RVA: 0x0000A159 File Offset: 0x00008359
		public AnimationCurve BezierSpeedCurve { get; private set; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x0000A162 File Offset: 0x00008362
		// (set) Token: 0x06001DDF RID: 7647 RVA: 0x0000A16A File Offset: 0x0000836A
		public float AdditionalCeilingOffset { get; private set; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x0000A173 File Offset: 0x00008373
		// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x0000A17B File Offset: 0x0000837B
		public Vector3 PrepareTopPosition { get; private set; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x0000A184 File Offset: 0x00008384
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x0000A18C File Offset: 0x0000838C
		public float PrepareDuration { get; private set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x0000A195 File Offset: 0x00008395
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x0000A19D File Offset: 0x0000839D
		public AnimationCurve PrepareCurve { get; private set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x0000A1A6 File Offset: 0x000083A6
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x0000A1AE File Offset: 0x000083AE
		public float SqueezeAnimTime { get; private set; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x0000A1B7 File Offset: 0x000083B7
		// (set) Token: 0x06001DE9 RID: 7657 RVA: 0x0000A1BF File Offset: 0x000083BF
		public float SqueezeAnimDuration { get; private set; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x0000A1C8 File Offset: 0x000083C8
		// (set) Token: 0x06001DEB RID: 7659 RVA: 0x0000A1D0 File Offset: 0x000083D0
		public Vector3 SqueezeAnimValue { get; private set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x0000A1D9 File Offset: 0x000083D9
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x0000A1E1 File Offset: 0x000083E1
		public AnimationCurve SqueezeCurve { get; private set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x0000A1EA File Offset: 0x000083EA
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x0000A1F2 File Offset: 0x000083F2
		public float PrepareFadeTime { get; private set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x0000A1FB File Offset: 0x000083FB
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x0000A203 File Offset: 0x00008403
		public float PrepareFadeDuration { get; private set; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x0000A20C File Offset: 0x0000840C
		// (set) Token: 0x06001DF3 RID: 7667 RVA: 0x0000A214 File Offset: 0x00008414
		public float RevealTime { get; private set; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0000A21D File Offset: 0x0000841D
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x0000A225 File Offset: 0x00008425
		public float SlowDownAnimTime { get; private set; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x0000A22E File Offset: 0x0000842E
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x0000A236 File Offset: 0x00008436
		public float SlowDownDuration { get; private set; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x0000A23F File Offset: 0x0000843F
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x0000A247 File Offset: 0x00008447
		public Vector3 SlowDownScaleValue { get; private set; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0000A250 File Offset: 0x00008450
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x0000A258 File Offset: 0x00008458
		public AnimationCurve SlowDownCurve { get; private set; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x0000A261 File Offset: 0x00008461
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x0000A269 File Offset: 0x00008469
		public float StretchBackAnimTime { get; private set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x0000A272 File Offset: 0x00008472
		// (set) Token: 0x06001DFF RID: 7679 RVA: 0x0000A27A File Offset: 0x0000847A
		public float StretchBackDuration { get; private set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x0000A283 File Offset: 0x00008483
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x0000A28B File Offset: 0x0000848B
		public Vector3 StretchBackAnimValue { get; private set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x0000A294 File Offset: 0x00008494
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x0000A29C File Offset: 0x0000849C
		public AnimationCurve StretchBackCurve { get; private set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x0000A2A5 File Offset: 0x000084A5
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x0000A2AD File Offset: 0x000084AD
		public float RotationAnimTime { get; private set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x0000A2B6 File Offset: 0x000084B6
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x0000A2BE File Offset: 0x000084BE
		public float RotationAnimDuration { get; private set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0000A2C7 File Offset: 0x000084C7
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x0000A2CF File Offset: 0x000084CF
		public Vector3 RotationAnimValue { get; private set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x0000A2D8 File Offset: 0x000084D8
		// (set) Token: 0x06001E0B RID: 7691 RVA: 0x0000A2E0 File Offset: 0x000084E0
		public AnimationCurve RotationAnimCurve { get; private set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x0000A2E9 File Offset: 0x000084E9
		// (set) Token: 0x06001E0D RID: 7693 RVA: 0x0000A2F1 File Offset: 0x000084F1
		public float HitParticleTime { get; private set; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x0000A2FA File Offset: 0x000084FA
		// (set) Token: 0x06001E0F RID: 7695 RVA: 0x0000A302 File Offset: 0x00008502
		public float PrepareTime { get; private set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x0000A30B File Offset: 0x0000850B
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x0000A313 File Offset: 0x00008513
		public float EndTime { get; private set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x0000A31C File Offset: 0x0000851C
		// (set) Token: 0x06001E13 RID: 7699 RVA: 0x0000A324 File Offset: 0x00008524
		public float RotateDuration { get; private set; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x0000A32D File Offset: 0x0000852D
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x0000A335 File Offset: 0x00008535
		public float ScaleDuration { get; private set; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x0000A33E File Offset: 0x0000853E
		// (set) Token: 0x06001E17 RID: 7703 RVA: 0x0000A346 File Offset: 0x00008546
		public AnimationCurve ScaleCurve { get; private set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x0000A34F File Offset: 0x0000854F
		// (set) Token: 0x06001E19 RID: 7705 RVA: 0x0000A357 File Offset: 0x00008557
		public AnimationCurve RotateCurve { get; private set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x0000A360 File Offset: 0x00008560
		// (set) Token: 0x06001E1B RID: 7707 RVA: 0x0000A368 File Offset: 0x00008568
		public float ScaleTime { get; private set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x0000A371 File Offset: 0x00008571
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x0000A379 File Offset: 0x00008579
		public float KeyUnlockParticleTime { get; private set; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0000A382 File Offset: 0x00008582
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x0000A38A File Offset: 0x0000858A
		public float UnlockSoundTime { get; private set; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0000A393 File Offset: 0x00008593
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x0000A39B File Offset: 0x0000859B
		public float KeySfxTime { get; set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x0000A3A4 File Offset: 0x000085A4
		// (set) Token: 0x06001E23 RID: 7715 RVA: 0x0000A3AC File Offset: 0x000085AC
		public float HideTime { get; private set; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x0000A3B5 File Offset: 0x000085B5
		// (set) Token: 0x06001E25 RID: 7717 RVA: 0x0000A3BD File Offset: 0x000085BD
		public float HideDuration { get; private set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x0000A3C6 File Offset: 0x000085C6
		// (set) Token: 0x06001E27 RID: 7719 RVA: 0x0000A3CE File Offset: 0x000085CE
		public Vector3 HideAnimScaleValue { get; private set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x0000A3D7 File Offset: 0x000085D7
		// (set) Token: 0x06001E29 RID: 7721 RVA: 0x0000A3DF File Offset: 0x000085DF
		public AnimationCurve HideCurve { get; private set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x0000A3E8 File Offset: 0x000085E8
		// (set) Token: 0x06001E2B RID: 7723 RVA: 0x0000A3F0 File Offset: 0x000085F0
		public float FadeOutTime { get; private set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x0000A3F9 File Offset: 0x000085F9
		// (set) Token: 0x06001E2D RID: 7725 RVA: 0x0000A401 File Offset: 0x00008601
		public float FadeOutDuration { get; private set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x0000A40A File Offset: 0x0000860A
		// (set) Token: 0x06001E2F RID: 7727 RVA: 0x0000A412 File Offset: 0x00008612
		public float CompletedBySnitchScaleDuration { get; set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x0000A41B File Offset: 0x0000861B
		// (set) Token: 0x06001E31 RID: 7729 RVA: 0x0000A423 File Offset: 0x00008623
		public AnimationCurve CompletedBySnitchScaleCurve { get; set; }

		// Token: 0x06001E32 RID: 7730 RVA: 0x0000A42C File Offset: 0x0000862C
		public bool TryGetDuckSprite(DuckType duckType, out Sprite sprite)
		{
			sprite = null;
			return false;
		}

		// Token: 0x0400104C RID: 4172
		[Header("Duck Sprites")]
		[SerializeField]
		private DuckViewConfigData[] _data;
	}
}
