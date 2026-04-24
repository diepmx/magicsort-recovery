using System;
using EasyButtons;
using Modules.Contexts.Home.Journey.Scripts.UI;
using UnityEngine;

// Token: 0x0200000C RID: 12
public class AnimationPlayer : SimpleAnimation
{
	// Token: 0x06000029 RID: 41 RVA: 0x00002180 File Offset: 0x00000380
	[Button]
	public override void PlayAnimation()
	{
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002182 File Offset: 0x00000382
	private void PlayInternal(bool isReversed)
	{
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002184 File Offset: 0x00000384
	public void Reset()
	{
	}

	// Token: 0x04000029 RID: 41
	[SerializeField]
	private Animation _animation;

	// Token: 0x0400002A RID: 42
	[SerializeField]
	private string _animationName;

	// Token: 0x0400002B RID: 43
	[SerializeField]
	private float _speed;

	// Token: 0x0400002C RID: 44
	[SerializeField]
	private bool _pingPong;

	// Token: 0x0400002D RID: 45
	private bool _isReversed;
}
