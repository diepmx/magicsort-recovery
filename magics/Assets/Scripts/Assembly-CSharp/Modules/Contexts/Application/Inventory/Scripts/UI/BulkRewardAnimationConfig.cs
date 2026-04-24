using System;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB1 RID: 2993
	[CreateAssetMenu(fileName = "BulkRewardAnimationConfig", menuName = "Configs/BulkRewardAnimationConfig")]
	public class BulkRewardAnimationConfig : ScriptableObject
	{
		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x06006722 RID: 26402 RVA: 0x000215AD File Offset: 0x0001F7AD
		// (set) Token: 0x06006723 RID: 26403 RVA: 0x000215B5 File Offset: 0x0001F7B5
		public float BottomTextScaleInTime { get; private set; }

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06006724 RID: 26404 RVA: 0x000215BE File Offset: 0x0001F7BE
		// (set) Token: 0x06006725 RID: 26405 RVA: 0x000215C6 File Offset: 0x0001F7C6
		public float BottomTextScaleInDuration { get; private set; }

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x06006726 RID: 26406 RVA: 0x000215CF File Offset: 0x0001F7CF
		// (set) Token: 0x06006727 RID: 26407 RVA: 0x000215D7 File Offset: 0x0001F7D7
		public AnimationCurve BottomTextScaleInCurve { get; private set; }

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x06006728 RID: 26408 RVA: 0x000215E0 File Offset: 0x0001F7E0
		// (set) Token: 0x06006729 RID: 26409 RVA: 0x000215E8 File Offset: 0x0001F7E8
		public float TopTextScaleOutTime { get; private set; }

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x0600672A RID: 26410 RVA: 0x000215F1 File Offset: 0x0001F7F1
		// (set) Token: 0x0600672B RID: 26411 RVA: 0x000215F9 File Offset: 0x0001F7F9
		public float TopTextScaleOutDuration { get; private set; }

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x0600672C RID: 26412 RVA: 0x00021602 File Offset: 0x0001F802
		// (set) Token: 0x0600672D RID: 26413 RVA: 0x0002160A File Offset: 0x0001F80A
		public AnimationCurve TopTextScaleOutCurve { get; private set; }

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x0600672E RID: 26414 RVA: 0x00021613 File Offset: 0x0001F813
		// (set) Token: 0x0600672F RID: 26415 RVA: 0x0002161B File Offset: 0x0001F81B
		public float BotTextScaleOutTime { get; private set; }

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x06006730 RID: 26416 RVA: 0x00021624 File Offset: 0x0001F824
		// (set) Token: 0x06006731 RID: 26417 RVA: 0x0002162C File Offset: 0x0001F82C
		public float BottomTextScaleOutDuration { get; private set; }

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x06006732 RID: 26418 RVA: 0x00021635 File Offset: 0x0001F835
		// (set) Token: 0x06006733 RID: 26419 RVA: 0x0002163D File Offset: 0x0001F83D
		public AnimationCurve BottomTextScaleOutCurve { get; private set; }

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x06006734 RID: 26420 RVA: 0x00021646 File Offset: 0x0001F846
		// (set) Token: 0x06006735 RID: 26421 RVA: 0x0002164E File Offset: 0x0001F84E
		public float BackgroundFadeInTime { get; private set; }

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x06006736 RID: 26422 RVA: 0x00021657 File Offset: 0x0001F857
		// (set) Token: 0x06006737 RID: 26423 RVA: 0x0002165F File Offset: 0x0001F85F
		public float BackgroundFadeInValue { get; private set; }

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x06006738 RID: 26424 RVA: 0x00021668 File Offset: 0x0001F868
		// (set) Token: 0x06006739 RID: 26425 RVA: 0x00021670 File Offset: 0x0001F870
		public float BackgroundFadeInDuration { get; private set; }

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x0600673A RID: 26426 RVA: 0x00021679 File Offset: 0x0001F879
		// (set) Token: 0x0600673B RID: 26427 RVA: 0x00021681 File Offset: 0x0001F881
		public AnimationCurve BackgroundFadeInCurve { get; private set; }

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x0600673C RID: 26428 RVA: 0x0002168A File Offset: 0x0001F88A
		// (set) Token: 0x0600673D RID: 26429 RVA: 0x00021692 File Offset: 0x0001F892
		public float BackgroundFadeOutTime { get; private set; }

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x0600673E RID: 26430 RVA: 0x0002169B File Offset: 0x0001F89B
		// (set) Token: 0x0600673F RID: 26431 RVA: 0x000216A3 File Offset: 0x0001F8A3
		public float BackgroundFadeOutDuration { get; private set; }

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06006740 RID: 26432 RVA: 0x000216AC File Offset: 0x0001F8AC
		// (set) Token: 0x06006741 RID: 26433 RVA: 0x000216B4 File Offset: 0x0001F8B4
		public AnimationCurve BackgroundFadeOutCurve { get; private set; }

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06006742 RID: 26434 RVA: 0x000216BD File Offset: 0x0001F8BD
		// (set) Token: 0x06006743 RID: 26435 RVA: 0x000216C5 File Offset: 0x0001F8C5
		public float RevealRewardsTime { get; private set; }

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06006744 RID: 26436 RVA: 0x000216CE File Offset: 0x0001F8CE
		// (set) Token: 0x06006745 RID: 26437 RVA: 0x000216D6 File Offset: 0x0001F8D6
		public float RevealDelayConsecutive { get; private set; }

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x06006746 RID: 26438 RVA: 0x000216DF File Offset: 0x0001F8DF
		// (set) Token: 0x06006747 RID: 26439 RVA: 0x000216E7 File Offset: 0x0001F8E7
		public float ParticleSpawnDelay { get; private set; }

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06006748 RID: 26440 RVA: 0x000216F0 File Offset: 0x0001F8F0
		// (set) Token: 0x06006749 RID: 26441 RVA: 0x000216F8 File Offset: 0x0001F8F8
		public float GatherDelayConsecutive { get; private set; }

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x0600674A RID: 26442 RVA: 0x00021701 File Offset: 0x0001F901
		// (set) Token: 0x0600674B RID: 26443 RVA: 0x00021709 File Offset: 0x0001F909
		public float GatherRewardsTime { get; private set; }

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x0600674C RID: 26444 RVA: 0x00021712 File Offset: 0x0001F912
		// (set) Token: 0x0600674D RID: 26445 RVA: 0x0002171A File Offset: 0x0001F91A
		public float CoinSpawnDelayConsecutive { get; private set; }

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x0600674E RID: 26446 RVA: 0x00021723 File Offset: 0x0001F923
		// (set) Token: 0x0600674F RID: 26447 RVA: 0x0002172B File Offset: 0x0001F92B
		public Vector2 CoinSpawnRandomRange { get; private set; }

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x06006750 RID: 26448 RVA: 0x00021734 File Offset: 0x0001F934
		// (set) Token: 0x06006751 RID: 26449 RVA: 0x0002173C File Offset: 0x0001F93C
		public int MinCoinSpawnCount { get; private set; }

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x06006752 RID: 26450 RVA: 0x00021745 File Offset: 0x0001F945
		// (set) Token: 0x06006753 RID: 26451 RVA: 0x0002174D File Offset: 0x0001F94D
		public int MaxCoinSpawnCount { get; private set; }

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06006754 RID: 26452 RVA: 0x00021756 File Offset: 0x0001F956
		// (set) Token: 0x06006755 RID: 26453 RVA: 0x0002175E File Offset: 0x0001F95E
		public int RequiredAmountForEachCoin { get; private set; }

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06006756 RID: 26454 RVA: 0x00021767 File Offset: 0x0001F967
		// (set) Token: 0x06006757 RID: 26455 RVA: 0x0002176F File Offset: 0x0001F96F
		public float CongratsTextTime { get; private set; }

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06006758 RID: 26456 RVA: 0x00021778 File Offset: 0x0001F978
		// (set) Token: 0x06006759 RID: 26457 RVA: 0x00021780 File Offset: 0x0001F980
		public float CongratsTextDelayConsecutive { get; private set; }

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x0600675A RID: 26458 RVA: 0x00021789 File Offset: 0x0001F989
		// (set) Token: 0x0600675B RID: 26459 RVA: 0x00021791 File Offset: 0x0001F991
		public AnimationCurve CongratsTextScaleCurve { get; private set; }

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600675C RID: 26460 RVA: 0x0002179A File Offset: 0x0001F99A
		// (set) Token: 0x0600675D RID: 26461 RVA: 0x000217A2 File Offset: 0x0001F9A2
		public float CongratsTextScaleDuration { get; private set; }

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600675E RID: 26462 RVA: 0x000217AB File Offset: 0x0001F9AB
		// (set) Token: 0x0600675F RID: 26463 RVA: 0x000217B3 File Offset: 0x0001F9B3
		public float CoinAmountTextFadeDuration { get; private set; }

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06006760 RID: 26464 RVA: 0x000217BC File Offset: 0x0001F9BC
		// (set) Token: 0x06006761 RID: 26465 RVA: 0x000217C4 File Offset: 0x0001F9C4
		public float CoinAmountTextFadeInTime { get; private set; }

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06006762 RID: 26466 RVA: 0x000217CD File Offset: 0x0001F9CD
		// (set) Token: 0x06006763 RID: 26467 RVA: 0x000217D5 File Offset: 0x0001F9D5
		public float CoinAmountTextFadeOutTime { get; private set; }

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06006764 RID: 26468 RVA: 0x000217DE File Offset: 0x0001F9DE
		// (set) Token: 0x06006765 RID: 26469 RVA: 0x000217E6 File Offset: 0x0001F9E6
		public float CoinAmountTextMoveDuration { get; private set; }

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06006766 RID: 26470 RVA: 0x000217EF File Offset: 0x0001F9EF
		// (set) Token: 0x06006767 RID: 26471 RVA: 0x000217F7 File Offset: 0x0001F9F7
		public Vector3 CoinAmountTextOffset { get; private set; }

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06006768 RID: 26472 RVA: 0x00021800 File Offset: 0x0001FA00
		// (set) Token: 0x06006769 RID: 26473 RVA: 0x00021808 File Offset: 0x0001FA08
		public AnimationCurve CoinAmountTextCurve { get; private set; }

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x0600676A RID: 26474 RVA: 0x00021811 File Offset: 0x0001FA11
		// (set) Token: 0x0600676B RID: 26475 RVA: 0x00021819 File Offset: 0x0001FA19
		public float CoinAmountTextScaleDuration { get; private set; }

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600676C RID: 26476 RVA: 0x00021822 File Offset: 0x0001FA22
		// (set) Token: 0x0600676D RID: 26477 RVA: 0x0002182A File Offset: 0x0001FA2A
		public Vector2Int MinMaxCoinRewardAmount { get; private set; }

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600676E RID: 26478 RVA: 0x00021833 File Offset: 0x0001FA33
		// (set) Token: 0x0600676F RID: 26479 RVA: 0x0002183B File Offset: 0x0001FA3B
		public Vector2Int MinMaxCoinViewAmount { get; private set; }
	}
}
