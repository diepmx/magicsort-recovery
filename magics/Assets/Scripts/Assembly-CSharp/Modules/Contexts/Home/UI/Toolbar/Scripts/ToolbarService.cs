using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Input;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Toolbar.Scripts
{
	// Token: 0x020006E9 RID: 1769
	public class ToolbarService : MonoBehaviour
	{
		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x0600377B RID: 14203 RVA: 0x00012732 File Offset: 0x00010932
		// (set) Token: 0x0600377C RID: 14204 RVA: 0x0001273A File Offset: 0x0001093A
		public bool IsToolBarOpen { get; private set; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x0600377D RID: 14205 RVA: 0x00012743 File Offset: 0x00010943
		// (set) Token: 0x0600377E RID: 14206 RVA: 0x0001274B File Offset: 0x0001094B
		public object Requester { get; private set; }

		// Token: 0x0600377F RID: 14207 RVA: 0x00012754 File Offset: 0x00010954
		private void Awake()
		{
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x00012756 File Offset: 0x00010956
		private void OnUIElementTouchDown()
		{
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x00012758 File Offset: 0x00010958
		private void LateUpdate()
		{
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x0001275A File Offset: 0x0001095A
		private void CheckForInput()
		{
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x0001275C File Offset: 0x0001095C
		public void SetToolbarModel(ToolbarModel toolbarModel)
		{
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x0001275E File Offset: 0x0001095E
		private void ShowToolbar()
		{
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x00012760 File Offset: 0x00010960
		private void ConstructToolbarBody()
		{
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x00012762 File Offset: 0x00010962
		private void ConstructPlainTextToolbarBody()
		{
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x00012764 File Offset: 0x00010964
		private void ConstructJetpackToolbarBody()
		{
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x00012766 File Offset: 0x00010966
		private void ConstructDailyToolbarBody()
		{
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x00012768 File Offset: 0x00010968
		private void ConstructSkyJumpToolbarBody()
		{
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x0001276A File Offset: 0x0001096A
		private void ConstructTowerToolbarBody()
		{
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x0001276C File Offset: 0x0001096C
		private void ConstructMagicPassToolbarBody()
		{
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x0001276E File Offset: 0x0001096E
		private void ConstructTeamQuestToolbarBody()
		{
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x00012770 File Offset: 0x00010970
		private void SetArrowPositionAndRotation()
		{
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x00012772 File Offset: 0x00010972
		private void ParentToolbar()
		{
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x00012774 File Offset: 0x00010974
		private void ToolbarOpenAnimation()
		{
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x00012776 File Offset: 0x00010976
		private void SetModelScales(List<CurrencyView> currencyViews)
		{
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x00012778 File Offset: 0x00010978
		private void SetRewardModelPositions(int rewardCount)
		{
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x0001277A File Offset: 0x0001097A
		private void GetCurrencyModelViews(RewardModel rewardModel)
		{
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x0001277C File Offset: 0x0001097C
		private void SetBodySizeForRewards(int contentCount)
		{
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x0001277E File Offset: 0x0001097E
		private void SetBodySize(Vector2 size)
		{
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x00012780 File Offset: 0x00010980
		private void CloseToolBar()
		{
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x00012782 File Offset: 0x00010982
		private void OffsetRewards(Vector3 offset)
		{
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x00012784 File Offset: 0x00010984
		private void ReturnViews()
		{
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x00012786 File Offset: 0x00010986
		private void DisablePlusSigns()
		{
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x00012788 File Offset: 0x00010988
		private void GetRowCounts(int contentCount, out int topRowCount, out int bottomRowCount)
		{
			topRowCount = 0;
			bottomRowCount = 0;
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x00012798 File Offset: 0x00010998
		private void SetToolbarText(string text)
		{
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x0001279A File Offset: 0x0001099A
		private void SetTextModel(ToolbarTextModel textModel)
		{
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x0001279C File Offset: 0x0001099C
		private float GetXOffsetForScreenCenter(Vector2 requestedPosition)
		{
			return 0f;
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x000127A3 File Offset: 0x000109A3
		private void OnDestroy()
		{
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x000127A5 File Offset: 0x000109A5
		private RewardModel GetRandomRewardModel()
		{
			return null;
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x000127A8 File Offset: 0x000109A8
		private List<RewardModel> GetRandomRewards()
		{
			return null;
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x000127AB File Offset: 0x000109AB
		public void SetToolbarAssetForColor()
		{
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000127C7 File Offset: 0x000109C7
		[CompilerGenerated]
		private void SetRewardModelPositions_PositionRow(int rowCount, float rowY, ref object A_3)
		{
		}

		// Token: 0x04001F4C RID: 8012
		[SerializeField]
		private GameObject _toolbarObject;

		// Token: 0x04001F4D RID: 8013
		[SerializeField]
		private ToolbarConfig _toolbarConfig;

		// Token: 0x04001F4E RID: 8014
		[SerializeField]
		private SpriteRenderer _bodySprite;

		// Token: 0x04001F4F RID: 8015
		[SerializeField]
		private SpriteRenderer _arrowSprite;

		// Token: 0x04001F50 RID: 8016
		[SerializeField]
		private List<SpriteRenderer> _plusSigns;

		// Token: 0x04001F51 RID: 8017
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04001F52 RID: 8018
		[SerializeField]
		private List<CurrencyView> _currentCurrencyViews;

		// Token: 0x04001F53 RID: 8019
		[SerializeField]
		private TextMeshPro _toolbarText;

		// Token: 0x04001F56 RID: 8022
		private bool _isToolbarRequested;

		// Token: 0x04001F57 RID: 8023
		private bool _tryCloseToolBar;

		// Token: 0x04001F58 RID: 8024
		private InputService _inputService;

		// Token: 0x04001F59 RID: 8025
		private GameObject _toolbarPivotParent;

		// Token: 0x04001F5A RID: 8026
		private Tween _toolbarOpeningTween;

		// Token: 0x04001F5B RID: 8027
		private ToolbarModel _currentToolbarModel;
	}
}
