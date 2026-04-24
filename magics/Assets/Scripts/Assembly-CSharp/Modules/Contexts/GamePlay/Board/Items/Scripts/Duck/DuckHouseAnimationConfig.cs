using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000469 RID: 1129
	[CreateAssetMenu(fileName = "DuckHouseAnimationConfig", menuName = "Configs/DuckHouseAnimationConfig")]
	public class DuckHouseAnimationConfig : ScriptableObject
	{
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x0000A43A File Offset: 0x0000863A
		// (set) Token: 0x06001E35 RID: 7733 RVA: 0x0000A442 File Offset: 0x00008642
		public float DuckRevealDuration { get; private set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x0000A44B File Offset: 0x0000864B
		// (set) Token: 0x06001E37 RID: 7735 RVA: 0x0000A453 File Offset: 0x00008653
		public float CoverOpenAnimTime { get; private set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x0000A45C File Offset: 0x0000865C
		// (set) Token: 0x06001E39 RID: 7737 RVA: 0x0000A464 File Offset: 0x00008664
		public AnimationClip CoverOpenClip { get; private set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x0000A46D File Offset: 0x0000866D
		// (set) Token: 0x06001E3B RID: 7739 RVA: 0x0000A475 File Offset: 0x00008675
		public float CoverCloseAnimTime { get; private set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x0000A47E File Offset: 0x0000867E
		// (set) Token: 0x06001E3D RID: 7741 RVA: 0x0000A486 File Offset: 0x00008686
		public AnimationClip CoverCloseClip { get; private set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x0000A48F File Offset: 0x0000868F
		// (set) Token: 0x06001E3F RID: 7743 RVA: 0x0000A497 File Offset: 0x00008697
		public float OpenCoverItemTime { get; private set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0000A4A0 File Offset: 0x000086A0
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x0000A4A8 File Offset: 0x000086A8
		public float CloseCoverItemTime { get; private set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0000A4B1 File Offset: 0x000086B1
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x0000A4B9 File Offset: 0x000086B9
		public AnimationClip CoverCloseInstantClip { get; private set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x0000A4C2 File Offset: 0x000086C2
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x0000A4CA File Offset: 0x000086CA
		public float UpdateRemainingCountTime { get; private set; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0000A4D3 File Offset: 0x000086D3
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x0000A4DB File Offset: 0x000086DB
		public float UpdateRemainingCountTimeForComplete { get; private set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x0000A4E4 File Offset: 0x000086E4
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x0000A4EC File Offset: 0x000086EC
		public float FillLightsAnimTime { get; private set; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x0000A4F5 File Offset: 0x000086F5
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x0000A4FD File Offset: 0x000086FD
		public AnimationClip[] FillLightClips { get; private set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x0000A506 File Offset: 0x00008706
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x0000A50E File Offset: 0x0000870E
		public float CoveredItemShakeTime { get; private set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x0000A517 File Offset: 0x00008717
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x0000A51F File Offset: 0x0000871F
		public AnimationClip ShakeClip { get; private set; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x0000A528 File Offset: 0x00008728
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x0000A530 File Offset: 0x00008730
		public Vector3 CoverItemInitialScale { get; private set; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x0000A539 File Offset: 0x00008739
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x0000A541 File Offset: 0x00008741
		public Vector3 CoverItemInitialPosition { get; private set; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x0000A54A File Offset: 0x0000874A
		// (set) Token: 0x06001E55 RID: 7765 RVA: 0x0000A552 File Offset: 0x00008752
		public float PunchScaleTime { get; private set; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x0000A55B File Offset: 0x0000875B
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x0000A563 File Offset: 0x00008763
		public int PunchScaleVibrato { get; private set; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x0000A56C File Offset: 0x0000876C
		// (set) Token: 0x06001E59 RID: 7769 RVA: 0x0000A574 File Offset: 0x00008774
		public float PunchScaleElasticity { get; private set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x0000A57D File Offset: 0x0000877D
		// (set) Token: 0x06001E5B RID: 7771 RVA: 0x0000A585 File Offset: 0x00008785
		public Vector3 PunchScaleValue { get; private set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x0000A58E File Offset: 0x0000878E
		// (set) Token: 0x06001E5D RID: 7773 RVA: 0x0000A596 File Offset: 0x00008796
		public AnimationCurve PunchScaleCurve { get; private set; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x0000A59F File Offset: 0x0000879F
		// (set) Token: 0x06001E5F RID: 7775 RVA: 0x0000A5A7 File Offset: 0x000087A7
		public Vector3 BottleStartScale { get; private set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001E60 RID: 7776 RVA: 0x0000A5B0 File Offset: 0x000087B0
		// (set) Token: 0x06001E61 RID: 7777 RVA: 0x0000A5B8 File Offset: 0x000087B8
		public float BottleScaleDuration { get; private set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001E62 RID: 7778 RVA: 0x0000A5C1 File Offset: 0x000087C1
		// (set) Token: 0x06001E63 RID: 7779 RVA: 0x0000A5C9 File Offset: 0x000087C9
		public AnimationCurve BottleScaleCurve { get; private set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x0000A5D2 File Offset: 0x000087D2
		// (set) Token: 0x06001E65 RID: 7781 RVA: 0x0000A5DA File Offset: 0x000087DA
		public Vector3 BottlePunchRotationTarget { get; private set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001E66 RID: 7782 RVA: 0x0000A5E3 File Offset: 0x000087E3
		// (set) Token: 0x06001E67 RID: 7783 RVA: 0x0000A5EB File Offset: 0x000087EB
		public float BottlePunchRotationDuration { get; private set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x0000A5F4 File Offset: 0x000087F4
		// (set) Token: 0x06001E69 RID: 7785 RVA: 0x0000A5FC File Offset: 0x000087FC
		public int BottlePunchRotationVibrato { get; private set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x0000A605 File Offset: 0x00008805
		// (set) Token: 0x06001E6B RID: 7787 RVA: 0x0000A60D File Offset: 0x0000880D
		public float BottleWaterShakeDelay { get; private set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x0000A616 File Offset: 0x00008816
		// (set) Token: 0x06001E6D RID: 7789 RVA: 0x0000A61E File Offset: 0x0000881E
		public float BottleYMoveTarget { get; set; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x0000A627 File Offset: 0x00008827
		// (set) Token: 0x06001E6F RID: 7791 RVA: 0x0000A62F File Offset: 0x0000882F
		public AnimationCurve BottleMoveYCurve { get; private set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x0000A638 File Offset: 0x00008838
		// (set) Token: 0x06001E71 RID: 7793 RVA: 0x0000A640 File Offset: 0x00008840
		public float BottleYMoveDuration { get; set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x0000A649 File Offset: 0x00008849
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x0000A651 File Offset: 0x00008851
		public float RandomOffsetTimeBetweenBottles { get; private set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0000A65A File Offset: 0x0000885A
		// (set) Token: 0x06001E75 RID: 7797 RVA: 0x0000A662 File Offset: 0x00008862
		public List<DuckHouseConfigForSize> DuckHouseConfigs { get; set; }

		// Token: 0x06001E76 RID: 7798 RVA: 0x0000A66B File Offset: 0x0000886B
		public string GetClipNameBySize(int size)
		{
			return null;
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0000A66E File Offset: 0x0000886E
		public DuckHouseConfigForSize GetDuckHouseConfigBySize(int size)
		{
			return null;
		}
	}
}
