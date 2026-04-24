using System;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scaler;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x0200015D RID: 349
	public abstract class UIRoot : MonoBehaviour, IUIRoot
	{
		// Token: 0x06000852 RID: 2130
		public abstract void Initialize();

		// Token: 0x06000853 RID: 2131
		public abstract void Dispose();

		// Token: 0x06000854 RID: 2132
		[Button]
		public abstract void Awake();

		// Token: 0x06000855 RID: 2133 RVA: 0x00003E5F File Offset: 0x0000205F
		[Button]
		protected void CacheUIElements()
		{
		}

		// Token: 0x06000856 RID: 2134
		public abstract void Show();

		// Token: 0x06000857 RID: 2135
		public abstract void Hide();

		// Token: 0x06000858 RID: 2136 RVA: 0x00003E61 File Offset: 0x00002061
		public void SetInnerAndOuterOrtho(float ortho)
		{
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00027DE4 File Offset: 0x00025FE4
		public Vector2 GetInnerByReferenceScaleRatio()
		{
			return default(Vector2);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00003E63 File Offset: 0x00002063
		protected void ScaleUIElements()
		{
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00003E65 File Offset: 0x00002065
		protected void ChangeOrthoForSmallScreens()
		{
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00003E67 File Offset: 0x00002067
		private void SetOrthoAndScaleOuter(float newOrtho)
		{
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00027DFC File Offset: 0x00025FFC
		public Vector2 GetOuterInnerScaleRatio()
		{
			return default(Vector2);
		}

		// Token: 0x04000471 RID: 1137
		[SerializeField]
		protected Camera _camera;

		// Token: 0x04000472 RID: 1138
		[SerializeField]
		protected WorldViewUI _referenceWorldViewUI;

		// Token: 0x04000473 RID: 1139
		protected WorldViewUI _innerWorldViewUI;

		// Token: 0x04000474 RID: 1140
		protected WorldViewUI _outerBackgroundWorldViewUI;

		// Token: 0x04000475 RID: 1141
		protected IScalable[] _scalables;
	}
}
