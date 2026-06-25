using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[VisibleToOtherModules]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x51340", Offset = "0x50740")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x51340", Offset = "0x50740")]
	internal sealed class GUIClip
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002534 File Offset: 0x00000734
		[Token(Token = "0x17000027")]
		internal static Rect visibleRect
		{
			[Token(Token = "0x600008C")]
			[Address(RVA = "0xB9D3D0", Offset = "0xB9C7D0", VA = "0x10B9D3D0")]
			[FreeFunction]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600008D")]
		[Address(RVA = "0xB9D2A0", Offset = "0xB9C6A0", VA = "0x10B9D2A0")]
		[VisibleToOtherModules]
		internal static void Internal_Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600008E")]
		[Address(RVA = "0xB9D1E0", Offset = "0xB9C5E0", VA = "0x10B9D1E0")]
		[VisibleToOtherModules]
		internal static void Internal_Pop()
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000254C File Offset: 0x0000074C
		[Token(Token = "0x600008F")]
		[Address(RVA = "0xB9D1A0", Offset = "0xB9C5A0", VA = "0x10B9D1A0")]
		[FreeFunction]
		[VisibleToOtherModules]
		internal static int Internal_GetCount()
		{
			return 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002564 File Offset: 0x00000764
		[Token(Token = "0x6000090")]
		[Address(RVA = "0xB9D160", Offset = "0xB9C560", VA = "0x10B9D160")]
		[VisibleToOtherModules]
		[FreeFunction]
		internal static Matrix4x4 GetMatrix()
		{
			return default(Matrix4x4);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000091")]
		[Address(RVA = "0xB9D370", Offset = "0xB9C770", VA = "0x10B9D370")]
		[VisibleToOtherModules]
		internal static void SetMatrix(Matrix4x4 m)
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000092")]
		[Address(RVA = "0xB9D230", Offset = "0xB9C630", VA = "0x10B9D230")]
		[VisibleToOtherModules]
		internal static void Internal_PushParentClip(Matrix4x4 objectTransform, Rect clipRect)
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000093")]
		[Address(RVA = "0xB9D1C0", Offset = "0xB9C5C0", VA = "0x10B9D1C0")]
		[VisibleToOtherModules]
		internal static void Internal_PopParentClip()
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000094")]
		[Address(RVA = "0xB9D2E0", Offset = "0xB9C6E0", VA = "0x10B9D2E0")]
		internal static void Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000095")]
		[Address(RVA = "0xB9D1E0", Offset = "0xB9C5E0", VA = "0x10B9D1E0")]
		internal static void Pop()
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000096")]
		[Address(RVA = "0xB9D3A0", Offset = "0xB9C7A0", VA = "0x10B9D3A0")]
		private static void get_visibleRect_Injected(out Rect ret)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000097")]
		[Address(RVA = "0xB9D260", Offset = "0xB9C660", VA = "0x10B9D260")]
		private static void Internal_Push_Injected(ref Rect screenRect, ref Vector2 scrollOffset, ref Vector2 renderOffset, bool resetOffset)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000098")]
		[Address(RVA = "0xB9D130", Offset = "0xB9C530", VA = "0x10B9D130")]
		private static void GetMatrix_Injected(out Matrix4x4 ret)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000099")]
		[Address(RVA = "0xB9D340", Offset = "0xB9C740", VA = "0x10B9D340")]
		private static void SetMatrix_Injected(ref Matrix4x4 m)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600009A")]
		[Address(RVA = "0xB9D200", Offset = "0xB9C600", VA = "0x10B9D200")]
		private static void Internal_PushParentClip_Injected(ref Matrix4x4 objectTransform, ref Rect clipRect)
		{
		}

		// Token: 0x0200000A RID: 10
		[Token(Token = "0x200000A")]
		[VisibleToOtherModules]
		internal struct ParentClipScope : IDisposable
		{
			// Token: 0x0600009B RID: 155 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x600009B")]
			[Address(RVA = "0xBB4170", Offset = "0xBB3570", VA = "0x10BB4170")]
			public ParentClipScope(Matrix4x4 objectTransform, Rect clipRect)
			{
			}

			// Token: 0x0600009C RID: 156 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x600009C")]
			[Address(RVA = "0xBB4140", Offset = "0xBB3540", VA = "0x10BB4140", Slot = "4")]
			public void Dispose()
			{
			}

			// Token: 0x04000042 RID: 66
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000042")]
			private bool m_Disposed;
		}
	}
}
