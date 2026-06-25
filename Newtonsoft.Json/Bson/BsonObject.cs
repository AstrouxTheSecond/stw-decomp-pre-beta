using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000D5 RID: 213
	[Token(Token = "0x20000D5")]
	internal class BsonObject : BsonToken
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x2985C0", Offset = "0x2979C0", VA = "0x102985C0")]
		public void Add(string name, BsonToken token)
		{
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x000037B0 File Offset: 0x000019B0
		[Token(Token = "0x1700012F")]
		public override BsonType Type
		{
			[Token(Token = "0x60004E7")]
			[Address(RVA = "0x298660", Offset = "0x297A60", VA = "0x10298660", Slot = "4")]
			get
			{
				return (BsonType)0;
			}
		}

		// Token: 0x040002A6 RID: 678
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002A6")]
		private readonly List<BsonProperty> _children;
	}
}
