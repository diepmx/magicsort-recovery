using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.UI.Chest.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000938 RID: 2360
	public class MagicLabStageView : MonoBehaviour
	{
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06004E9B RID: 20123 RVA: 0x00019A18 File Offset: 0x00017C18
		public int StageId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06004E9C RID: 20124 RVA: 0x00019A1B File Offset: 0x00017C1B
		public List<MagicLabTaskView> MagicLabTaskViews
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06004E9D RID: 20125 RVA: 0x00019A1E File Offset: 0x00017C1E
		public ChestView ChestView
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x00019A21 File Offset: 0x00017C21
		public void Initialize(MagicLabController magicLabController, MagicLabStageViewModel magicLabStage, int lastSeenStageId, int reachedMaxStageId, MagicLabCauldronView cauldronView)
		{
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x00019A23 File Offset: 0x00017C23
		public void Dispose()
		{
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x00019A25 File Offset: 0x00017C25
		private void OpenStageUsingLabController()
		{
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x00019A27 File Offset: 0x00017C27
		public void OpenStage()
		{
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x00019A29 File Offset: 0x00017C29
		public void Close()
		{
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x00019A2B File Offset: 0x00017C2B
		[Button]
		public Sequence PlayStageCompleteAnimation(MagicLabViewModel viewModel)
		{
			return null;
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x00019A2E File Offset: 0x00017C2E
		[Button]
		public Sequence ShowTaskPopUpAnimations()
		{
			return null;
		}

		// Token: 0x04002D42 RID: 11586
		[SerializeField]
		private ParticleSystem _chestParticle;

		// Token: 0x04002D43 RID: 11587
		[SerializeField]
		private MagicLabPopUpConfig _animationConfig;

		// Token: 0x04002D44 RID: 11588
		[SerializeField]
		private int _stageId;

		// Token: 0x04002D45 RID: 11589
		[SerializeField]
		private List<MagicLabTaskView> _magicLabTaskViews;

		// Token: 0x04002D46 RID: 11590
		[SerializeField]
		private ChestView _chestView;

		// Token: 0x04002D47 RID: 11591
		[SerializeField]
		private MagicLabStageButton _button;

		// Token: 0x04002D48 RID: 11592
		private MagicLabController _magicLabController;

		// Token: 0x04002D49 RID: 11593
		private int _reachedMaxStageId;

		// Token: 0x04002D4A RID: 11594
		private MagicLabCauldronView _magicLabCauldronView;
	}
}
