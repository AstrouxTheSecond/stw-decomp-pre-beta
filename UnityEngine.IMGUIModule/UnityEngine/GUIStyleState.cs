using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x25E0", Offset = "0x19E0")]
	[Serializable]
	[StructLayout(0)]
	public sealed class GUIStyleState
	{
		// Token: 0x1700004B RID: 75
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004B")]
		[NativeProperty]
		public Color textColor
		{
			[Token(Token = "0x600012E")]
			[Address(RVA = "0xBA8E60", Offset = "0xBA8260", VA = "0x10BA8E60")]
			set
			{
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000275C File Offset: 0x0000095C
		[Token(Token = "0x600012F")]
		[Address(RVA = "0xBA8DD0", Offset = "0xBA81D0", VA = "0x10BA8DD0")]
		[FreeFunction]
		private static IntPtr Init()
		{
			return 0;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000130")]
		[Address(RVA = "0xBA8C60", Offset = "0xBA8060", VA = "0x10BA8C60")]
		[FreeFunction]
		private void Cleanup()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000131")]
		[Address(RVA = "0xBA8DF0", Offset = "0xBA81F0", VA = "0x10BA8DF0")]
		public GUIStyleState()
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x5F80F0", Offset = "0x5F74F0", VA = "0x105F80F0")]
		private GUIStyleState(GUIStyle sourceStyle, IntPtr source)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000133")]
		[Address(RVA = "0xBA8D80", Offset = "0xBA8180", VA = "0x10BA8D80")]
		internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source)
		{
			return null;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000134")]
		[Address(RVA = "0xBA8C90", Offset = "0xBA8090", VA = "0x10BA8C90", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000135")]
		[Address(RVA = "0xBA8E30", Offset = "0xBA8230", VA = "0x10BA8E30")]
		private void set_textColor_Injected(ref Color value)
		{
		}

		// Token: 0x04000092 RID: 146
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000092")]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000093 RID: 147
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000093")]
		private readonly GUIStyle m_SourceStyle;
	}
}
