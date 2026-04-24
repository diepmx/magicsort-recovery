using System;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C1 RID: 2497
	[CreateAssetMenu(fileName = "JetpackRaceBannerAnimationConfig", menuName = "Configs/JetpackRaceBannerAnimationConfig")]
	public class JetpackRaceBannerAnimationConfig : ScriptableObject
	{
		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x0600545A RID: 21594 RVA: 0x0001B949 File Offset: 0x00019B49
		// (set) Token: 0x0600545B RID: 21595 RVA: 0x0001B951 File Offset: 0x00019B51
		public Vector3 ScaleInTarget { get; private set; }

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x0600545C RID: 21596 RVA: 0x0001B95A File Offset: 0x00019B5A
		// (set) Token: 0x0600545D RID: 21597 RVA: 0x0001B962 File Offset: 0x00019B62
		public float ScaleInDuration { get; private set; }

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x0600545E RID: 21598 RVA: 0x0001B96B File Offset: 0x00019B6B
		// (set) Token: 0x0600545F RID: 21599 RVA: 0x0001B973 File Offset: 0x00019B73
		public AnimationCurve ScaleInCurve { get; private set; }

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06005460 RID: 21600 RVA: 0x0001B97C File Offset: 0x00019B7C
		// (set) Token: 0x06005461 RID: 21601 RVA: 0x0001B984 File Offset: 0x00019B84
		public float ScaleOutDuration { get; private set; }

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x0001B98D File Offset: 0x00019B8D
		// (set) Token: 0x06005463 RID: 21603 RVA: 0x0001B995 File Offset: 0x00019B95
		public AnimationCurve ScaleOutCurve { get; private set; }

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06005464 RID: 21604 RVA: 0x0001B99E File Offset: 0x00019B9E
		// (set) Token: 0x06005465 RID: 21605 RVA: 0x0001B9A6 File Offset: 0x00019BA6
		public float UserViewMoveDuration { get; private set; }

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06005466 RID: 21606 RVA: 0x0001B9AF File Offset: 0x00019BAF
		// (set) Token: 0x06005467 RID: 21607 RVA: 0x0001B9B7 File Offset: 0x00019BB7
		public AnimationCurve UserViewMoveCurve { get; private set; }

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06005468 RID: 21608 RVA: 0x0001B9C0 File Offset: 0x00019BC0
		// (set) Token: 0x06005469 RID: 21609 RVA: 0x0001B9C8 File Offset: 0x00019BC8
		public float OpponentViewMoveDuration { get; private set; }

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x0600546A RID: 21610 RVA: 0x0001B9D1 File Offset: 0x00019BD1
		// (set) Token: 0x0600546B RID: 21611 RVA: 0x0001B9D9 File Offset: 0x00019BD9
		public AnimationCurve OpponentViewMoveCurve { get; private set; }

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x0600546C RID: 21612 RVA: 0x0001B9E2 File Offset: 0x00019BE2
		// (set) Token: 0x0600546D RID: 21613 RVA: 0x0001B9EA File Offset: 0x00019BEA
		public float ParticleTime { get; private set; }

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x0600546E RID: 21614 RVA: 0x0001B9F3 File Offset: 0x00019BF3
		// (set) Token: 0x0600546F RID: 21615 RVA: 0x0001B9FB File Offset: 0x00019BFB
		public Vector3 ParticleOffset { get; private set; }

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06005470 RID: 21616 RVA: 0x0001BA04 File Offset: 0x00019C04
		// (set) Token: 0x06005471 RID: 21617 RVA: 0x0001BA0C File Offset: 0x00019C0C
		public float UserRankScaleDuration { get; private set; }

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06005472 RID: 21618 RVA: 0x0001BA15 File Offset: 0x00019C15
		// (set) Token: 0x06005473 RID: 21619 RVA: 0x0001BA1D File Offset: 0x00019C1D
		public AnimationCurve UserRankScaleInCurve { get; private set; }

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06005474 RID: 21620 RVA: 0x0001BA26 File Offset: 0x00019C26
		// (set) Token: 0x06005475 RID: 21621 RVA: 0x0001BA2E File Offset: 0x00019C2E
		public AnimationCurve UserRankScaleOutCurve { get; private set; }

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06005476 RID: 21622 RVA: 0x0001BA37 File Offset: 0x00019C37
		// (set) Token: 0x06005477 RID: 21623 RVA: 0x0001BA3F File Offset: 0x00019C3F
		public float AnimationDelay { get; private set; }
	}
}
