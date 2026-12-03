using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MoreMountains.CorgiEngine
{
	/// <summary>
	/// A simple static class that keeps track of layer names, holds ready to use layermasks for most common layers and layermasks combinations
	/// Of course if you happen to change the layer order or numbers, you'll want to udpate this class.
	/// </summary>
	public static partial class LayerManager
	{
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int PlatformsLayer = 8;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int OneWayPlatformsLayer = 11;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int ProjectilesLayer = 12;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int PlayerLayer = 9;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int EnemiesLayer = 13;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int MovingPlatformsLayer = 18;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int PushablesLayer = 27;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int MovingObjectsLayer = 17;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int MovingOneWayPlatformsLayer = 20;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int StairsLayer = 28;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		private static int MidHeightOneWayPlatformsLayer = 26;

		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int PlatformsLayerMask = 1 << PlatformsLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int OneWayPlatformsLayerMask = 1 << OneWayPlatformsLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int ProjectilesLayerMask = 1 << ProjectilesLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int PlayerLayerMask = 1 << PlayerLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int EnemiesLayerMask = 1 << EnemiesLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int MovingPlatformsLayerMask = 1 << MovingPlatformsLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int PushablesLayerMask = 1 << PushablesLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int MovingObjectsLayerMask = 1 << MovingObjectsLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int MovingOneWayPlatformsMask = 1 << MovingOneWayPlatformsLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int StairsLayerMask = 1 << StairsLayer;
		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int MidHeightOneWayPlatformsLayerMask = 1 << MidHeightOneWayPlatformsLayer;

		[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
		public static int ObstaclesLayerMask = LayerManager.PlatformsLayerMask | LayerManager.MovingPlatformsLayerMask | LayerManager.OneWayPlatformsLayerMask;
	}
}