using System;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using TMPro;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class JourneyProgressIndicatorController : MonoBehaviour
{
	// Token: 0x06000030 RID: 48 RVA: 0x0000219A File Offset: 0x0000039A
	public void DisableView()
	{
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0000219C File Offset: 0x0000039C
	public void UpdateView(float positionY, int level)
	{
	}

	// Token: 0x06000032 RID: 50 RVA: 0x0000219E File Offset: 0x0000039E
	[Button]
	public Tween EnableViewAnimated()
	{
		return null;
	}

	// Token: 0x04000032 RID: 50
	[SerializeField]
	private TextMeshPro _levelValueText;

	// Token: 0x04000033 RID: 51
	[SerializeField]
	private float _positionOffset;

	// Token: 0x04000034 RID: 52
	[SerializeField]
	private SpriteRenderer _spriteRenderer;

	// Token: 0x04000035 RID: 53
	[Header("Animation")]
	[SerializeField]
	private float _xOffset;

	// Token: 0x04000036 RID: 54
	[SerializeField]
	private FloatOptions _moveOptions;

	// Token: 0x04000037 RID: 55
	[SerializeField]
	private FloatOptions _fadeOptions;

	// Token: 0x04000038 RID: 56
	[SerializeField]
	private PunchOptions _scalePunchOptions;
}
