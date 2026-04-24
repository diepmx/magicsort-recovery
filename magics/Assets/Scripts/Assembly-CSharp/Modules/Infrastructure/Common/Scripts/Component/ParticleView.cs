using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Component
{
	// Token: 0x020002BD RID: 701
	public class ParticleView : BasicView
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0000503E File Offset: 0x0000323E
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x00005046 File Offset: 0x00003246
		public override int Id { get; set; }

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0000504F File Offset: 0x0000324F
		public override void Initialize()
		{
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00005051 File Offset: 0x00003251
		public void PlayAndAutoRecycle()
		{
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00005053 File Offset: 0x00003253
		public void Awake()
		{
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00005055 File Offset: 0x00003255
		public void OnDestroy()
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00005057 File Offset: 0x00003257
		public override void Recycle()
		{
		}

		// Token: 0x040005F3 RID: 1523
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x040005F4 RID: 1524
		[SerializeField]
		private float _autoRecycleAfterSeconds;

		// Token: 0x040005F5 RID: 1525
		private Tween _autoRecycleTween;
	}
}
