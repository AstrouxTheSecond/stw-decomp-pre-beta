using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A8 RID: 168
	[Token(Token = "0x20000A8")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class JsonSerializerProxy : JsonSerializer
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060003CB RID: 971 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060003CC RID: 972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000002")]
		public override event EventHandler<ErrorEventArgs> Error
		{
			[Token(Token = "0x60003CB")]
			[Address(RVA = "0x449EE0", Offset = "0x4492E0", VA = "0x10449EE0", Slot = "4")]
			add
			{
			}
			[Token(Token = "0x60003CC")]
			[Address(RVA = "0x44A030", Offset = "0x449430", VA = "0x1044A030", Slot = "5")]
			remove
			{
			}
		}

		// Token: 0x170000C6 RID: 198
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C6")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override IReferenceResolver ReferenceResolver
		{
			[Token(Token = "0x60003CD")]
			[Address(RVA = "0x44A280", Offset = "0x449680", VA = "0x1044A280", Slot = "6")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C7")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override ITraceWriter TraceWriter
		{
			[Token(Token = "0x60003CE")]
			[Address(RVA = "0x44A000", Offset = "0x449400", VA = "0x1044A000", Slot = "8")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0x44A2E0", Offset = "0x4496E0", VA = "0x1044A2E0", Slot = "9")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x170000C8 RID: 200
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C8")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public override IEqualityComparer EqualityComparer
		{
			[Token(Token = "0x60003D0")]
			[Address(RVA = "0x44A130", Offset = "0x449530", VA = "0x1044A130", Slot = "10")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C9")]
		public override JsonConverterCollection Converters
		{
			[Token(Token = "0x60003D1")]
			[Address(RVA = "0x449F70", Offset = "0x449370", VA = "0x10449F70", Slot = "22")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CA RID: 202
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CA")]
		public override DefaultValueHandling DefaultValueHandling
		{
			[Token(Token = "0x60003D2")]
			[Address(RVA = "0x44A100", Offset = "0x449500", VA = "0x1044A100", Slot = "18")]
			set
			{
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CB")]
		public override IContractResolver ContractResolver
		{
			[Token(Token = "0x60003D3")]
			[Address(RVA = "0x449F40", Offset = "0x449340", VA = "0x10449F40", Slot = "23")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003D4")]
			[Address(RVA = "0x44A0D0", Offset = "0x4494D0", VA = "0x1044A0D0", Slot = "24")]
			set
			{
			}
		}

		// Token: 0x170000CC RID: 204
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CC")]
		public override MissingMemberHandling MissingMemberHandling
		{
			[Token(Token = "0x60003D5")]
			[Address(RVA = "0x44A190", Offset = "0x449590", VA = "0x1044A190", Slot = "15")]
			set
			{
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x000033A8 File Offset: 0x000015A8
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CD")]
		public override NullValueHandling NullValueHandling
		{
			[Token(Token = "0x60003D6")]
			[Address(RVA = "0x449FD0", Offset = "0x4493D0", VA = "0x10449FD0", Slot = "16")]
			get
			{
				return NullValueHandling.Include;
			}
			[Token(Token = "0x60003D7")]
			[Address(RVA = "0x44A1C0", Offset = "0x4495C0", VA = "0x1044A1C0", Slot = "17")]
			set
			{
			}
		}

		// Token: 0x170000CE RID: 206
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CE")]
		public override ObjectCreationHandling ObjectCreationHandling
		{
			[Token(Token = "0x60003D8")]
			[Address(RVA = "0x44A1F0", Offset = "0x4495F0", VA = "0x1044A1F0", Slot = "19")]
			set
			{
			}
		}

		// Token: 0x170000CF RID: 207
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CF")]
		public override ReferenceLoopHandling ReferenceLoopHandling
		{
			[Token(Token = "0x60003D9")]
			[Address(RVA = "0x44A250", Offset = "0x449650", VA = "0x1044A250", Slot = "14")]
			set
			{
			}
		}

		// Token: 0x170000D0 RID: 208
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D0")]
		public override PreserveReferencesHandling PreserveReferencesHandling
		{
			[Token(Token = "0x60003DA")]
			[Address(RVA = "0x44A220", Offset = "0x449620", VA = "0x1044A220", Slot = "13")]
			set
			{
			}
		}

		// Token: 0x170000D1 RID: 209
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D1")]
		public override TypeNameHandling TypeNameHandling
		{
			[Token(Token = "0x60003DB")]
			[Address(RVA = "0x44A340", Offset = "0x449740", VA = "0x1044A340", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x170000D2 RID: 210
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D2")]
		public override MetadataPropertyHandling MetadataPropertyHandling
		{
			[Token(Token = "0x60003DC")]
			[Address(RVA = "0x44A160", Offset = "0x449560", VA = "0x1044A160", Slot = "21")]
			set
			{
			}
		}

		// Token: 0x170000D3 RID: 211
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D3")]
		public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			[Token(Token = "0x60003DD")]
			[Address(RVA = "0x44A310", Offset = "0x449710", VA = "0x1044A310", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x170000D4 RID: 212
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D4")]
		public override ConstructorHandling ConstructorHandling
		{
			[Token(Token = "0x60003DE")]
			[Address(RVA = "0x44A060", Offset = "0x449460", VA = "0x1044A060", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x170000D5 RID: 213
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D5")]
		public override ISerializationBinder SerializationBinder
		{
			[Token(Token = "0x60003DF")]
			[Address(RVA = "0x44A2B0", Offset = "0x4496B0", VA = "0x1044A2B0", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000033C0 File Offset: 0x000015C0
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D6")]
		public override StreamingContext Context
		{
			[Token(Token = "0x60003E0")]
			[Address(RVA = "0x449F10", Offset = "0x449310", VA = "0x10449F10", Slot = "25")]
			get
			{
				return default(StreamingContext);
			}
			[Token(Token = "0x60003E1")]
			[Address(RVA = "0x44A090", Offset = "0x449490", VA = "0x1044A090", Slot = "26")]
			set
			{
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x170000D7")]
		public override Formatting Formatting
		{
			[Token(Token = "0x60003E2")]
			[Address(RVA = "0x449FA0", Offset = "0x4493A0", VA = "0x10449FA0", Slot = "27")]
			get
			{
				return Formatting.None;
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x449E10", Offset = "0x449210", VA = "0x10449E10")]
		internal JsonSerializerInternalBase GetInternalSerializer()
		{
			return null;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x449E80", Offset = "0x449280", VA = "0x10449E80")]
		public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
		{
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x449E30", Offset = "0x449230", VA = "0x10449E30", Slot = "28")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		internal override void SerializeInternal([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonWriter jsonWriter, object value, Type rootType)
		{
		}

		// Token: 0x0400025B RID: 603
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400025B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private readonly JsonSerializerInternalReader _serializerReader;

		// Token: 0x0400025C RID: 604
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400025C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private readonly JsonSerializerInternalWriter _serializerWriter;

		// Token: 0x0400025D RID: 605
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x400025D")]
		internal readonly JsonSerializer _serializer;
	}
}
