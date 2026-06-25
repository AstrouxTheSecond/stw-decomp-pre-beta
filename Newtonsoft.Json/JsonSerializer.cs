using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000026")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class JsonSerializer
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000001")]
		public virtual event EventHandler<ErrorEventArgs> Error
		{
			[Token(Token = "0x600004A")]
			[Address(RVA = "0x2A4720", Offset = "0x2A3B20", VA = "0x102A4720", Slot = "4")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600004B")]
			[Address(RVA = "0x2A4860", Offset = "0x2A3C60", VA = "0x102A4860", Slot = "5")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public virtual IReferenceResolver ReferenceResolver
		{
			[Token(Token = "0x600004C")]
			[Address(RVA = "0x2A4CA0", Offset = "0x2A40A0", VA = "0x102A4CA0", Slot = "6")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		public virtual ISerializationBinder SerializationBinder
		{
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x2A4D10", Offset = "0x2A4110", VA = "0x102A4D10", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000016")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public virtual ITraceWriter TraceWriter
		{
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "8")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
			[Token(Token = "0x600004F")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50", Slot = "9")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public virtual IEqualityComparer EqualityComparer
		{
			[Token(Token = "0x6000050")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990", Slot = "10")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		public virtual TypeNameHandling TypeNameHandling
		{
			[Token(Token = "0x6000051")]
			[Address(RVA = "0x2A4DE0", Offset = "0x2A41E0", VA = "0x102A4DE0", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000019")]
		public virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			[Token(Token = "0x6000052")]
			[Address(RVA = "0x2A4D80", Offset = "0x2A4180", VA = "0x102A4D80", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public virtual PreserveReferencesHandling PreserveReferencesHandling
		{
			[Token(Token = "0x6000053")]
			[Address(RVA = "0x2A4BE0", Offset = "0x2A3FE0", VA = "0x102A4BE0", Slot = "13")]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001B")]
		public virtual ReferenceLoopHandling ReferenceLoopHandling
		{
			[Token(Token = "0x6000054")]
			[Address(RVA = "0x2A4C40", Offset = "0x2A4040", VA = "0x102A4C40", Slot = "14")]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001C")]
		public virtual MissingMemberHandling MissingMemberHandling
		{
			[Token(Token = "0x6000055")]
			[Address(RVA = "0x2A4AC0", Offset = "0x2A3EC0", VA = "0x102A4AC0", Slot = "15")]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000020E8 File Offset: 0x000002E8
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		public virtual NullValueHandling NullValueHandling
		{
			[Token(Token = "0x6000056")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "16")]
			get
			{
				return NullValueHandling.Include;
			}
			[Token(Token = "0x6000057")]
			[Address(RVA = "0x2A4B20", Offset = "0x2A3F20", VA = "0x102A4B20", Slot = "17")]
			set
			{
			}
		}

		// Token: 0x1700001E RID: 30
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public virtual DefaultValueHandling DefaultValueHandling
		{
			[Token(Token = "0x6000058")]
			[Address(RVA = "0x2A4A00", Offset = "0x2A3E00", VA = "0x102A4A00", Slot = "18")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public virtual ObjectCreationHandling ObjectCreationHandling
		{
			[Token(Token = "0x6000059")]
			[Address(RVA = "0x2A4B80", Offset = "0x2A3F80", VA = "0x102A4B80", Slot = "19")]
			set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public virtual ConstructorHandling ConstructorHandling
		{
			[Token(Token = "0x600005A")]
			[Address(RVA = "0x2A48E0", Offset = "0x2A3CE0", VA = "0x102A48E0", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000021")]
		public virtual MetadataPropertyHandling MetadataPropertyHandling
		{
			[Token(Token = "0x600005B")]
			[Address(RVA = "0x2A4A60", Offset = "0x2A3E60", VA = "0x102A4A60", Slot = "21")]
			set
			{
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000022")]
		public virtual JsonConverterCollection Converters
		{
			[Token(Token = "0x600005C")]
			[Address(RVA = "0x2A47B0", Offset = "0x2A3BB0", VA = "0x102A47B0", Slot = "22")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000023")]
		public virtual IContractResolver ContractResolver
		{
			[Token(Token = "0x600005D")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980", Slot = "23")]
			get
			{
				return null;
			}
			[Token(Token = "0x600005E")]
			[Address(RVA = "0x2A4960", Offset = "0x2A3D60", VA = "0x102A4960", Slot = "24")]
			set
			{
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002100 File Offset: 0x00000300
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000024")]
		public virtual StreamingContext Context
		{
			[Token(Token = "0x600005F")]
			[Address(RVA = "0x2A47A0", Offset = "0x2A3BA0", VA = "0x102A47A0", Slot = "25")]
			get
			{
				return default(StreamingContext);
			}
			[Token(Token = "0x6000060")]
			[Address(RVA = "0x2A4940", Offset = "0x2A3D40", VA = "0x102A4940", Slot = "26")]
			set
			{
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x17000025")]
		public virtual Formatting Formatting
		{
			[Token(Token = "0x6000061")]
			[Address(RVA = "0x2A4830", Offset = "0x2A3C30", VA = "0x102A4830", Slot = "27")]
			get
			{
				return Formatting.None;
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x2A45D0", Offset = "0x2A39D0", VA = "0x102A45D0")]
		public JsonSerializer()
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x2A3CC0", Offset = "0x2A30C0", VA = "0x102A3CC0")]
		public static JsonSerializer Create()
		{
			return null;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x2A3E30", Offset = "0x2A3230", VA = "0x102A3E30")]
		public static JsonSerializer Create([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonSerializerSettings settings)
		{
			return null;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x2A3A70", Offset = "0x2A2E70", VA = "0x102A3A70")]
		public static JsonSerializer CreateDefault()
		{
			return null;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x2A3C90", Offset = "0x2A3090", VA = "0x102A3C90")]
		public static JsonSerializer CreateDefault([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonSerializerSettings settings)
		{
			return null;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x2A3330", Offset = "0x2A2730", VA = "0x102A3330")]
		private static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x2A45A0", Offset = "0x2A39A0", VA = "0x102A45A0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public void Serialize([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonWriter jsonWriter, object value, Type objectType)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x2A4570", Offset = "0x2A3970", VA = "0x102A4570")]
		public void Serialize(JsonWriter jsonWriter, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x2A4120", Offset = "0x2A3520", VA = "0x102A4120", Slot = "28")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		internal virtual void SerializeInternal([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonWriter jsonWriter, object value, Type objectType)
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x2A4080", Offset = "0x2A3480", VA = "0x102A4080")]
		internal IReferenceResolver GetReferenceResolver()
		{
			return null;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x2A4060", Offset = "0x2A3460", VA = "0x102A4060")]
		internal JsonConverter GetMatchingConverter(Type type)
		{
			return null;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x2A3FC0", Offset = "0x2A33C0", VA = "0x102A3FC0")]
		internal static JsonConverter GetMatchingConverter([Attribute(Name = "NullableAttribute", RVA = "0x17450", Offset = "0x16850")] IList<JsonConverter> converters, Type objectType)
		{
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x2A40D0", Offset = "0x2A34D0", VA = "0x102A40D0")]
		internal void OnError(ErrorEventArgs e)
		{
		}

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005F")]
		internal TypeNameHandling _typeNameHandling;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000060")]
		internal TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling;

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000061")]
		internal PreserveReferencesHandling _preserveReferencesHandling;

		// Token: 0x04000062 RID: 98
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000062")]
		internal ReferenceLoopHandling _referenceLoopHandling;

		// Token: 0x04000063 RID: 99
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000063")]
		internal MissingMemberHandling _missingMemberHandling;

		// Token: 0x04000064 RID: 100
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000064")]
		internal ObjectCreationHandling _objectCreationHandling;

		// Token: 0x04000065 RID: 101
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000065")]
		internal NullValueHandling _nullValueHandling;

		// Token: 0x04000066 RID: 102
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000066")]
		internal DefaultValueHandling _defaultValueHandling;

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000067")]
		internal ConstructorHandling _constructorHandling;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000068")]
		internal MetadataPropertyHandling _metadataPropertyHandling;

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000069")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		internal JsonConverterCollection _converters;

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400006A")]
		internal IContractResolver _contractResolver;

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400006B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		internal ITraceWriter _traceWriter;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400006C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		internal IEqualityComparer _equalityComparer;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400006D")]
		internal ISerializationBinder _serializationBinder;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400006E")]
		internal StreamingContext _context;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400006F")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private IReferenceResolver _referenceResolver;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000070")]
		private Formatting? _formatting;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000071")]
		private DateFormatHandling? _dateFormatHandling;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000072")]
		private DateTimeZoneHandling? _dateTimeZoneHandling;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000073")]
		private DateParseHandling? _dateParseHandling;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000074")]
		private FloatFormatHandling? _floatFormatHandling;

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000075")]
		private FloatParseHandling? _floatParseHandling;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000076")]
		private StringEscapeHandling? _stringEscapeHandling;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000077")]
		private CultureInfo _culture;

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000078")]
		private int? _maxDepth;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000079")]
		private bool _maxDepthSet;

		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x95")]
		[Token(Token = "0x400007A")]
		private bool? _checkAdditionalContent;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400007B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private string _dateFormatString;

		// Token: 0x0400007C RID: 124
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400007C")]
		private bool _dateFormatStringSet;

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400007D")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x16B90", Offset = "0x15F90")]
		private EventHandler<ErrorEventArgs> Error;
	}
}
