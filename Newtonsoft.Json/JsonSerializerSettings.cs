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
	// Token: 0x02000027 RID: 39
	[Token(Token = "0x2000027")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	public class JsonSerializerSettings
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x17000026")]
		public ReferenceLoopHandling ReferenceLoopHandling
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x2A3270", Offset = "0x2A2670", VA = "0x102A3270")]
			get
			{
				return ReferenceLoopHandling.Error;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x17000027")]
		public MissingMemberHandling MissingMemberHandling
		{
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x2A31B0", Offset = "0x2A25B0", VA = "0x102A31B0")]
			get
			{
				return MissingMemberHandling.Ignore;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x17000028")]
		public ObjectCreationHandling ObjectCreationHandling
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x2A3210", Offset = "0x2A2610", VA = "0x102A3210")]
			get
			{
				return ObjectCreationHandling.Auto;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x17000029")]
		public NullValueHandling NullValueHandling
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x2A31E0", Offset = "0x2A25E0", VA = "0x102A31E0")]
			get
			{
				return NullValueHandling.Include;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x1700002A")]
		public DefaultValueHandling DefaultValueHandling
		{
			[Token(Token = "0x6000073")]
			[Address(RVA = "0x2A3130", Offset = "0x2A2530", VA = "0x102A3130")]
			get
			{
				return DefaultValueHandling.Include;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700002B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public IList<JsonConverter> Converters
		{
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x6A70", Offset = "0x5E70")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x1700002C")]
		public PreserveReferencesHandling PreserveReferencesHandling
		{
			[Token(Token = "0x6000075")]
			[Address(RVA = "0x2A3240", Offset = "0x2A2640", VA = "0x102A3240")]
			get
			{
				return PreserveReferencesHandling.None;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x1700002D")]
		public TypeNameHandling TypeNameHandling
		{
			[Token(Token = "0x6000076")]
			[Address(RVA = "0x2A3300", Offset = "0x2A2700", VA = "0x102A3300")]
			get
			{
				return TypeNameHandling.None;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x1700002E")]
		public MetadataPropertyHandling MetadataPropertyHandling
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0x2A3180", Offset = "0x2A2580", VA = "0x102A3180")]
			get
			{
				return MetadataPropertyHandling.Default;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x1700002F")]
		public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x2A32D0", Offset = "0x2A26D0", VA = "0x102A32D0")]
			get
			{
				return TypeNameAssemblyFormatHandling.Simple;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x17000030")]
		public ConstructorHandling ConstructorHandling
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x2A3060", Offset = "0x2A2460", VA = "0x102A3060")]
			get
			{
				return ConstructorHandling.Default;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000031")]
		public IContractResolver ContractResolver
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000032")]
		public IEqualityComparer EqualityComparer
		{
			[Token(Token = "0x600007B")]
			[Address(RVA = "0x2A3160", Offset = "0x2A2560", VA = "0x102A3160")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000033")]
		public Func<IReferenceResolver> ReferenceResolverProvider
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0x2A32A0", Offset = "0x2A26A0", VA = "0x102A32A0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000034")]
		public ITraceWriter TraceWriter
		{
			[Token(Token = "0x600007D")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000035")]
		public ISerializationBinder SerializationBinder
		{
			[Token(Token = "0x600007E")]
			[Address(RVA = "0x2A32B0", Offset = "0x2A26B0", VA = "0x102A32B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000036")]
		[Attribute(Name = "NullableAttribute", RVA = "0x19220", Offset = "0x18620")]
		public EventHandler<ErrorEventArgs> Error
		{
			[Token(Token = "0x600007F")]
			[Address(RVA = "0x2A3170", Offset = "0x2A2570", VA = "0x102A3170")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x17000037")]
		public StreamingContext Context
		{
			[Token(Token = "0x6000080")]
			[Address(RVA = "0x2A3090", Offset = "0x2A2490", VA = "0x102A3090")]
			get
			{
				return default(StreamingContext);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x2A2FF0", Offset = "0x2A23F0", VA = "0x102A2FF0")]
		static JsonSerializerSettings()
		{
		}

		// Token: 0x0400007E RID: 126
		[Token(Token = "0x400007E")]
		internal static readonly StreamingContext DefaultContext;

		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		internal static readonly CultureInfo DefaultCulture;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000080")]
		internal Formatting? _formatting;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000081")]
		internal DateFormatHandling? _dateFormatHandling;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000082")]
		internal DateTimeZoneHandling? _dateTimeZoneHandling;

		// Token: 0x04000083 RID: 131
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000083")]
		internal DateParseHandling? _dateParseHandling;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000084")]
		internal FloatFormatHandling? _floatFormatHandling;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000085")]
		internal FloatParseHandling? _floatParseHandling;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000086")]
		internal StringEscapeHandling? _stringEscapeHandling;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000087")]
		internal CultureInfo _culture;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000088")]
		internal bool? _checkAdditionalContent;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000089")]
		internal int? _maxDepth;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400008A")]
		internal bool _maxDepthSet;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400008B")]
		internal string _dateFormatString;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400008C")]
		internal bool _dateFormatStringSet;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400008D")]
		internal TypeNameAssemblyFormatHandling? _typeNameAssemblyFormatHandling;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400008E")]
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400008F")]
		internal PreserveReferencesHandling? _preserveReferencesHandling;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000090")]
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000091")]
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000092")]
		internal MissingMemberHandling? _missingMemberHandling;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000093")]
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000094")]
		internal StreamingContext? _context;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000095")]
		internal ConstructorHandling? _constructorHandling;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000096")]
		internal TypeNameHandling? _typeNameHandling;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000097")]
		internal MetadataPropertyHandling? _metadataPropertyHandling;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000098")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x17730", Offset = "0x16B30")]
		private IList<JsonConverter> <Converters>k__BackingField;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000099")]
		[CompilerGenerated]
		private IContractResolver <ContractResolver>k__BackingField;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400009A")]
		[CompilerGenerated]
		private IEqualityComparer <EqualityComparer>k__BackingField;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x400009B")]
		[CompilerGenerated]
		private Func<IReferenceResolver> <ReferenceResolverProvider>k__BackingField;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400009C")]
		[CompilerGenerated]
		private ITraceWriter <TraceWriter>k__BackingField;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x400009D")]
		[CompilerGenerated]
		private ISerializationBinder <SerializationBinder>k__BackingField;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400009E")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x17970", Offset = "0x16D70")]
		private EventHandler<ErrorEventArgs> <Error>k__BackingField;
	}
}
