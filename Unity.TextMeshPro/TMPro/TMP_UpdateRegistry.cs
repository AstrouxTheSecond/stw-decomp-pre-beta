using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200005E")]
	public class TMP_UpdateRegistry
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700013D")]
		public static TMP_UpdateRegistry instance
		{
			[Token(Token = "0x60004E1")]
			[Address(RVA = "0x31D350", Offset = "0x31C750", VA = "0x1031D350")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x31D280", Offset = "0x31C680", VA = "0x1031D280")]
		protected TMP_UpdateRegistry()
		{
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x31D030", Offset = "0x31C430", VA = "0x1031D030")]
		public static void RegisterCanvasElementForLayoutRebuild(ICanvasElement element)
		{
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x000044B8 File Offset: 0x000026B8
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x31CA90", Offset = "0x31BE90", VA = "0x1031CA90")]
		private bool InternalRegisterCanvasElementForLayoutRebuild(ICanvasElement element)
		{
			return default(bool);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x31CF60", Offset = "0x31C360", VA = "0x1031CF60")]
		public static void RegisterCanvasElementForGraphicRebuild(ICanvasElement element)
		{
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000044D0 File Offset: 0x000026D0
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x31C9C0", Offset = "0x31BDC0", VA = "0x1031C9C0")]
		private bool InternalRegisterCanvasElementForGraphicRebuild(ICanvasElement element)
		{
			return default(bool);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x31CCC0", Offset = "0x31C0C0", VA = "0x1031CCC0")]
		private void PerformUpdateForCanvasRendererObjects()
		{
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x31CF10", Offset = "0x31C310", VA = "0x1031CF10")]
		private void PerformUpdateForMeshRendererObjects()
		{
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E9")]
		[Address(RVA = "0x31D100", Offset = "0x31C500", VA = "0x1031D100")]
		public static void UnRegisterCanvasElementForRebuild(ICanvasElement element)
		{
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x31CC10", Offset = "0x31C010", VA = "0x1031CC10")]
		private void InternalUnRegisterCanvasElementForLayoutRebuild(ICanvasElement element)
		{
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x31CB60", Offset = "0x31BF60", VA = "0x1031CB60")]
		private void InternalUnRegisterCanvasElementForGraphicRebuild(ICanvasElement element)
		{
		}

		// Token: 0x0400050D RID: 1293
		[Token(Token = "0x4000478")]
		private static TMP_UpdateRegistry s_Instance;

		// Token: 0x0400050E RID: 1294
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000479")]
		private readonly List<ICanvasElement> m_LayoutRebuildQueue;

		// Token: 0x0400050F RID: 1295
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400047A")]
		private HashSet<int> m_LayoutQueueLookup;

		// Token: 0x04000510 RID: 1296
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400047B")]
		private readonly List<ICanvasElement> m_GraphicRebuildQueue;

		// Token: 0x04000511 RID: 1297
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400047C")]
		private HashSet<int> m_GraphicQueueLookup;
	}
}
