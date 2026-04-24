using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000478 RID: 1144
	public class DuckView : AItemView
	{
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x0000A849 File Offset: 0x00008A49
		public DuckAnimationConfig Config
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x0000A84C File Offset: 0x00008A4C
		public override void Initialize()
		{
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x0000A84E File Offset: 0x00008A4E
		public override void Spawn()
		{
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x0000A850 File Offset: 0x00008A50
		public void Prepare(Sorting sorting, DuckType duckType)
		{
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x0000A852 File Offset: 0x00008A52
		public override void Recycle()
		{
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x0000A854 File Offset: 0x00008A54
		public override void Show()
		{
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x0000A856 File Offset: 0x00008A56
		public override void Hide()
		{
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x0000A858 File Offset: 0x00008A58
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x0000A85A File Offset: 0x00008A5A
		private void SetVfxSorting(Sorting sorting)
		{
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x0000A85C File Offset: 0x00008A5C
		private void ResetVfxSortingGroup()
		{
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x0000A85E File Offset: 0x00008A5E
		private void SetParticleColor(DuckHouseColorData colorData)
		{
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x0000A860 File Offset: 0x00008A60
		public float GetUnlockAnimationDuration()
		{
			return 0f;
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x0000A867 File Offset: 0x00008A67
		public Sequence PlayUnlockAnimation(Vector3 targetPosition, Vector3 keyPosition, float lockPositionY, Vector3 bottleRootPosition, Sorting hideSorting, float revealDelay = 0f)
		{
			return null;
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x0000A86A File Offset: 0x00008A6A
		private Tween ScaleAnim()
		{
			return null;
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0000A86D File Offset: 0x00008A6D
		private Tween MovePrepareAnim(Vector3 bottleRootPosition)
		{
			return null;
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x0000A870 File Offset: 0x00008A70
		private Tween SqueezePrepareAnim()
		{
			return null;
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x0000A873 File Offset: 0x00008A73
		private Tween SlowDownAnim()
		{
			return null;
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x0000A876 File Offset: 0x00008A76
		private Tween StretchBackAnim()
		{
			return null;
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x0000A879 File Offset: 0x00008A79
		private Tween RotationAnim()
		{
			return null;
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x0000A87C File Offset: 0x00008A7C
		private Tween HideAnim()
		{
			return null;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x0000A87F File Offset: 0x00008A7F
		public void PlayCompletedBySnitch()
		{
		}

		// Token: 0x040010C4 RID: 4292
		[SerializeField]
		private DuckAnimationConfig _config;

		// Token: 0x040010C5 RID: 4293
		[SerializeField]
		private DuckHouseColorConfig _coverConfig;

		// Token: 0x040010C6 RID: 4294
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x040010C7 RID: 4295
		[SerializeField]
		private SpriteRenderer _glowSpriteRenderer;

		// Token: 0x040010C8 RID: 4296
		[SerializeField]
		private ParticleSystem _trailParticle;

		// Token: 0x040010C9 RID: 4297
		[SerializeField]
		private ParticleSystem _hitParticle;

		// Token: 0x040010CA RID: 4298
		[SerializeField]
		private ParticleSystem[] _trailParticles;

		// Token: 0x040010CB RID: 4299
		[SerializeField]
		private ParticleSystem[] _glowParticles;

		// Token: 0x040010CC RID: 4300
		[SerializeField]
		private SortingGroup _sortingGroup;
	}
}
