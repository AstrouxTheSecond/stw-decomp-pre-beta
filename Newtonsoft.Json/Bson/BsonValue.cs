using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000D7 RID: 215
	[Token(Token = "0x20000D7")]
	internal class BsonValue : BsonToken
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x298740", Offset = "0x297B40", VA = "0x10298740")]
		public BsonValue(object value, BsonType type)
		{
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x17000131")]
		public override BsonType Type
		{
			[Token(Token = "0x60004EB")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0", Slot = "4")]
			get
			{
				return (BsonType)0;
			}
		}

		// Token: 0x040002A8 RID: 680
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002A8")]
		private readonly object _value;

		// Token: 0x040002A9 RID: 681
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002A9")]
		private readonly BsonType _type;
	}
}
