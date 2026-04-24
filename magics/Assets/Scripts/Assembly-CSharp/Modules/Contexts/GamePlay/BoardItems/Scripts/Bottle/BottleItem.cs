using System;
using System.Collections.Generic;
using BakedFluid;
using DG.Tweening;
using JetBrains.Annotations;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.ItemParts.Scripts.Shadow;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F6 RID: 1014
	public class BottleItem : AItem
	{
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060017FB RID: 6139 RVA: 0x00008576 File Offset: 0x00006776
		// (set) Token: 0x060017FC RID: 6140 RVA: 0x0000857E File Offset: 0x0000677E
		public Lock AnimationLock { get; private set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x00008587 File Offset: 0x00006787
		// (set) Token: 0x060017FE RID: 6142 RVA: 0x0000858F File Offset: 0x0000678F
		public int Height { get; private set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x00008598 File Offset: 0x00006798
		// (set) Token: 0x06001800 RID: 6144 RVA: 0x000085A0 File Offset: 0x000067A0
		public bool IsCompleted { get; private set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x000085A9 File Offset: 0x000067A9
		public ShadowItemPart BottleShadowItemPart
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x000085AC File Offset: 0x000067AC
		public bool IsBottleSelectionRunning
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x000085AF File Offset: 0x000067AF
		// (set) Token: 0x06001804 RID: 6148 RVA: 0x000085B7 File Offset: 0x000067B7
		public bool IsLongBottle { get; private set; }

		// Token: 0x06001805 RID: 6149 RVA: 0x000085C0 File Offset: 0x000067C0
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x000085C2 File Offset: 0x000067C2
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x000085C4 File Offset: 0x000067C4
		public void Prepare(Vector3 viewOffset, int initialSortingOrder, int height, int bottleAndWaterVariant, int frontSortOrder, int backSortOrder, BottleAnimationConfig bottleAnimationConfig, Sorting sorting, bool isCompletable, BottleCollection bottleCollection, bool isLongBottle)
		{
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x000085C6 File Offset: 0x000067C6
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x000085C8 File Offset: 0x000067C8
		public override void Show()
		{
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x000085CA File Offset: 0x000067CA
		public override void SetLocalScale(Vector3 scale)
		{
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x000085CC File Offset: 0x000067CC
		public override void Hide()
		{
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000085CE File Offset: 0x000067CE
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000085D0 File Offset: 0x000067D0
		public void MoveToOrigin(float duration, float delay)
		{
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x000085D2 File Offset: 0x000067D2
		public Sequence PlayLevelEntranceAnimation(float duration)
		{
			return null;
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x000085D5 File Offset: 0x000067D5
		public bool IsIntersect(Vector3 position)
		{
			return false;
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x000085D8 File Offset: 0x000067D8
		public RotationSteps GetRotationStepsToDropTheWater(bool isLeft)
		{
			return null;
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x000085DB File Offset: 0x000067DB
		public int GetWaterCountBelowTheTopWater()
		{
			return 0;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x000085DE File Offset: 0x000067DE
		public void RotateWaters(float rotation)
		{
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x00028984 File Offset: 0x00026B84
		public ColorId GetTopWaterColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x000085E0 File Offset: 0x000067E0
		[CanBeNull]
		public ColorAndColorId GetTopWaterColorAndColorId()
		{
			return null;
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x000085E3 File Offset: 0x000067E3
		public int GetTopWaterHeight()
		{
			return 0;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x000085E6 File Offset: 0x000067E6
		[CanBeNull]
		public WaterItem GetTopWater()
		{
			return null;
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x000085E9 File Offset: 0x000067E9
		public bool TryGetTopNonEmptyCellIndex(out int result)
		{
			result = 0;
			return false;
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x000085F3 File Offset: 0x000067F3
		public WaterItem GetSecondTopWater()
		{
			return null;
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x000085F6 File Offset: 0x000067F6
		public void OnShuffleSelected()
		{
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x000085F8 File Offset: 0x000067F8
		public void OnShuffleDeselected()
		{
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x000085FA File Offset: 0x000067FA
		public void OnRevealSelected()
		{
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x000085FC File Offset: 0x000067FC
		public void OnRevealDeselected()
		{
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x000085FE File Offset: 0x000067FE
		public void PlayBottleSelectedAnimation()
		{
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x00008600 File Offset: 0x00006800
		private void PlayBottleDeSelectedAnimation()
		{
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x00008602 File Offset: 0x00006802
		public void PlayLevelStartAnimationForTopWater()
		{
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x00008604 File Offset: 0x00006804
		public void UpdateBottleWaters()
		{
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x00008606 File Offset: 0x00006806
		public override void OnBottleWatersUpdated(WaterItem topWaterItem)
		{
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x00008608 File Offset: 0x00006808
		public override void OnBottleMove(int pourableHeight, bool isLeft, float moveDuration)
		{
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0000860A File Offset: 0x0000680A
		public void OnSelectAsOrigin(Selection selection)
		{
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0000860C File Offset: 0x0000680C
		public void OnSelectAsTarget(Selection selection)
		{
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0000860E File Offset: 0x0000680E
		public bool IsSelected()
		{
			return false;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00008611 File Offset: 0x00006811
		public void OnBeforeReturnToInitialPosition()
		{
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x00008613 File Offset: 0x00006813
		public override void OnOriginBottleReturnToInitialPosition(Selection selection)
		{
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x00008615 File Offset: 0x00006815
		public void OnPouringCompletedToTargetBottle(Selection selection)
		{
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x00008617 File Offset: 0x00006817
		public void OnDeselectAsOrigin(Selection selection)
		{
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x00008619 File Offset: 0x00006819
		public int GetInitialSortingOrder()
		{
			return 0;
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x0000861C File Offset: 0x0000681C
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x0000861F File Offset: 0x0000681F
		public bool IsSelectableAsOriginExceptAnimation()
		{
			return false;
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x00008622 File Offset: 0x00006822
		public override bool IsSelectableAsTarget(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x00008625 File Offset: 0x00006825
		public bool IsSelectableAsTargetExceptAnimation(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x00008628 File Offset: 0x00006828
		private void Complete()
		{
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0000862A File Offset: 0x0000682A
		public override void OnBottleCompleted()
		{
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0000862C File Offset: 0x0000682C
		public override void OnNeighbourBottleCompleted()
		{
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x0000862E File Offset: 0x0000682E
		private bool ShouldComplete()
		{
			return false;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x00008631 File Offset: 0x00006831
		public void TryComplete()
		{
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x00008633 File Offset: 0x00006833
		public bool CanComplete()
		{
			return false;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00008636 File Offset: 0x00006836
		public bool IsClear()
		{
			return false;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x00008639 File Offset: 0x00006839
		public Tween MoveDown()
		{
			return null;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0000863C File Offset: 0x0000683C
		public void DecreaseWaterHeight(int height)
		{
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x0000863E File Offset: 0x0000683E
		public void SetWaterItem(int index, int height, WaterItem waterItem)
		{
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x00008640 File Offset: 0x00006840
		private int GetFirstEmptyCellIndexFromTheBottom()
		{
			return 0;
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x00008643 File Offset: 0x00006843
		public void AddOutItem(AItem item)
		{
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x00008645 File Offset: 0x00006845
		public void RemoveOutItem(AItem item)
		{
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x00008647 File Offset: 0x00006847
		public void AddBlocker(ABlockerItem item)
		{
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x00008649 File Offset: 0x00006849
		public void RemoveBlocker(ABlockerItem item)
		{
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x0000864B File Offset: 0x0000684B
		public void UpdateWaterOrderComponents()
		{
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x0000864D File Offset: 0x0000684D
		public void UpdateSortOrders()
		{
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0000864F File Offset: 0x0000684F
		public void UpdateFillAmountsWithoutAnimation()
		{
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x00008651 File Offset: 0x00006851
		private void UpdateColorVisibilities()
		{
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x00008653 File Offset: 0x00006853
		private bool TryMergeColors()
		{
			return false;
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x00008656 File Offset: 0x00006856
		private int GetWaterHeightBySameVisibilityAndSameColor(int j, ColorId currentColorId)
		{
			return 0;
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00008659 File Offset: 0x00006859
		public int GetEmptyCellCount()
		{
			return 0;
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0000865C File Offset: 0x0000685C
		private int GetTopFilledCellIndex()
		{
			return 0;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0000865F File Offset: 0x0000685F
		public int GetIndexFromTheBottom(AItem baseItem)
		{
			return 0;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x00008662 File Offset: 0x00006862
		public int GetCellIndexFromTheTop(Cell cell)
		{
			return 0;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x00008665 File Offset: 0x00006865
		public int GetCellIndexFromTheBottom(Cell cell)
		{
			return 0;
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x00008668 File Offset: 0x00006868
		public bool IsEmpty()
		{
			return false;
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x0000866B File Offset: 0x0000686B
		private bool IsFull()
		{
			return false;
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0000866E File Offset: 0x0000686E
		public bool IsAllVisibleSameColorAndNotFull()
		{
			return false;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x00008671 File Offset: 0x00006871
		public bool IsAllVisibleSameColor()
		{
			return false;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00008674 File Offset: 0x00006874
		public bool IsAllWatersSameColor()
		{
			return false;
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x00008677 File Offset: 0x00006877
		private bool IsAllWatersVisible()
		{
			return false;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0000867A File Offset: 0x0000687A
		public int GetFillAmount()
		{
			return 0;
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0000867D File Offset: 0x0000687D
		public Tween Shuffle(List<WaterAndColor> colorOrders)
		{
			return null;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x00008680 File Offset: 0x00006880
		public Tween ShuffleAnimation()
		{
			return null;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00008683 File Offset: 0x00006883
		public Sequence PlayGeneratorFillAnimation(Vector3 toPosition, int previousWaterHeight, int currentWaterHeight, ColorId colorId)
		{
			return null;
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x00008686 File Offset: 0x00006886
		public Sequence PlayGeneratorExplosionAnimation(Vector3 toPosition1, Vector3 toPosition2, int previousWaterHeight, int currentWaterHeight, ColorId colorId)
		{
			return null;
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x00008689 File Offset: 0x00006889
		public Tween Reveal()
		{
			return null;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0000868C File Offset: 0x0000688C
		private ABlockerItem GetHighestPriorityBlocker()
		{
			return null;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x0000868F File Offset: 0x0000688F
		private void RevealBottleCells()
		{
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00008691 File Offset: 0x00006891
		private void ChangeWaterOrders(List<WaterAndColor> colorOrders)
		{
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0002899C File Offset: 0x00026B9C
		private ValueTuple<List<WaterAndColor>, List<WaterAndColor>> GetWaterItemsWithSpecificTopColor(WaterAndColor topWaterAndColor)
		{
			return default(ValueTuple<List<WaterAndColor>, List<WaterAndColor>>);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x000289B4 File Offset: 0x00026BB4
		private ValueTuple<List<WaterAndColor>, List<WaterAndColor>> GetShuffledWaters()
		{
			return default(ValueTuple<List<WaterAndColor>, List<WaterAndColor>>);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x00008693 File Offset: 0x00006893
		public List<WaterAndColor> GetWatersInside()
		{
			return null;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00008696 File Offset: 0x00006896
		private List<WaterAndColor> GetWatersOutside()
		{
			return null;
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x00008699 File Offset: 0x00006899
		private void SetWaters(List<WaterAndColor> watersInside, List<WaterAndColor> watersOutside, bool revealQuestionMarks = false)
		{
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0000869B File Offset: 0x0000689B
		public void UpdateBottleData(List<WaterAndColor> watersInside, List<WaterAndColor> watersOutside, bool tryRevealQuestionMarks = false)
		{
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0000869D File Offset: 0x0000689D
		public bool CanShuffle()
		{
			return false;
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000086A0 File Offset: 0x000068A0
		public bool CanReveal()
		{
			return false;
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x000086A3 File Offset: 0x000068A3
		public bool HasBlocker(ItemType itemType)
		{
			return false;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x000086A6 File Offset: 0x000068A6
		private void SetDefaultWaterViewPosition()
		{
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000086A8 File Offset: 0x000068A8
		public void SetDirectionOfWaters(bool isLeft)
		{
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000086AA File Offset: 0x000068AA
		private void ToggleTopEllipseInBottle()
		{
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000086AC File Offset: 0x000068AC
		public int GetTopWaterHeightIfTheSameColorId(ColorId colorId)
		{
			return 0;
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x000086AF File Offset: 0x000068AF
		public void AddWater(int height, ColorId colorId, bool isVisible)
		{
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x000086B1 File Offset: 0x000068B1
		private void AddWaterAccordingVisibility(int height, ColorId colorId, bool isVisible)
		{
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x000086B3 File Offset: 0x000068B3
		public void RemoveWater(int height)
		{
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x000086B5 File Offset: 0x000068B5
		public Tween DailyPlayWaterFillingAnimation(int previousHeight, int newHeight, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x000086B8 File Offset: 0x000068B8
		public Tween PlayRegularWaterFillingAnimation(int previousHeight, int newHeight, ColorId colorId, bool withParticle, bool isForGenerator = false)
		{
			return null;
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000086BB File Offset: 0x000068BB
		public void BottleRevealAnimation(float delay)
		{
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000086BD File Offset: 0x000068BD
		public void StopAndClearParticles()
		{
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x000086BF File Offset: 0x000068BF
		public Transform GetWaterLineTransformRight()
		{
			return null;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x000086C2 File Offset: 0x000068C2
		public Transform GetWaterLineTransformLeft()
		{
			return null;
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x000086C5 File Offset: 0x000068C5
		public WaterLineStartView GetRightWaterLineStartView()
		{
			return null;
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x000086C8 File Offset: 0x000068C8
		public WaterLineStartView GetLeftWaterLineStartView()
		{
			return null;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000086CB File Offset: 0x000068CB
		public BottleOutlines GetBottleOutline()
		{
			return null;
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x000086CE File Offset: 0x000068CE
		public void DailyPlay(ColorAndColorId color, WaterItem waterItem, int waterHeightToMove)
		{
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x000086D0 File Offset: 0x000068D0
		public void HideBottle()
		{
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x000086D2 File Offset: 0x000068D2
		public void MagicBottleRevealAnimation()
		{
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x000086D4 File Offset: 0x000068D4
		public void DailyBottleStretchOut()
		{
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x000086D6 File Offset: 0x000068D6
		public void DailyBottleStretchIn()
		{
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x000289CC File Offset: 0x00026BCC
		public Vector3 GetBlobUpPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000086D8 File Offset: 0x000068D8
		[CanBeNull]
		public Cell GetCell(int index)
		{
			return null;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000086DB File Offset: 0x000068DB
		public List<Cell> GetCells()
		{
			return null;
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x000086DE File Offset: 0x000068DE
		public int GetQuestionMarkCount()
		{
			return 0;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x000086E1 File Offset: 0x000068E1
		public void ToggleInvisibleWaters()
		{
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000086E3 File Offset: 0x000068E3
		public List<ABlockerItem> GetBlockers()
		{
			return null;
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000086E6 File Offset: 0x000068E6
		public List<AItem> GetOutItems()
		{
			return null;
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000086E9 File Offset: 0x000068E9
		public override void SetPivotPosition(Vector3 localPosition)
		{
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x000086EB File Offset: 0x000068EB
		public override void SetLocalPositionToOrigin()
		{
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000086ED File Offset: 0x000068ED
		private void ResetPositionAfterMegaShuffle()
		{
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000086EF File Offset: 0x000068EF
		public void UpdateBounds()
		{
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x000086F1 File Offset: 0x000068F1
		public void SetLeftBottle(BottleItem bottleItem)
		{
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000086F3 File Offset: 0x000068F3
		public void SetRightBottle(BottleItem bottleItem)
		{
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000086F5 File Offset: 0x000068F5
		public bool HasLeftBottle()
		{
			return false;
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x000289E4 File Offset: 0x00026BE4
		public Bounds GetBounds()
		{
			return default(Bounds);
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x000086F8 File Offset: 0x000068F8
		public void UndoLastWaterFill(int waterHeight)
		{
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x000086FA File Offset: 0x000068FA
		public void OnBeforeUndoLastWaterPour(int waterHeight)
		{
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x000086FC File Offset: 0x000068FC
		public void UndoLastWaterPour(int waterHeight, ColorId topWaterColorId)
		{
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x000086FE File Offset: 0x000068FE
		public bool HasOverlayBlocker()
		{
			return false;
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x000289FC File Offset: 0x00026BFC
		public Vector3 GetBottleReturnOffset()
		{
			return default(Vector3);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x00028A14 File Offset: 0x00026C14
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x00008701 File Offset: 0x00006901
		public Tween BottleScale(Vector3 target, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00008704 File Offset: 0x00006904
		public Tween BottleShakeRotation(float duration, Vector3 target, int vibrato, float randomness)
		{
			return null;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00008707 File Offset: 0x00006907
		public Tween BottleSquash(Vector3 shrinkScale, float shrinkDuration, AnimationCurve shrinkCurve, Vector3 stretchScale, float stretchDuration, AnimationCurve stretchCurve, float returnToNormalScaleDuration, AnimationCurve returnToNormalScaleAnimationCurve, float delayBeforeShrink)
		{
			return null;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0000870A File Offset: 0x0000690A
		public Tween BottleDoLocalMoveY(float target, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0000870D File Offset: 0x0000690D
		public void PlaySnitchHitToBottleFx()
		{
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0000870F File Offset: 0x0000690F
		public void SetBottleRowIndex(int rowIndex)
		{
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x00008711 File Offset: 0x00006911
		public int GetBottleRowIndex()
		{
			return 0;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00008714 File Offset: 0x00006914
		public void AddShadow(ShadowItemPart shadowItem)
		{
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00008716 File Offset: 0x00006916
		public bool TryGetFirstBlockedWaterIndexFromTheBottom(out int index)
		{
			index = 0;
			return false;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00008720 File Offset: 0x00006920
		public void OnBottleSelectionSuccess()
		{
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00008722 File Offset: 0x00006922
		private void CacheBlockedIndexes()
		{
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00008724 File Offset: 0x00006924
		public int GetWaterBottomCellIndex(WaterItem waterItem)
		{
			return 0;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00008727 File Offset: 0x00006927
		public void PlayBottleEmptyAnimation()
		{
		}

		// Token: 0x04000D01 RID: 3329
		private bool _isCompletable;

		// Token: 0x04000D02 RID: 3330
		private BottleView _bottleView;

		// Token: 0x04000D03 RID: 3331
		private BottleItem _leftBottle;

		// Token: 0x04000D04 RID: 3332
		private BottleItem _rightBottle;

		// Token: 0x04000D05 RID: 3333
		private Bounds _bounds;

		// Token: 0x04000D06 RID: 3334
		private List<Cell> _cells;

		// Token: 0x04000D07 RID: 3335
		private List<ABlockerItem> _blockers;

		// Token: 0x04000D08 RID: 3336
		private List<AItem> _overItemsToRecycle;

		// Token: 0x04000D09 RID: 3337
		private List<AItem> _outItems;

		// Token: 0x04000D0A RID: 3338
		public BottleAnimationConfig _bottleAnimationConfig;

		// Token: 0x04000D0B RID: 3339
		private int _variant;

		// Token: 0x04000D0C RID: 3340
		private Lock _involvedSelectionLockAsTarget;

		// Token: 0x04000D0D RID: 3341
		private Lock _involvedSelectionLockAsOrigin;

		// Token: 0x04000D0E RID: 3342
		private int _initialSortingOrder;

		// Token: 0x04000D0F RID: 3343
		private SortingService _sortingService;

		// Token: 0x04000D10 RID: 3344
		private BottleCollection _bottleCollection;

		// Token: 0x04000D11 RID: 3345
		private bool _onBottleSelectionRunning;

		// Token: 0x04000D12 RID: 3346
		private int _bottleRowIndex;

		// Token: 0x04000D13 RID: 3347
		private ShadowItemPart _bottleShadowItemPart;

		// Token: 0x04000D14 RID: 3348
		private int _firstUnblockedCellIndex;
	}
}
