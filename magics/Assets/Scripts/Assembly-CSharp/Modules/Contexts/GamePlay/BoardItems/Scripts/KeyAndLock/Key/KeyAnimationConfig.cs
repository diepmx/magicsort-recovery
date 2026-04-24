using System;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key
{
	// Token: 0x020003E7 RID: 999
	[CreateAssetMenu(fileName = "KeyAnimationConfig", menuName = "Configs/KeyAnimationConfig")]
	public class KeyAnimationConfig : ScriptableObject
	{
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600170A RID: 5898 RVA: 0x00008052 File Offset: 0x00006252
		// (set) Token: 0x0600170B RID: 5899 RVA: 0x0000805A File Offset: 0x0000625A
		public float BezierDuration { get; private set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600170C RID: 5900 RVA: 0x00008063 File Offset: 0x00006263
		// (set) Token: 0x0600170D RID: 5901 RVA: 0x0000806B File Offset: 0x0000626B
		public float BezierMoveTime { get; private set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x00008074 File Offset: 0x00006274
		// (set) Token: 0x0600170F RID: 5903 RVA: 0x0000807C File Offset: 0x0000627C
		public AnimationCurve BezierSpeedCurve { get; private set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x00008085 File Offset: 0x00006285
		// (set) Token: 0x06001711 RID: 5905 RVA: 0x0000808D File Offset: 0x0000628D
		public float AdditionalCeilingOffset { get; private set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x00008096 File Offset: 0x00006296
		// (set) Token: 0x06001713 RID: 5907 RVA: 0x0000809E File Offset: 0x0000629E
		public float KeyRevealParticleTime { get; private set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x000080A7 File Offset: 0x000062A7
		// (set) Token: 0x06001715 RID: 5909 RVA: 0x000080AF File Offset: 0x000062AF
		public Vector3 PrepareTopPosition { get; private set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x000080B8 File Offset: 0x000062B8
		// (set) Token: 0x06001717 RID: 5911 RVA: 0x000080C0 File Offset: 0x000062C0
		public float PrepareDuration { get; private set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x000080C9 File Offset: 0x000062C9
		// (set) Token: 0x06001719 RID: 5913 RVA: 0x000080D1 File Offset: 0x000062D1
		public AnimationCurve PrepareCurve { get; private set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x000080DA File Offset: 0x000062DA
		// (set) Token: 0x0600171B RID: 5915 RVA: 0x000080E2 File Offset: 0x000062E2
		public float PrepareTime { get; private set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x000080EB File Offset: 0x000062EB
		// (set) Token: 0x0600171D RID: 5917 RVA: 0x000080F3 File Offset: 0x000062F3
		public float EndTime { get; private set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x000080FC File Offset: 0x000062FC
		// (set) Token: 0x0600171F RID: 5919 RVA: 0x00008104 File Offset: 0x00006304
		public float RotateDuration { get; private set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x0000810D File Offset: 0x0000630D
		// (set) Token: 0x06001721 RID: 5921 RVA: 0x00008115 File Offset: 0x00006315
		public float ScaleDuration { get; private set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x0000811E File Offset: 0x0000631E
		// (set) Token: 0x06001723 RID: 5923 RVA: 0x00008126 File Offset: 0x00006326
		public AnimationCurve ScaleCurve { get; private set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x0000812F File Offset: 0x0000632F
		// (set) Token: 0x06001725 RID: 5925 RVA: 0x00008137 File Offset: 0x00006337
		public AnimationCurve RotateCurve { get; private set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x00008140 File Offset: 0x00006340
		// (set) Token: 0x06001727 RID: 5927 RVA: 0x00008148 File Offset: 0x00006348
		public float RotateTime { get; private set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x00008151 File Offset: 0x00006351
		// (set) Token: 0x06001729 RID: 5929 RVA: 0x00008159 File Offset: 0x00006359
		public float ScaleTime { get; private set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x0600172A RID: 5930 RVA: 0x00008162 File Offset: 0x00006362
		// (set) Token: 0x0600172B RID: 5931 RVA: 0x0000816A File Offset: 0x0000636A
		public float KeyUnlockParticleTime { get; private set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00008173 File Offset: 0x00006373
		// (set) Token: 0x0600172D RID: 5933 RVA: 0x0000817B File Offset: 0x0000637B
		public float UnlockSoundTime { get; private set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600172E RID: 5934 RVA: 0x00008184 File Offset: 0x00006384
		// (set) Token: 0x0600172F RID: 5935 RVA: 0x0000818C File Offset: 0x0000638C
		public float KeySfxTime { get; set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x00008195 File Offset: 0x00006395
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x0000819D File Offset: 0x0000639D
		public float CompletedBySnitchScaleDuration { get; set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x000081A6 File Offset: 0x000063A6
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x000081AE File Offset: 0x000063AE
		public AnimationCurve CompletedBySnitchScaleCurve { get; set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x000081B7 File Offset: 0x000063B7
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x000081BF File Offset: 0x000063BF
		public Sprite WoodKeySprite { get; private set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x000081C8 File Offset: 0x000063C8
		// (set) Token: 0x06001737 RID: 5943 RVA: 0x000081D0 File Offset: 0x000063D0
		public Sprite MetalKeySprite { get; private set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x000081D9 File Offset: 0x000063D9
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x000081E1 File Offset: 0x000063E1
		public Sprite GoldKeySprite { get; private set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x000081EA File Offset: 0x000063EA
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x000081F2 File Offset: 0x000063F2
		public SpriteLibraryAsset GrayKeyLibrary { get; private set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x000081FB File Offset: 0x000063FB
		// (set) Token: 0x0600173D RID: 5949 RVA: 0x00008203 File Offset: 0x00006403
		public SpriteLibraryAsset YellowKeyLibrary { get; private set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x0000820C File Offset: 0x0000640C
		// (set) Token: 0x0600173F RID: 5951 RVA: 0x00008214 File Offset: 0x00006414
		public SpriteLibraryAsset WhiteKeyLibrary { get; private set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x0000821D File Offset: 0x0000641D
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x00008225 File Offset: 0x00006425
		public SpriteLibraryAsset OrangeKeyLibrary { get; private set; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x0000822E File Offset: 0x0000642E
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x00008236 File Offset: 0x00006436
		public SpriteLibraryAsset WineKeyLibrary { get; private set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x0000823F File Offset: 0x0000643F
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x00008247 File Offset: 0x00006447
		public SpriteLibraryAsset GreenKeyLibrary { get; private set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00008250 File Offset: 0x00006450
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x00008258 File Offset: 0x00006458
		public SpriteLibraryAsset GrayLockLibrary { get; private set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x00008261 File Offset: 0x00006461
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x00008269 File Offset: 0x00006469
		public SpriteLibraryAsset YellowLockLibrary { get; private set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x00008272 File Offset: 0x00006472
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x0000827A File Offset: 0x0000647A
		public SpriteLibraryAsset OrangeLockLibrary { get; private set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x00008283 File Offset: 0x00006483
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x0000828B File Offset: 0x0000648B
		public SpriteLibraryAsset WineLockLibrary { get; private set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x00008294 File Offset: 0x00006494
		// (set) Token: 0x0600174F RID: 5967 RVA: 0x0000829C File Offset: 0x0000649C
		public SpriteLibraryAsset GreenLockLibrary { get; private set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x000082A5 File Offset: 0x000064A5
		// (set) Token: 0x06001751 RID: 5969 RVA: 0x000082AD File Offset: 0x000064AD
		public SpriteLibraryAsset WhiteLockLibrary { get; private set; }
	}
}
