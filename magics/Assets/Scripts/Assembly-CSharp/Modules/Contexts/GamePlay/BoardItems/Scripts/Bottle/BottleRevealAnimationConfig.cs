using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F9 RID: 1017
	[CreateAssetMenu(fileName = "BottleRevealAnimationConfig", menuName = "Configs/BottleRevealAnimationConfig")]
	public class BottleRevealAnimationConfig : ScriptableObject
	{
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x0000876E File Offset: 0x0000696E
		// (set) Token: 0x060018AD RID: 6317 RVA: 0x00008776 File Offset: 0x00006976
		public Ease RevealEase { get; private set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x0000877F File Offset: 0x0000697F
		// (set) Token: 0x060018AF RID: 6319 RVA: 0x00008787 File Offset: 0x00006987
		public float RevealDuration { get; private set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x00008790 File Offset: 0x00006990
		// (set) Token: 0x060018B1 RID: 6321 RVA: 0x00008798 File Offset: 0x00006998
		public float RevealEndValue { get; private set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x000087A1 File Offset: 0x000069A1
		// (set) Token: 0x060018B3 RID: 6323 RVA: 0x000087A9 File Offset: 0x000069A9
		public float RevealStartValue { get; private set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000087B2 File Offset: 0x000069B2
		// (set) Token: 0x060018B5 RID: 6325 RVA: 0x000087BA File Offset: 0x000069BA
		public float AdditionalSpritesFadeInDelay { get; private set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x000087C3 File Offset: 0x000069C3
		// (set) Token: 0x060018B7 RID: 6327 RVA: 0x000087CB File Offset: 0x000069CB
		public float AdditionalSpritesFadeInDuration { get; private set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x000087D4 File Offset: 0x000069D4
		// (set) Token: 0x060018B9 RID: 6329 RVA: 0x000087DC File Offset: 0x000069DC
		public Material SpriteMaterial { get; private set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x000087E5 File Offset: 0x000069E5
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x000087ED File Offset: 0x000069ED
		public Material RevealMaterial { get; private set; }

		// Token: 0x04000D1A RID: 3354
		public readonly int RevealHeight;
	}
}
