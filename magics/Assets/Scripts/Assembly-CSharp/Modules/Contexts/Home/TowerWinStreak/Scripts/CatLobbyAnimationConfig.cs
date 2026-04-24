using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004E9 RID: 1257
	[CreateAssetMenu(fileName = "CatLobbyAnimationConfig", menuName = "Configs/CatLobbyAnimationConfig", order = 1)]
	public class CatLobbyAnimationConfig : ScriptableObject
	{
		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x0000C445 File Offset: 0x0000A645
		// (set) Token: 0x0600246D RID: 9325 RVA: 0x0000C44D File Offset: 0x0000A64D
		public float AnimationTypeInterval { get; private set; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x0000C456 File Offset: 0x0000A656
		// (set) Token: 0x0600246F RID: 9327 RVA: 0x0000C45E File Offset: 0x0000A65E
		public Vector3 BroomHitRotation { get; private set; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x0000C467 File Offset: 0x0000A667
		// (set) Token: 0x06002471 RID: 9329 RVA: 0x0000C46F File Offset: 0x0000A66F
		public float BroomHitDuration { get; private set; }

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06002472 RID: 9330 RVA: 0x0000C478 File Offset: 0x0000A678
		// (set) Token: 0x06002473 RID: 9331 RVA: 0x0000C480 File Offset: 0x0000A680
		public AnimationCurve BroomHitCurve { get; private set; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x0000C489 File Offset: 0x0000A689
		// (set) Token: 0x06002475 RID: 9333 RVA: 0x0000C491 File Offset: 0x0000A691
		public float BroomFirstJumpOffset { get; private set; }

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x0000C49A File Offset: 0x0000A69A
		// (set) Token: 0x06002477 RID: 9335 RVA: 0x0000C4A2 File Offset: 0x0000A6A2
		public float BroomSecondJumpOffset { get; private set; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x0000C4AB File Offset: 0x0000A6AB
		// (set) Token: 0x06002479 RID: 9337 RVA: 0x0000C4B3 File Offset: 0x0000A6B3
		public float BroomFirstJumpDuration { get; private set; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600247A RID: 9338 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		// (set) Token: 0x0600247B RID: 9339 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
		public float BroomSecondJumpDuration { get; private set; }

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x0000C4CD File Offset: 0x0000A6CD
		// (set) Token: 0x0600247D RID: 9341 RVA: 0x0000C4D5 File Offset: 0x0000A6D5
		public AnimationCurve BroomJumpCurve { get; private set; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x0600247E RID: 9342 RVA: 0x0000C4DE File Offset: 0x0000A6DE
		// (set) Token: 0x0600247F RID: 9343 RVA: 0x0000C4E6 File Offset: 0x0000A6E6
		public AnimationCurve BroomSecondJumpCurve { get; private set; }
	}
}
