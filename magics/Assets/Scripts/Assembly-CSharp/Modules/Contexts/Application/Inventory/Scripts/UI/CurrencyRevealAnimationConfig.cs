using System;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB5 RID: 2997
	[CreateAssetMenu(fileName = "CurrencyRevealAnimationConfig", menuName = "Configs/CurrencyRevealAnimationConfig")]
	public class CurrencyRevealAnimationConfig : ScriptableObject
	{
		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06006798 RID: 26520 RVA: 0x000218B9 File Offset: 0x0001FAB9
		// (set) Token: 0x06006799 RID: 26521 RVA: 0x000218C1 File Offset: 0x0001FAC1
		public float MoveUpDuration { get; private set; }

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x0600679A RID: 26522 RVA: 0x000218CA File Offset: 0x0001FACA
		// (set) Token: 0x0600679B RID: 26523 RVA: 0x000218D2 File Offset: 0x0001FAD2
		public AnimationCurve MoveUpCurve { get; private set; }

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x0600679C RID: 26524 RVA: 0x000218DB File Offset: 0x0001FADB
		// (set) Token: 0x0600679D RID: 26525 RVA: 0x000218E3 File Offset: 0x0001FAE3
		public float MoveUpTime { get; private set; }

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x0600679E RID: 26526 RVA: 0x000218EC File Offset: 0x0001FAEC
		// (set) Token: 0x0600679F RID: 26527 RVA: 0x000218F4 File Offset: 0x0001FAF4
		public float MoveUpMultiplier { get; set; }

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x060067A0 RID: 26528 RVA: 0x000218FD File Offset: 0x0001FAFD
		// (set) Token: 0x060067A1 RID: 26529 RVA: 0x00021905 File Offset: 0x0001FB05
		public Vector3 EndScale { get; private set; }

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x060067A2 RID: 26530 RVA: 0x0002190E File Offset: 0x0001FB0E
		// (set) Token: 0x060067A3 RID: 26531 RVA: 0x00021916 File Offset: 0x0001FB16
		public float ScaleDuration { get; private set; }

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x060067A4 RID: 26532 RVA: 0x0002191F File Offset: 0x0001FB1F
		// (set) Token: 0x060067A5 RID: 26533 RVA: 0x00021927 File Offset: 0x0001FB27
		public AnimationCurve ScaleCurve { get; private set; }

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x060067A6 RID: 26534 RVA: 0x00021930 File Offset: 0x0001FB30
		// (set) Token: 0x060067A7 RID: 26535 RVA: 0x00021938 File Offset: 0x0001FB38
		public float FadeDuration { get; private set; }

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x060067A8 RID: 26536 RVA: 0x00021941 File Offset: 0x0001FB41
		// (set) Token: 0x060067A9 RID: 26537 RVA: 0x00021949 File Offset: 0x0001FB49
		public float FadeTime { get; private set; }

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x060067AA RID: 26538 RVA: 0x00021952 File Offset: 0x0001FB52
		// (set) Token: 0x060067AB RID: 26539 RVA: 0x0002195A File Offset: 0x0001FB5A
		public float ParticleTime { get; private set; }

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x060067AC RID: 26540 RVA: 0x00021963 File Offset: 0x0001FB63
		// (set) Token: 0x060067AD RID: 26541 RVA: 0x0002196B File Offset: 0x0001FB6B
		public bool ShouldIncreaseSortingOrder { get; private set; }
	}
}
