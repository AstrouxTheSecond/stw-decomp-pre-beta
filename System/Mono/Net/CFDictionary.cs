using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x2000044")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class CFDictionary : CFObject
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x5D28C0", Offset = "0x5D1CC0", VA = "0x105D28C0")]
		static CFDictionary()
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x5D2650", Offset = "0x5D1A50", VA = "0x105D2650")]
		public CFDictionary(IntPtr handle, bool own)
		{
		}

		// Token: 0x060000E7 RID: 231
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x5D27C0", Offset = "0x5D1BC0", VA = "0x105D27C0")]
		private static extern IntPtr CFDictionaryGetValue(IntPtr handle, IntPtr key);

		// Token: 0x060000E8 RID: 232 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x5D2820", Offset = "0x5D1C20", VA = "0x105D2820")]
		public IntPtr GetValue(IntPtr key)
		{
			return 0;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x1700000F")]
		public IntPtr Item
		{
			[Token(Token = "0x60000E9")]
			[Address(RVA = "0x5D2820", Offset = "0x5D1C20", VA = "0x105D2820")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000073 RID: 115
		[Token(Token = "0x4000073")]
		private static readonly IntPtr KeyCallbacks;

		// Token: 0x04000074 RID: 116
		[Token(Token = "0x4000074")]
		private static readonly IntPtr ValueCallbacks;
	}
}
