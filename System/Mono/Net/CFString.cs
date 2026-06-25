using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000043 RID: 67
	[Token(Token = "0x2000043")]
	internal class CFString : CFObject
	{
		// Token: 0x060000DD RID: 221 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x5D2650", Offset = "0x5D1A50", VA = "0x105D2650")]
		public CFString(IntPtr handle, bool own)
		{
		}

		// Token: 0x060000DE RID: 222
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x5D5BC0", Offset = "0x5D4FC0", VA = "0x105D5BC0")]
		private static extern IntPtr CFStringCreateWithCharacters(IntPtr alloc, IntPtr chars, IntPtr length);

		// Token: 0x060000DF RID: 223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0x5D5D50", Offset = "0x5D5150", VA = "0x105D5D50")]
		public static CFString Create(string value)
		{
			return null;
		}

		// Token: 0x060000E0 RID: 224
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x5D5CF0", Offset = "0x5D50F0", VA = "0x105D5CF0")]
		private static extern IntPtr CFStringGetLength(IntPtr handle);

		// Token: 0x060000E1 RID: 225
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x5D5C20", Offset = "0x5D5020", VA = "0x105D5C20")]
		private static extern IntPtr CFStringGetCharactersPtr(IntPtr handle);

		// Token: 0x060000E2 RID: 226
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x5D5C80", Offset = "0x5D5080", VA = "0x105D5C80")]
		private static extern IntPtr CFStringGetCharacters(IntPtr handle, CFRange range, IntPtr buffer);

		// Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x5D59A0", Offset = "0x5D4DA0", VA = "0x105D59A0")]
		public static string AsString(IntPtr handle)
		{
			return null;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x5D5E50", Offset = "0x5D5250", VA = "0x105D5E50", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000072")]
		private string str;
	}
}
