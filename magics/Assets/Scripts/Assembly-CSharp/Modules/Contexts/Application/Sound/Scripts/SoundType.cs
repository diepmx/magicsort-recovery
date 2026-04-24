using System;

namespace Modules.Contexts.Application.Sound.Scripts
{
	// Token: 0x02000B63 RID: 2915
	public enum SoundType
	{
		// Token: 0x040039DC RID: 14812
		None,
		// Token: 0x040039DD RID: 14813
		BoilingLoop,
		// Token: 0x040039DE RID: 14814
		BottleCork,
		// Token: 0x040039DF RID: 14815
		Button,
		// Token: 0x040039E0 RID: 14816
		Button2,
		// Token: 0x040039E1 RID: 14817
		ButtonSoftEnding,
		// Token: 0x040039E2 RID: 14818
		ClayBreakV2,
		// Token: 0x040039E3 RID: 14819
		CoinsAppear,
		// Token: 0x040039E4 RID: 14820
		CoinsLoop,
		// Token: 0x040039E5 RID: 14821
		Curtain,
		// Token: 0x040039E6 RID: 14822
		EnteringLevel,
		// Token: 0x040039E7 RID: 14823
		Fireworks,
		// Token: 0x040039E8 RID: 14824
		GreenCheck,
		// Token: 0x040039E9 RID: 14825
		HeartPopUp,
		// Token: 0x040039EA RID: 14826
		LogoPopUp,
		// Token: 0x040039EB RID: 14827
		MagicStreakFail,
		// Token: 0x040039EC RID: 14828
		MagicStreakKnock,
		// Token: 0x040039ED RID: 14829
		MagicStreakUp,
		// Token: 0x040039EE RID: 14830
		MainScreenLevelChange,
		// Token: 0x040039EF RID: 14831
		Smoke,
		// Token: 0x040039F0 RID: 14832
		StoneBreak,
		// Token: 0x040039F1 RID: 14833
		WinScreen,
		// Token: 0x040039F2 RID: 14834
		CoinCounts,
		// Token: 0x040039F3 RID: 14835
		LevelLose,
		// Token: 0x040039F4 RID: 14836
		BottleUp,
		// Token: 0x040039F5 RID: 14837
		BottleDown,
		// Token: 0x040039F6 RID: 14838
		MainSceneBottomButtons,
		// Token: 0x040039F7 RID: 14839
		BottlesFilled,
		// Token: 0x040039F8 RID: 14840
		StreakLose5,
		// Token: 0x040039F9 RID: 14841
		StreakLose4,
		// Token: 0x040039FA RID: 14842
		StreakLose3,
		// Token: 0x040039FB RID: 14843
		StreakLose2,
		// Token: 0x040039FC RID: 14844
		PourShort1,
		// Token: 0x040039FD RID: 14845
		PourShort2,
		// Token: 0x040039FE RID: 14846
		PourShort3,
		// Token: 0x040039FF RID: 14847
		PourShort4,
		// Token: 0x04003A00 RID: 14848
		PourShort5,
		// Token: 0x04003A01 RID: 14849
		PourMid1,
		// Token: 0x04003A02 RID: 14850
		PourMid2,
		// Token: 0x04003A03 RID: 14851
		PourMid3,
		// Token: 0x04003A04 RID: 14852
		PourMid4,
		// Token: 0x04003A05 RID: 14853
		PourMid5,
		// Token: 0x04003A06 RID: 14854
		PourLong1,
		// Token: 0x04003A07 RID: 14855
		PourLong2,
		// Token: 0x04003A08 RID: 14856
		PourLong3,
		// Token: 0x04003A09 RID: 14857
		PourLong4,
		// Token: 0x04003A0A RID: 14858
		PourLong5,
		// Token: 0x04003A0B RID: 14859
		TickTock,
		// Token: 0x04003A0C RID: 14860
		PourLong6,
		// Token: 0x04003A0D RID: 14861
		PourLong7,
		// Token: 0x04003A0E RID: 14862
		PourLong8,
		// Token: 0x04003A0F RID: 14863
		PourShort6,
		// Token: 0x04003A10 RID: 14864
		PourShort7,
		// Token: 0x04003A11 RID: 14865
		PourShort8,
		// Token: 0x04003A12 RID: 14866
		PourMid6,
		// Token: 0x04003A13 RID: 14867
		PourMid7,
		// Token: 0x04003A14 RID: 14868
		PourMid8,
		// Token: 0x04003A15 RID: 14869
		DailyBlobSelect,
		// Token: 0x04003A16 RID: 14870
		DailyBlobIn1,
		// Token: 0x04003A17 RID: 14871
		DailyBlobIn2,
		// Token: 0x04003A18 RID: 14872
		ChampionsLeagueIntro,
		// Token: 0x04003A19 RID: 14873
		ChampionsLeagueRankUp,
		// Token: 0x04003A1A RID: 14874
		ChampionsLeaguePreJoin,
		// Token: 0x04003A1B RID: 14875
		PopupAppear,
		// Token: 0x04003A1C RID: 14876
		GeneratorFill1,
		// Token: 0x04003A1D RID: 14877
		GeneratorFill2,
		// Token: 0x04003A1E RID: 14878
		GeneratorFill3,
		// Token: 0x04003A1F RID: 14879
		GeneratorExplosion,
		// Token: 0x04003A20 RID: 14880
		Ice1,
		// Token: 0x04003A21 RID: 14881
		Ice2,
		// Token: 0x04003A22 RID: 14882
		Ice3,
		// Token: 0x04003A23 RID: 14883
		Ice4,
		// Token: 0x04003A24 RID: 14884
		WoodBoxUnlock,
		// Token: 0x04003A25 RID: 14885
		KeySpawn,
		// Token: 0x04003A26 RID: 14886
		WoodBoxUnlock2,
		// Token: 0x04003A27 RID: 14887
		WoodBoxBreak,
		// Token: 0x04003A28 RID: 14888
		GameplayMusic,
		// Token: 0x04003A29 RID: 14889
		HomeMusic,
		// Token: 0x04003A2A RID: 14890
		CarpetRoll,
		// Token: 0x04003A2B RID: 14891
		CarpetEnd,
		// Token: 0x04003A2C RID: 14892
		TapToClaim,
		// Token: 0x04003A2D RID: 14893
		JourneyEpisodeUnlock,
		// Token: 0x04003A2E RID: 14894
		JetpackRise,
		// Token: 0x04003A2F RID: 14895
		SkyJumpNextStep,
		// Token: 0x04003A30 RID: 14896
		SkyJumpFall,
		// Token: 0x04003A31 RID: 14897
		MagicStreakMultiplier,
		// Token: 0x04003A32 RID: 14898
		MagicStreakRewardUnlocked,
		// Token: 0x04003A33 RID: 14899
		MagicStreakProgressShort,
		// Token: 0x04003A34 RID: 14900
		LevelChange,
		// Token: 0x04003A35 RID: 14901
		MagicLabStageComplete,
		// Token: 0x04003A36 RID: 14902
		JourneySwitch,
		// Token: 0x04003A37 RID: 14903
		MagicStreakNoMultiplier,
		// Token: 0x04003A38 RID: 14904
		CollectionCardPackOpen,
		// Token: 0x04003A39 RID: 14905
		CollectionCardMove,
		// Token: 0x04003A3A RID: 14906
		CollectionCardDiseppear,
		// Token: 0x04003A3B RID: 14907
		MagicPassVaultOpen,
		// Token: 0x04003A3C RID: 14908
		MagicPassVaultSit,
		// Token: 0x04003A3D RID: 14909
		MagicPassVaultCoinEnd,
		// Token: 0x04003A3E RID: 14910
		MagicPassRewardClaim,
		// Token: 0x04003A3F RID: 14911
		WheelOfFortuneWheelCanBeSpin,
		// Token: 0x04003A40 RID: 14912
		WheelOfFortuneReward,
		// Token: 0x04003A41 RID: 14913
		WheelOfFortuneWheelSpin,
		// Token: 0x04003A42 RID: 14914
		WheelOfFortuneStageUnlocked,
		// Token: 0x04003A43 RID: 14915
		WheelOfFortuneLight,
		// Token: 0x04003A44 RID: 14916
		WheelOfFortuneUnitSpin,
		// Token: 0x04003A45 RID: 14917
		WheelOfFortuneSpinButtonRevealed,
		// Token: 0x04003A46 RID: 14918
		MiniGameTridentHit,
		// Token: 0x04003A47 RID: 14919
		MiniGameParticleMove,
		// Token: 0x04003A48 RID: 14920
		MiniGameBubble,
		// Token: 0x04003A49 RID: 14921
		MiniGameRevealAll,
		// Token: 0x04003A4A RID: 14922
		MiniGameItemMove
	}
}
