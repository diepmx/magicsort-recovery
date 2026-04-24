using System;
using TMPro;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class TMPShineAnimation : MonoBehaviour
{
	// Token: 0x06000034 RID: 52 RVA: 0x000021A9 File Offset: 0x000003A9
	private void OnEnable()
	{
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000021AB File Offset: 0x000003AB
	private void OnDisable()
	{
	}

	// Token: 0x06000036 RID: 54 RVA: 0x000021AD File Offset: 0x000003AD
	private void OnDidApplyAnimationProperties()
	{
	}

	// Token: 0x06000037 RID: 55 RVA: 0x000021AF File Offset: 0x000003AF
	private void ApplyAll()
	{
	}

	// Token: 0x04000039 RID: 57
	[Header("Text")]
	[SerializeField]
	private TextMeshPro _text;

	// Token: 0x0400003A RID: 58
	[Header("Shine Parameters")]
	[ColorUsage(true, true)]
	public Color ShineColor;

	// Token: 0x0400003B RID: 59
	[Range(0f, 5f)]
	public float ShineSpeed;

	// Token: 0x0400003C RID: 60
	[Range(0f, 1f)]
	public float ShineWidth;

	// Token: 0x0400003D RID: 61
	[Range(0f, 5f)]
	public float ShineGlow;

	// Token: 0x0400003E RID: 62
	[Range(0f, 5f)]
	public float ShineSpread;

	// Token: 0x0400003F RID: 63
	[Range(0f, 1f)]
	public float ShineEdgePadding;

	// Token: 0x04000040 RID: 64
	[Range(0f, 1f)]
	public float ShinePosition;

	// Token: 0x04000041 RID: 65
	private static readonly int ID_ShineColor;

	// Token: 0x04000042 RID: 66
	private static readonly int ID_ShineSpeed;

	// Token: 0x04000043 RID: 67
	private static readonly int ID_ShineWidth;

	// Token: 0x04000044 RID: 68
	private static readonly int ID_ShineGlow;

	// Token: 0x04000045 RID: 69
	private static readonly int ID_ShineSpread;

	// Token: 0x04000046 RID: 70
	private static readonly int ID_ShinePosition;

	// Token: 0x04000047 RID: 71
	private static readonly int ID_MinX;

	// Token: 0x04000048 RID: 72
	private static readonly int ID_MaxX;

	// Token: 0x04000049 RID: 73
	private static readonly int ID_EdgePad;

	// Token: 0x0400004A RID: 74
	private Renderer _renderer;

	// Token: 0x0400004B RID: 75
	private Material _materialOriginal;

	// Token: 0x0400004C RID: 76
	private Material _materialInstance;
}
