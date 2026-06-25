using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Unity.Profiling;

namespace TMPro
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200005D")]
	public class TMP_UpdateManager
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700013C")]
		private static TMP_UpdateManager instance
		{
			[Token(Token = "0x60004CF")]
			[Address(RVA = "0x31C7D0", Offset = "0x31BBD0", VA = "0x1031C7D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0x31C690", Offset = "0x31BA90", VA = "0x1031C690")]
		private TMP_UpdateManager()
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x31C2A0", Offset = "0x31B6A0", VA = "0x1031C2A0")]
		internal static void RegisterTextObjectForUpdate(TMP_Text textObject)
		{
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D2")]
		[Address(RVA = "0x31BDE0", Offset = "0x31B1E0", VA = "0x1031BDE0")]
		private void InternalRegisterTextObjectForUpdate(TMP_Text textObject)
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x31C1C0", Offset = "0x31B5C0", VA = "0x1031C1C0")]
		public static void RegisterTextElementForLayoutRebuild(TMP_Text element)
		{
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x31BD50", Offset = "0x31B150", VA = "0x1031BD50")]
		private void InternalRegisterTextElementForLayoutRebuild(TMP_Text element)
		{
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x31C0E0", Offset = "0x31B4E0", VA = "0x1031C0E0")]
		public static void RegisterTextElementForGraphicRebuild(TMP_Text element)
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D6")]
		[Address(RVA = "0x31BCC0", Offset = "0x31B0C0", VA = "0x1031BCC0")]
		private void InternalRegisterTextElementForGraphicRebuild(TMP_Text element)
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x31C000", Offset = "0x31B400", VA = "0x1031C000")]
		public static void RegisterTextElementForCullingUpdate(TMP_Text element)
		{
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x31BC30", Offset = "0x31B030", VA = "0x1031BC30")]
		private void InternalRegisterTextElementForCullingUpdate(TMP_Text element)
		{
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x31BFF0", Offset = "0x31B3F0", VA = "0x1031BFF0")]
		private void OnCameraPreCull()
		{
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0x31B9B0", Offset = "0x31ADB0", VA = "0x1031B9B0")]
		private void DoRebuilds()
		{
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x31C520", Offset = "0x31B920", VA = "0x1031C520")]
		internal static void UnRegisterTextObjectForUpdate(TMP_Text textObject)
		{
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x31C380", Offset = "0x31B780", VA = "0x1031C380")]
		public static void UnRegisterTextElementForRebuild(TMP_Text element)
		{
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0x31BE70", Offset = "0x31B270", VA = "0x1031BE70")]
		private void InternalUnRegisterTextElementForGraphicRebuild(TMP_Text element)
		{
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x31BEF0", Offset = "0x31B2F0", VA = "0x1031BEF0")]
		private void InternalUnRegisterTextElementForLayoutRebuild(TMP_Text element)
		{
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x31BF70", Offset = "0x31B370", VA = "0x1031BF70")]
		private void InternalUnRegisterTextObjectForUpdate(TMP_Text textObject)
		{
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0x31C5E0", Offset = "0x31B9E0", VA = "0x1031C5E0")]
		static TMP_UpdateManager()
		{
		}

		// Token: 0x040004FF RID: 1279
		[Token(Token = "0x400046A")]
		private static TMP_UpdateManager s_Instance;

		// Token: 0x04000500 RID: 1280
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400046B")]
		private readonly HashSet<int> m_LayoutQueueLookup;

		// Token: 0x04000501 RID: 1281
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400046C")]
		private readonly List<TMP_Text> m_LayoutRebuildQueue;

		// Token: 0x04000502 RID: 1282
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400046D")]
		private readonly HashSet<int> m_GraphicQueueLookup;

		// Token: 0x04000503 RID: 1283
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400046E")]
		private readonly List<TMP_Text> m_GraphicRebuildQueue;

		// Token: 0x04000504 RID: 1284
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400046F")]
		private readonly HashSet<int> m_InternalUpdateLookup;

		// Token: 0x04000505 RID: 1285
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000470")]
		private readonly List<TMP_Text> m_InternalUpdateQueue;

		// Token: 0x04000506 RID: 1286
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000471")]
		private readonly HashSet<int> m_CullingUpdateLookup;

		// Token: 0x04000507 RID: 1287
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000472")]
		private readonly List<TMP_Text> m_CullingUpdateQueue;

		// Token: 0x04000508 RID: 1288
		[Token(Token = "0x4000473")]
		private static ProfilerMarker k_RegisterTextObjectForUpdateMarker;

		// Token: 0x04000509 RID: 1289
		[Token(Token = "0x4000474")]
		private static ProfilerMarker k_RegisterTextElementForGraphicRebuildMarker;

		// Token: 0x0400050A RID: 1290
		[Token(Token = "0x4000475")]
		private static ProfilerMarker k_RegisterTextElementForCullingUpdateMarker;

		// Token: 0x0400050B RID: 1291
		[Token(Token = "0x4000476")]
		private static ProfilerMarker k_UnregisterTextObjectForUpdateMarker;

		// Token: 0x0400050C RID: 1292
		[Token(Token = "0x4000477")]
		private static ProfilerMarker k_UnregisterTextElementForGraphicRebuildMarker;
	}
}
