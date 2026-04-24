using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F2 RID: 1010
	[CreateAssetMenu(fileName = "BottleAnimationForGeneratorConfig", menuName = "Configs/BottleAnimationForGeneratorConfig")]
	public class BottleAnimationForGeneratorConfig : ScriptableObject
	{
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x000083DB File Offset: 0x000065DB
		// (set) Token: 0x060017BA RID: 6074 RVA: 0x000083E3 File Offset: 0x000065E3
		public float Rotation { get; private set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x000083EC File Offset: 0x000065EC
		// (set) Token: 0x060017BC RID: 6076 RVA: 0x000083F4 File Offset: 0x000065F4
		public float DecreaseRotation { get; private set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x000083FD File Offset: 0x000065FD
		// (set) Token: 0x060017BE RID: 6078 RVA: 0x00008405 File Offset: 0x00006605
		public float RotationDuration { get; private set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x0000840E File Offset: 0x0000660E
		// (set) Token: 0x060017C0 RID: 6080 RVA: 0x00008416 File Offset: 0x00006616
		public AnimationCurve RotationAnimationCurve { get; private set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x0000841F File Offset: 0x0000661F
		// (set) Token: 0x060017C2 RID: 6082 RVA: 0x00008427 File Offset: 0x00006627
		public int RotateLoopCount { get; private set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x00008430 File Offset: 0x00006630
		// (set) Token: 0x060017C4 RID: 6084 RVA: 0x00008438 File Offset: 0x00006638
		public float ClipsDuration { get; private set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x00008441 File Offset: 0x00006641
		// (set) Token: 0x060017C6 RID: 6086 RVA: 0x00008449 File Offset: 0x00006649
		public AnimationCurve ClipsCurve { get; private set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x00008452 File Offset: 0x00006652
		// (set) Token: 0x060017C8 RID: 6088 RVA: 0x0000845A File Offset: 0x0000665A
		public float ExplosionRotation { get; private set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x00008463 File Offset: 0x00006663
		// (set) Token: 0x060017CA RID: 6090 RVA: 0x0000846B File Offset: 0x0000666B
		public float ExplosionDecreaseRotation { get; private set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x00008474 File Offset: 0x00006674
		// (set) Token: 0x060017CC RID: 6092 RVA: 0x0000847C File Offset: 0x0000667C
		public float ExplosionRotationDuration { get; private set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x00008485 File Offset: 0x00006685
		// (set) Token: 0x060017CE RID: 6094 RVA: 0x0000848D File Offset: 0x0000668D
		public AnimationCurve ExplosionRotationAnimationCurve { get; private set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x00008496 File Offset: 0x00006696
		// (set) Token: 0x060017D0 RID: 6096 RVA: 0x0000849E File Offset: 0x0000669E
		public int ExplosionRotateLoopCount { get; private set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060017D1 RID: 6097 RVA: 0x000084A7 File Offset: 0x000066A7
		// (set) Token: 0x060017D2 RID: 6098 RVA: 0x000084AF File Offset: 0x000066AF
		public float ExplosionPositionDuration { get; private set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x000084B8 File Offset: 0x000066B8
		// (set) Token: 0x060017D4 RID: 6100 RVA: 0x000084C0 File Offset: 0x000066C0
		public AnimationCurve ExplosionPositionAnimationCurve { get; private set; }

		// Token: 0x060017D5 RID: 6101 RVA: 0x000084C9 File Offset: 0x000066C9
		[Button]
		public void PlayGeneratorFillAnimation()
		{
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000084CB File Offset: 0x000066CB
		[Button]
		public void PlayGeneratorExplosionAnimation()
		{
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x000084CD File Offset: 0x000066CD
		[Button]
		public void ResetGenerator()
		{
		}
	}
}
