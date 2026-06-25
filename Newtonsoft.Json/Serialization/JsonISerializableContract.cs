using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	public class JsonISerializableContract : JsonContainerContract
	{
		// Token: 0x1700009C RID: 156
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3F550", Offset = "0x3E950")]
		public ObjectConstructor<object> ISerializableCreator
		{
			[Token(Token = "0x6000343")]
			[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x3F420", Offset = "0x3E820")]
			set
			{
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x441F40", Offset = "0x441340", VA = "0x10441F40")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public JsonISerializableContract(Type underlyingType)
		{
		}

		// Token: 0x04000222 RID: 546
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000222")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x3E0F0", Offset = "0x3D4F0")]
		private ObjectConstructor<object> <ISerializableCreator>k__BackingField;
	}
}
