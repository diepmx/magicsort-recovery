using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F8 RID: 1016
	public static class BottlePositionAdjuster
	{
		// Token: 0x0600189B RID: 6299 RVA: 0x0000873B File Offset: 0x0000693B
		public static void AdjustBoard(BottleCollection bottleCollection, BottleCollectionCameraConfig bottleCollectionCameraConfig, bool setOnlyData, bool useDefaultCalculation, bool isDaily, int distanceBetweenTwoRowAsUnit)
		{
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x0000873D File Offset: 0x0000693D
		private static void AdjustBoardForRegularBoard(BottleCollection bottleCollection, BottleCollectionCameraConfig bottleCollectionCameraConfig, bool setOnlyData, bool useDefaultCalculation)
		{
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0000873F File Offset: 0x0000693F
		private static void AdjustBoardWithLongBottles(BottleCollection bottleCollection, BottleCollectionCameraConfig bottleCollectionCameraConfig, bool setOnlyData, bool useDefaultCalculation, int distanceBetweenRowsAsUnit)
		{
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00008741 File Offset: 0x00006941
		public static void AdjustBoardWithExtraBottle(BottleCollection bottleCollection, BottleCollectionCameraConfig bottleCollectionCameraConfig, int insertionPosX, int insertionPosY, int distanceBetweenRowsAsUnit)
		{
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00008743 File Offset: 0x00006943
		private static float FindYPosForExtraBottle(BottleCollection bottleCollection, int insertionPosX, int insertionPosY)
		{
			return 0f;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x0000874A File Offset: 0x0000694A
		private static bool RowHasLongBottle(List<BottleItem> row)
		{
			return false;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00028A2C File Offset: 0x00026C2C
		public static Vector3 GetBoardOutPosition(BottleCollection bottleCollection, float screenWidth)
		{
			return default(Vector3);
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0000874D File Offset: 0x0000694D
		private static float GetDistanceBetweenBottles(int bottleCount, float bottleWidth, float distanceBetweenBottlesFor6, float distanceBetweenBottles, bool useDefaultCalculation)
		{
			return 0f;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00008754 File Offset: 0x00006954
		public static float GetDistanceBetweenBottles()
		{
			return 0f;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00028A44 File Offset: 0x00026C44
		public static Vector3 GetBottlePosition(int bottleCount, int x, float yPos, BottleCollectionCameraConfig bottleCollectionCameraConfig, bool useDefaultCalculation)
		{
			return default(Vector3);
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0000875B File Offset: 0x0000695B
		private static float GetXPosition(int bottleCount, bool useDefaultCalculation, float bottleWidth, float distanceBetweenBottlesFor6, float distanceBetweenBottles)
		{
			return 0f;
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x00028A5C File Offset: 0x00026C5C
		public static Vector3 GetBoardPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00008762 File Offset: 0x00006962
		public static int GetIntersectedLongBottleCountWithRow(List<List<BottleItem>> board, int rowIndex, int distanceBetweenRowsAsUnit)
		{
			return 0;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00008765 File Offset: 0x00006965
		private static List<BottleItem> FindLongBottlesIntersectedWithRow(List<List<BottleItem>> board, int rowIndex, int distanceBetweenRowsAsUnit)
		{
			return null;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00008768 File Offset: 0x00006968
		private static bool IsBottleReachToDistance(int cellCount, int distance, int distanceBetweenRowsAsUnit)
		{
			return false;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00028A74 File Offset: 0x00026C74
		public static Vector3 GetBottlePositionWithLongBottles(int bottleCount, int x, int y, float yPos, BottleCollectionCameraConfig bottleCollectionCameraConfig, BottleCollection bottleCollection, bool useDefaultCalculation, int distanceBetweenRowsAsUnit)
		{
			return default(Vector3);
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x0000876B File Offset: 0x0000696B
		public static bool HasLongBottleBelowBetween(List<List<BottleItem>> board, BottleItem previousBottleItem, BottleItem bottleItem, int rowIndex, int distanceBetweenRowsAsUnit)
		{
			return false;
		}
	}
}
