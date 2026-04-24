using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Contexts.Home.ChampionsLeague.UI;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

// Token: 0x02000009 RID: 9
public class ChampionsLeagueLobbyButton : MonoBehaviour, ISecondUpdate
{
	// Token: 0x06000010 RID: 16 RVA: 0x0000211A File Offset: 0x0000031A
	private void Awake()
	{
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0000211C File Offset: 0x0000031C
	private void OnDestroy()
	{
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000211E File Offset: 0x0000031E
	private void OnChampionsLeagueEventStateChanged()
	{
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002120 File Offset: 0x00000320
	private void OnEnable()
	{
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002122 File Offset: 0x00000322
	public void SecondUpdate()
	{
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002124 File Offset: 0x00000324
	private void UpdateState()
	{
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002126 File Offset: 0x00000326
	private void UpdateCupViews(int elo)
	{
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002128 File Offset: 0x00000328
	private void OnButtonClick()
	{
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000212A File Offset: 0x0000032A
	public Tween PlayCollectibleAnimation()
	{
		return null;
	}

	// Token: 0x04000010 RID: 16
	[SerializeField]
	private Button _button;

	// Token: 0x04000011 RID: 17
	[SerializeField]
	private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

	// Token: 0x04000012 RID: 18
	[SerializeField]
	private GameObject _root;

	// Token: 0x04000013 RID: 19
	[SerializeField]
	private Timer _championsLeagueTimer;

	// Token: 0x04000014 RID: 20
	[SerializeField]
	private List<ChampionsLeagueLobbyCupView> _cupViews;

	// Token: 0x04000015 RID: 21
	[SerializeField]
	private GameObject _preJoinScoreParent;

	// Token: 0x04000016 RID: 22
	[SerializeField]
	private TextMeshPro _preJoinScoreText;

	// Token: 0x04000017 RID: 23
	[SerializeField]
	private GameObject _leagueScoreParent;

	// Token: 0x04000018 RID: 24
	[SerializeField]
	private TextMeshPro _leagueScoreText;

	// Token: 0x04000019 RID: 25
	[SerializeField]
	private LobbyIconVariantController _variantController;

	// Token: 0x0400001A RID: 26
	private ChampionsLeagueService _championsLeagueService;

	// Token: 0x0400001B RID: 27
	private CustomUpdater _customUpdater;

	// Token: 0x0400001C RID: 28
	private bool _secondsUpdaterEnabled;
}
