using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000DC RID: 220
	[Token(Token = "0x20000DC")]
	[Obsolete]
	public class BsonWriter : JsonWriter
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x2989C0", Offset = "0x297DC0", VA = "0x102989C0")]
		private void AddValue(object value, BsonType type)
		{
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x298770", Offset = "0x297B70", VA = "0x10298770")]
		internal void AddToken(BsonToken token)
		{
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x298A20", Offset = "0x297E20", VA = "0x10298A20")]
		public void WriteObjectId(byte[] value)
		{
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F7")]
		[Address(RVA = "0x298B20", Offset = "0x297F20", VA = "0x10298B20")]
		public void WriteRegex(string pattern, string options)
		{
		}

		// Token: 0x040002C4 RID: 708
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002C4")]
		private BsonToken _root;

		// Token: 0x040002C5 RID: 709
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40002C5")]
		private BsonToken _parent;

		// Token: 0x040002C6 RID: 710
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002C6")]
		private string _propertyName;
	}
}
