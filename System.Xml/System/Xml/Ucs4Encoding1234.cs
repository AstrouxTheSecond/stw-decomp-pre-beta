using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E9 RID: 233
	[Token(Token = "0x20000E9")]
	internal class Ucs4Encoding1234 : Ucs4Encoding
	{
		// Token: 0x06000BBC RID: 3004 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0x37CF00", Offset = "0x37C300", VA = "0x1037CF00")]
		public Ucs4Encoding1234()
		{
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700031D")]
		public override string EncodingName
		{
			[Token(Token = "0x6000BBD")]
			[Address(RVA = "0x37CF80", Offset = "0x37C380", VA = "0x1037CF80", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0x37CE90", Offset = "0x37C290", VA = "0x1037CE90", Slot = "6")]
		public override byte[] GetPreamble()
		{
			return null;
		}
	}
}
