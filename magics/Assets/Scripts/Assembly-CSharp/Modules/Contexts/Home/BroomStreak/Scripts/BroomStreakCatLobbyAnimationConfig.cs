using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AEE RID: 2798
	[CreateAssetMenu(fileName = "CatLobbyAnimationConfig", menuName = "Configs/CatLobbyAnimationConfig", order = 1)]
	public class BroomStreakCatLobbyAnimationConfig : ScriptableObject
	{
		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x06005FA8 RID: 24488 RVA: 0x0001F31D File Offset: 0x0001D51D
		// (set) Token: 0x06005FA9 RID: 24489 RVA: 0x0001F325 File Offset: 0x0001D525
		public float AnimationTypeInterval { get; private set; }

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06005FAA RID: 24490 RVA: 0x0001F32E File Offset: 0x0001D52E
		// (set) Token: 0x06005FAB RID: 24491 RVA: 0x0001F336 File Offset: 0x0001D536
		public Vector3 BroomHitRotation { get; private set; }

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06005FAC RID: 24492 RVA: 0x0001F33F File Offset: 0x0001D53F
		// (set) Token: 0x06005FAD RID: 24493 RVA: 0x0001F347 File Offset: 0x0001D547
		public float BroomHitDuration { get; private set; }

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06005FAE RID: 24494 RVA: 0x0001F350 File Offset: 0x0001D550
		// (set) Token: 0x06005FAF RID: 24495 RVA: 0x0001F358 File Offset: 0x0001D558
		public AnimationCurve BroomHitCurve { get; private set; }

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06005FB0 RID: 24496 RVA: 0x0001F361 File Offset: 0x0001D561
		// (set) Token: 0x06005FB1 RID: 24497 RVA: 0x0001F369 File Offset: 0x0001D569
		public float BroomFirstJumpOffset { get; private set; }

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06005FB2 RID: 24498 RVA: 0x0001F372 File Offset: 0x0001D572
		// (set) Token: 0x06005FB3 RID: 24499 RVA: 0x0001F37A File Offset: 0x0001D57A
		public float BroomSecondJumpOffset { get; private set; }

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06005FB4 RID: 24500 RVA: 0x0001F383 File Offset: 0x0001D583
		// (set) Token: 0x06005FB5 RID: 24501 RVA: 0x0001F38B File Offset: 0x0001D58B
		public float BroomFirstJumpDuration { get; private set; }

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06005FB6 RID: 24502 RVA: 0x0001F394 File Offset: 0x0001D594
		// (set) Token: 0x06005FB7 RID: 24503 RVA: 0x0001F39C File Offset: 0x0001D59C
		public float BroomSecondJumpDuration { get; private set; }

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06005FB8 RID: 24504 RVA: 0x0001F3A5 File Offset: 0x0001D5A5
		// (set) Token: 0x06005FB9 RID: 24505 RVA: 0x0001F3AD File Offset: 0x0001D5AD
		public AnimationCurve BroomJumpCurve { get; private set; }

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06005FBA RID: 24506 RVA: 0x0001F3B6 File Offset: 0x0001D5B6
		// (set) Token: 0x06005FBB RID: 24507 RVA: 0x0001F3BE File Offset: 0x0001D5BE
		public AnimationCurve BroomSecondJumpCurve { get; private set; }
	}
}
