using System;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000BE RID: 190
	[Token(Token = "0x20000BE")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class KeyValuePairConverter : JsonConverter
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000465")]
		[Address(RVA = "0x2AAE00", Offset = "0x2AA200", VA = "0x102AAE00")]
		private static ReflectionObject InitializeReflectionObject(Type t)
		{
			return null;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000466")]
		[Address(RVA = "0x2AB000", Offset = "0x2AA400", VA = "0x102AB000", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x6000467")]
		[Address(RVA = "0x2AAD20", Offset = "0x2AA120", VA = "0x102AAD20", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000468")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public KeyValuePairConverter()
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000469")]
		[Address(RVA = "0x2AB230", Offset = "0x2AA630", VA = "0x102AB230")]
		static KeyValuePairConverter()
		{
		}

		// Token: 0x04000296 RID: 662
		[Token(Token = "0x4000296")]
		private static readonly ThreadSafeStore<Type, ReflectionObject> ReflectionObjectPerType;
	}
}
