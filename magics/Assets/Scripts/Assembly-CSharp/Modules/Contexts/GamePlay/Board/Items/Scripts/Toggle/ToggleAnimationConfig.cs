using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Toggle
{
	// Token: 0x0200043A RID: 1082
	[CreateAssetMenu(fileName = "ToggleAnimationConfig", menuName = "Configs/ToggleAnimationConfig")]
	public class ToggleAnimationConfig : ScriptableObject
	{
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x000093A5 File Offset: 0x000075A5
		// (set) Token: 0x06001AED RID: 6893 RVA: 0x000093AD File Offset: 0x000075AD
		public float ToggleAnimationDuration { get; private set; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x000093B6 File Offset: 0x000075B6
		// (set) Token: 0x06001AEF RID: 6895 RVA: 0x000093BE File Offset: 0x000075BE
		public float ToggleOpenAnimationDurationTotal { get; private set; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000093C7 File Offset: 0x000075C7
		// (set) Token: 0x06001AF1 RID: 6897 RVA: 0x000093CF File Offset: 0x000075CF
		public float ToggleOpenAnimationDurationWithoutSway { get; private set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000093D8 File Offset: 0x000075D8
		// (set) Token: 0x06001AF3 RID: 6899 RVA: 0x000093E0 File Offset: 0x000075E0
		public float ToggleAnimationLockDelayTime { get; private set; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x000093E9 File Offset: 0x000075E9
		// (set) Token: 0x06001AF5 RID: 6901 RVA: 0x000093F1 File Offset: 0x000075F1
		public float ToggleCloseAnimationDuration { get; private set; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x000093FA File Offset: 0x000075FA
		// (set) Token: 0x06001AF7 RID: 6903 RVA: 0x00009402 File Offset: 0x00007602
		public float CloseCapAnimationStartTime { get; private set; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x0000940B File Offset: 0x0000760B
		// (set) Token: 0x06001AF9 RID: 6905 RVA: 0x00009413 File Offset: 0x00007613
		public float OpenCapAnimationStartTime { get; private set; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x0000941C File Offset: 0x0000761C
		// (set) Token: 0x06001AFB RID: 6907 RVA: 0x00009424 File Offset: 0x00007624
		public float SwayAnimationStartTime { get; private set; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x0000942D File Offset: 0x0000762D
		// (set) Token: 0x06001AFD RID: 6909 RVA: 0x00009435 File Offset: 0x00007635
		public float MoveAnimationDuration { get; private set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x0000943E File Offset: 0x0000763E
		// (set) Token: 0x06001AFF RID: 6911 RVA: 0x00009446 File Offset: 0x00007646
		public float SFXDelay { get; private set; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x0000944F File Offset: 0x0000764F
		// (set) Token: 0x06001B01 RID: 6913 RVA: 0x00009457 File Offset: 0x00007657
		public float CompleteAnimationDuration { get; private set; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x00009460 File Offset: 0x00007660
		// (set) Token: 0x06001B03 RID: 6915 RVA: 0x00009468 File Offset: 0x00007668
		public Vector3 ShrinkScaleForToggleOpen { get; private set; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x00009471 File Offset: 0x00007671
		// (set) Token: 0x06001B05 RID: 6917 RVA: 0x00009479 File Offset: 0x00007679
		public float ShrinkDurationForToggleOpen { get; private set; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x00009482 File Offset: 0x00007682
		// (set) Token: 0x06001B07 RID: 6919 RVA: 0x0000948A File Offset: 0x0000768A
		public AnimationCurve ShrinkCurveForToggleOpen { get; private set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x00009493 File Offset: 0x00007693
		// (set) Token: 0x06001B09 RID: 6921 RVA: 0x0000949B File Offset: 0x0000769B
		public Vector3 StretchScaleForToggleOpen { get; private set; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x000094A4 File Offset: 0x000076A4
		// (set) Token: 0x06001B0B RID: 6923 RVA: 0x000094AC File Offset: 0x000076AC
		public float StretchDurationForToggleOpen { get; private set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x000094B5 File Offset: 0x000076B5
		// (set) Token: 0x06001B0D RID: 6925 RVA: 0x000094BD File Offset: 0x000076BD
		public AnimationCurve StretchCurveForToggleOpen { get; private set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x000094C6 File Offset: 0x000076C6
		// (set) Token: 0x06001B0F RID: 6927 RVA: 0x000094CE File Offset: 0x000076CE
		public float ReturnToNormalScaleDurationForToggleOpen { get; private set; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000094D7 File Offset: 0x000076D7
		// (set) Token: 0x06001B11 RID: 6929 RVA: 0x000094DF File Offset: 0x000076DF
		public AnimationCurve ReturnToNormalScaleCurveForToggleOpen { get; private set; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x000094E8 File Offset: 0x000076E8
		// (set) Token: 0x06001B13 RID: 6931 RVA: 0x000094F0 File Offset: 0x000076F0
		public float DelayBeforeShrinkForToggleOpen { get; private set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x000094F9 File Offset: 0x000076F9
		// (set) Token: 0x06001B15 RID: 6933 RVA: 0x00009501 File Offset: 0x00007701
		public Vector3 ShrinkScaleForToggleClose { get; private set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0000950A File Offset: 0x0000770A
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x00009512 File Offset: 0x00007712
		public float ShrinkDurationForToggleClose { get; private set; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x0000951B File Offset: 0x0000771B
		// (set) Token: 0x06001B19 RID: 6937 RVA: 0x00009523 File Offset: 0x00007723
		public AnimationCurve ShrinkCurveForToggleClose { get; private set; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0000952C File Offset: 0x0000772C
		// (set) Token: 0x06001B1B RID: 6939 RVA: 0x00009534 File Offset: 0x00007734
		public Vector3 StretchScaleForToggleClose { get; private set; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x0000953D File Offset: 0x0000773D
		// (set) Token: 0x06001B1D RID: 6941 RVA: 0x00009545 File Offset: 0x00007745
		public float StretchDurationForToggleClose { get; private set; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0000954E File Offset: 0x0000774E
		// (set) Token: 0x06001B1F RID: 6943 RVA: 0x00009556 File Offset: 0x00007756
		public AnimationCurve StretchCurveForToggleClose { get; private set; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x0000955F File Offset: 0x0000775F
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x00009567 File Offset: 0x00007767
		public float ReturnToNormalScaleDurationForToggleClose { get; private set; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x00009570 File Offset: 0x00007770
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x00009578 File Offset: 0x00007778
		public AnimationCurve ReturnToNormalScaleCurveForToggleClose { get; private set; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x00009581 File Offset: 0x00007781
		// (set) Token: 0x06001B25 RID: 6949 RVA: 0x00009589 File Offset: 0x00007789
		public float DelayBeforeShrinkForToggleClose { get; private set; }
	}
}
