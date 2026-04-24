using System;
using TMPro;
using UnityEngine;

// Token: 0x02000013 RID: 19
public class DropdownSample : MonoBehaviour
{
	// Token: 0x06000044 RID: 68 RVA: 0x000021E1 File Offset: 0x000003E1
	public void OnButtonClick()
	{
	}

	// Token: 0x04000056 RID: 86
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000057 RID: 87
	[SerializeField]
	private TMP_Dropdown dropdownWithoutPlaceholder;

	// Token: 0x04000058 RID: 88
	[SerializeField]
	private TMP_Dropdown dropdownWithPlaceholder;
}
