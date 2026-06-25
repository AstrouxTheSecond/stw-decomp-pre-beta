using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000D6 RID: 214
	[Token(Token = "0x20000D6")]
	internal class BsonArray : BsonToken
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x298340", Offset = "0x297740", VA = "0x10298340")]
		public void Add(BsonToken token)
		{
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000037C8 File Offset: 0x000019C8
		[Token(Token = "0x17000130")]
		public override BsonType Type
		{
			[Token(Token = "0x60004E9")]
			[Address(RVA = "0x2983A0", Offset = "0x2977A0", VA = "0x102983A0", Slot = "4")]
			get
			{
				return (BsonType)0;
			}
		}

		// Token: 0x040002A7 RID: 679
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002A7")]
		private readonly List<BsonToken> _children;
	}
}
