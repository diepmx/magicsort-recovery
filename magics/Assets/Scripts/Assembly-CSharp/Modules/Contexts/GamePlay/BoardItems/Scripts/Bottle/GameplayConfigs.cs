using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Bottle;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Ice;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x02000406 RID: 1030
	[CreateAssetMenu(fileName = "GameplayConfigs", menuName = "Configs/GameplayConfigs")]
	public class GameplayConfigs : ScriptableObject
	{
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x000089A6 File Offset: 0x00006BA6
		// (set) Token: 0x0600191B RID: 6427 RVA: 0x000089AE File Offset: 0x00006BAE
		public BottleCollectionCameraConfig BottleCollectionCameraConfig { get; private set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x000089B7 File Offset: 0x00006BB7
		// (set) Token: 0x0600191D RID: 6429 RVA: 0x000089BF File Offset: 0x00006BBF
		public BottleCollectionCameraConfig BottleCollectionCameraConfigNewBackground { get; private set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x000089C8 File Offset: 0x00006BC8
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x000089D0 File Offset: 0x00006BD0
		public BottleCollectionCameraConfig BottleCollectionZoomedCameraConfig { get; private set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x000089D9 File Offset: 0x00006BD9
		// (set) Token: 0x06001921 RID: 6433 RVA: 0x000089E1 File Offset: 0x00006BE1
		public BottleCollectionCameraConfig BottleCollectionZoomedAndNewBackgroundCameraConfig { get; private set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x000089EA File Offset: 0x00006BEA
		// (set) Token: 0x06001923 RID: 6435 RVA: 0x000089F2 File Offset: 0x00006BF2
		public FailFlowAnimationConfig FailFlowAnimationTallBottlesConfig { get; private set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x000089FB File Offset: 0x00006BFB
		// (set) Token: 0x06001925 RID: 6437 RVA: 0x00008A03 File Offset: 0x00006C03
		public GameUIViewConfig GameUIViewTallBottlesConfig { get; private set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x00008A0C File Offset: 0x00006C0C
		// (set) Token: 0x06001927 RID: 6439 RVA: 0x00008A14 File Offset: 0x00006C14
		public GameUIViewConfig GameUIViewTallBottlesAndNewBackgroundCameraConfig { get; private set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x00008A1D File Offset: 0x00006C1D
		// (set) Token: 0x06001929 RID: 6441 RVA: 0x00008A25 File Offset: 0x00006C25
		public ConfigsByBottleHeight ConfigsByBottleHeight { get; private set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x00008A2E File Offset: 0x00006C2E
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x00008A36 File Offset: 0x00006C36
		public LevelEntranceAnimationConfig LevelEntranceAnimationConfig { get; private set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x00008A3F File Offset: 0x00006C3F
		// (set) Token: 0x0600192D RID: 6445 RVA: 0x00008A47 File Offset: 0x00006C47
		public InLevelBoosterAnimationConfig InLevelBoosterAnimationConfig { get; private set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x00008A50 File Offset: 0x00006C50
		// (set) Token: 0x0600192F RID: 6447 RVA: 0x00008A58 File Offset: 0x00006C58
		public IceConfig IceConfig { get; private set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x00008A61 File Offset: 0x00006C61
		// (set) Token: 0x06001931 RID: 6449 RVA: 0x00008A69 File Offset: 0x00006C69
		public BottleCollectionPlacementConfig BottleCollectionPlacementConfig { get; private set; }
	}
}
