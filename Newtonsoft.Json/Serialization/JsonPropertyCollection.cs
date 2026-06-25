using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A3 RID: 163
	[Token(Token = "0x20000A3")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x45D70", Offset = "0x45170")]
	[Attribute(Name = "NullableAttribute", RVA = "0x45D70", Offset = "0x45170")]
	public class JsonPropertyCollection : KeyedCollection<string, JsonProperty>
	{
		// Token: 0x06000394 RID: 916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x442A70", Offset = "0x441E70", VA = "0x10442A70")]
		public JsonPropertyCollection(Type type)
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x2C20A0", Offset = "0x2C14A0", VA = "0x102C20A0", Slot = "38")]
		protected override string GetKeyForItem(JsonProperty item)
		{
			return null;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x4425D0", Offset = "0x4419D0", VA = "0x104425D0")]
		public void AddProperty(JsonProperty property)
		{
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x442840", Offset = "0x441C40", VA = "0x10442840")]
		public JsonProperty GetClosestMatchProperty(string propertyName)
		{
			return null;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x4429D0", Offset = "0x441DD0", VA = "0x104429D0")]
		private bool TryGetProperty(string key, [Attribute(Name = "NullableAttribute", RVA = "0x20A30", Offset = "0x1FE30")] [Attribute(Name = "NotNullWhenAttribute", RVA = "0x20A30", Offset = "0x1FE30")] out JsonProperty item)
		{
			return default(bool);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x442870", Offset = "0x441C70", VA = "0x10442870")]
		public JsonProperty GetProperty(string propertyName, StringComparison comparisonType)
		{
			return null;
		}

		// Token: 0x04000251 RID: 593
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000251")]
		private readonly Type _type;

		// Token: 0x04000252 RID: 594
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000252")]
		private readonly List<JsonProperty> _list;
	}
}
