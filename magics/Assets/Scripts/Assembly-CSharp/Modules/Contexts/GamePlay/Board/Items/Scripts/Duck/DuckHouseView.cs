using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000474 RID: 1140
	public class DuckHouseView : AItemView
	{
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x0000A7B9 File Offset: 0x000089B9
		public DuckHouseAnimationConfig Config
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x0000A7BC File Offset: 0x000089BC
		public override void Initialize()
		{
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x0000A7BE File Offset: 0x000089BE
		public override void Spawn()
		{
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x0000A7C0 File Offset: 0x000089C0
		public void Prepare(Sorting sorting, int bottlesCount, DuckType duckType, int duckItemsCount)
		{
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x0000A7C2 File Offset: 0x000089C2
		public void SetRemainingDuckCount(int remainingDuckCount)
		{
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x0000A7C4 File Offset: 0x000089C4
		public void IncreaseRevealingDuckCount()
		{
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x0000A7C6 File Offset: 0x000089C6
		public void DecreaseRevealingDuckCount()
		{
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x0000A7C8 File Offset: 0x000089C8
		private void SetDuckType(DuckType duckType)
		{
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x0000A7CA File Offset: 0x000089CA
		private void SetParticle(DuckType duckType, int bottlesCount)
		{
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x0000A7CC File Offset: 0x000089CC
		public Sequence PlayCoverAnim()
		{
			return null;
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x0000A7CF File Offset: 0x000089CF
		public Sequence PlayCompleteAnimation(List<BottleItem> bottleItems, bool immediate = false)
		{
			return null;
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x0000A7D2 File Offset: 0x000089D2
		public override void Recycle()
		{
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x00028ECC File Offset: 0x000270CC
		public Vector3 GetKeyTargetPositionForDuckItem()
		{
			return default(Vector3);
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x0000A7D4 File Offset: 0x000089D4
		public override void Show()
		{
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x0000A7D6 File Offset: 0x000089D6
		public override void Hide()
		{
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x0000A7D8 File Offset: 0x000089D8
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x00028EE4 File Offset: 0x000270E4
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x0000A7DA File Offset: 0x000089DA
		private void ScaleAnim(DuckHouseConfigForSize configForSize)
		{
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x0000A7DC File Offset: 0x000089DC
		private void TryPlayCoverOpenAnim()
		{
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x0000A7DE File Offset: 0x000089DE
		private void TryPlayCloseCoverAnim()
		{
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x0000A7E0 File Offset: 0x000089E0
		private void OpenCoveredItem()
		{
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x0000A7E2 File Offset: 0x000089E2
		private void TryCloseCoveredItem()
		{
		}

		// Token: 0x04001099 RID: 4249
		[SerializeField]
		private DuckHouseColorConfig _coverConfig;

		// Token: 0x0400109A RID: 4250
		[SerializeField]
		private DuckHouseAnimationConfig _config;

		// Token: 0x0400109B RID: 4251
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x0400109C RID: 4252
		[SerializeField]
		private Transform _root;

		// Token: 0x0400109D RID: 4253
		[SerializeField]
		private Transform _keyTargetPosition;

		// Token: 0x0400109E RID: 4254
		[SerializeField]
		private Transform _bottomPivot;

		// Token: 0x0400109F RID: 4255
		[SerializeField]
		private List<DuckHouseSizeContainer> _containers;

		// Token: 0x040010A0 RID: 4256
		[SerializeField]
		private Transform _snitchPivot;

		// Token: 0x040010A1 RID: 4257
		[SerializeField]
		private GameObject _remainingDuckHolderTransform;

		// Token: 0x040010A2 RID: 4258
		[SerializeField]
		private TextMeshPro _remainingDuckTextMeshPro;

		// Token: 0x040010A3 RID: 4259
		[SerializeField]
		private GameObject _coverHolder;

		// Token: 0x040010A4 RID: 4260
		[SerializeField]
		private SpriteRenderer _coverCenter;

		// Token: 0x040010A5 RID: 4261
		[SerializeField]
		private SpriteRenderer[] _coverSides;

		// Token: 0x040010A6 RID: 4262
		[SerializeField]
		private SpriteRenderer _coveredItemSprite;

		// Token: 0x040010A7 RID: 4263
		[SerializeField]
		private Animation _coverAnimation;

		// Token: 0x040010A8 RID: 4264
		[SerializeField]
		private Animation _animation;

		// Token: 0x040010A9 RID: 4265
		[SerializeField]
		private DuckHouseCompleteView _completeView;

		// Token: 0x040010AA RID: 4266
		[SerializeField]
		private Animation _coveredItemShakeAnim;

		// Token: 0x040010AB RID: 4267
		[SerializeField]
		private DuckHouseBrokeParticle[] _brokeParticles;

		// Token: 0x040010AC RID: 4268
		private bool _coverOpen;

		// Token: 0x040010AD RID: 4269
		private int _revealingDuckCount;

		// Token: 0x040010AE RID: 4270
		private bool _duckHouseCompleting;

		// Token: 0x040010AF RID: 4271
		private ParticleSystem _brokeParticle;

		// Token: 0x040010B0 RID: 4272
		private WoodboxKeyType _woodboxKeyType;
	}
}
