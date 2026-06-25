using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.UI.Collections;

namespace UnityEngine.UI
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000013")]
	public class GraphicRegistry
	{
		// Token: 0x06000126 RID: 294 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x7FE0F0", Offset = "0x7FD4F0", VA = "0x107FE0F0")]
		protected GraphicRegistry()
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003E")]
		public static GraphicRegistry instance
		{
			[Token(Token = "0x60000FA")]
			[Address(RVA = "0x7FE1D0", Offset = "0x7FD5D0", VA = "0x107FE1D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x7FDE00", Offset = "0x7FD200", VA = "0x107FDE00")]
		public static void RegisterGraphicForCanvas(Canvas c, Graphic graphic)
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x7FDF60", Offset = "0x7FD360", VA = "0x107FDF60")]
		public static void UnregisterGraphicForCanvas(Canvas c, Graphic graphic)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x7FDD50", Offset = "0x7FD150", VA = "0x107FDD50")]
		public static IList<Graphic> GetGraphicsForCanvas(Canvas canvas)
		{
			return null;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x7FE0A0", Offset = "0x7FD4A0", VA = "0x107FE0A0")]
		static GraphicRegistry()
		{
		}

		// Token: 0x0400008A RID: 138
		[Token(Token = "0x4000069")]
		private static GraphicRegistry s_Instance;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006A")]
		private readonly Dictionary<Canvas, IndexedSet<Graphic>> m_Graphics;

		// Token: 0x0400008C RID: 140
		[Token(Token = "0x400006B")]
		private static readonly List<Graphic> s_EmptyList;
	}
}
