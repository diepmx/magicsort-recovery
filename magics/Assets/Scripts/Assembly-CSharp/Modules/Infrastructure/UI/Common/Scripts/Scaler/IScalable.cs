using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scaler
{
	// Token: 0x02000182 RID: 386
	public interface IScalable
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000988 RID: 2440
		bool IsScalable { get; }

		// Token: 0x06000989 RID: 2441
		void Scale(Vector3 scaleRatio);
	}
}
