using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public abstract class JsonConverter
	{
		// Token: 0x06000029 RID: 41
		[Token(Token = "0x6000029")]
		[Address(Slot = "4")]
		public abstract void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer);

		// Token: 0x0600002A RID: 42
		[Token(Token = "0x600002A")]
		[Address(Slot = "5")]
		public abstract bool CanConvert(Type objectType);

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x17000009")]
		public virtual bool CanWrite
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected JsonConverter()
		{
		}
	}
}
