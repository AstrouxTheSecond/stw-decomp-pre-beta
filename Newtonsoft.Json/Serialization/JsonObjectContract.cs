using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x20000A0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	public class JsonObjectContract : JsonContainerContract
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00003018 File Offset: 0x00001218
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009D")]
		public MemberSerialization MemberSerialization
		{
			[Token(Token = "0x6000346")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			[CompilerGenerated]
			get
			{
				return MemberSerialization.OptOut;
			}
			[Token(Token = "0x6000347")]
			[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700009E RID: 158
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009E")]
		public MissingMemberHandling? MissingMemberHandling
		{
			[Token(Token = "0x6000348")]
			[Address(RVA = "0x4422B0", Offset = "0x4416B0", VA = "0x104422B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00003030 File Offset: 0x00001230
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009F")]
		public Required? ItemRequired
		{
			[Token(Token = "0x6000349")]
			[Address(RVA = "0x442150", Offset = "0x441550", VA = "0x10442150")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600034A")]
			[Address(RVA = "0x442290", Offset = "0x441690", VA = "0x10442290")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00003048 File Offset: 0x00001248
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A0")]
		public NullValueHandling? ItemNullValueHandling
		{
			[Token(Token = "0x600034B")]
			[Address(RVA = "0x442130", Offset = "0x441530", VA = "0x10442130")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600034C")]
			[Address(RVA = "0x442270", Offset = "0x441670", VA = "0x10442270")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A1")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public JsonPropertyCollection Properties
		{
			[Token(Token = "0x600034D")]
			[Address(RVA = "0x442160", Offset = "0x441560", VA = "0x10442160")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x6A70", Offset = "0x5E70")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A2")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public JsonPropertyCollection CreatorParameters
		{
			[Token(Token = "0x600034E")]
			[Address(RVA = "0x4420D0", Offset = "0x4414D0", VA = "0x104420D0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A3")]
		[Attribute(Name = "NullableAttribute", RVA = "0x40970", Offset = "0x3FD70")]
		public ObjectConstructor<object> OverrideCreator
		{
			[Token(Token = "0x600034F")]
			[Address(RVA = "0x2C1F70", Offset = "0x2C1370", VA = "0x102C1F70")]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x3FF30", Offset = "0x3F330")]
			set
			{
			}
		}

		// Token: 0x170000A4 RID: 164
		// (set) Token: 0x06000350 RID: 848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A4")]
		[Attribute(Name = "NullableAttribute", RVA = "0x40AB0", Offset = "0x3FEB0")]
		internal ObjectConstructor<object> ParameterizedCreator
		{
			[Token(Token = "0x6000350")]
			[Address(RVA = "0x2C1F30", Offset = "0x2C1330", VA = "0x102C1F30")]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x40190", Offset = "0x3F590")]
			set
			{
			}
		}

		// Token: 0x170000A5 RID: 165
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A5")]
		public ExtensionDataSetter ExtensionDataSetter
		{
			[Token(Token = "0x6000351")]
			[Address(RVA = "0x38F970", Offset = "0x38ED70", VA = "0x1038F970")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A6")]
		public ExtensionDataGetter ExtensionDataGetter
		{
			[Token(Token = "0x6000352")]
			[Address(RVA = "0x210A80", Offset = "0x20FE80", VA = "0x10210A80")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000353")]
			[Address(RVA = "0x1AB150", Offset = "0x1AA550", VA = "0x101AB150")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000A7 RID: 167
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A7")]
		public Type ExtensionDataValueType
		{
			[Token(Token = "0x6000354")]
			[Address(RVA = "0x442190", Offset = "0x441590", VA = "0x10442190")]
			set
			{
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000355 RID: 853 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000356 RID: 854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A8")]
		[Attribute(Name = "NullableAttribute", RVA = "0x40C80", Offset = "0x40080")]
		public Func<string, string> ExtensionDataNameResolver
		{
			[Token(Token = "0x6000355")]
			[Address(RVA = "0x220190", Offset = "0x21F590", VA = "0x10220190")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000356")]
			[Address(RVA = "0x442170", Offset = "0x441570", VA = "0x10442170")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x404D0", Offset = "0x3F8D0")]
			set
			{
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000357")]
		[Address(RVA = "0x442070", Offset = "0x441470", VA = "0x10442070")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public JsonObjectContract(Type underlyingType)
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000358")]
		[Address(RVA = "0x441F80", Offset = "0x441380", VA = "0x10441F80")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		internal object GetUninitializedObject()
		{
			return null;
		}

		// Token: 0x04000223 RID: 547
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000223")]
		[CompilerGenerated]
		private MemberSerialization <MemberSerialization>k__BackingField;

		// Token: 0x04000224 RID: 548
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000224")]
		[CompilerGenerated]
		private MissingMemberHandling? <MissingMemberHandling>k__BackingField;

		// Token: 0x04000225 RID: 549
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000225")]
		[CompilerGenerated]
		private Required? <ItemRequired>k__BackingField;

		// Token: 0x04000226 RID: 550
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000226")]
		[CompilerGenerated]
		private NullValueHandling? <ItemNullValueHandling>k__BackingField;

		// Token: 0x04000227 RID: 551
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000227")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x3F700", Offset = "0x3EB00")]
		private readonly JsonPropertyCollection <Properties>k__BackingField;

		// Token: 0x04000228 RID: 552
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000228")]
		[CompilerGenerated]
		private ExtensionDataSetter <ExtensionDataSetter>k__BackingField;

		// Token: 0x04000229 RID: 553
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000229")]
		[CompilerGenerated]
		private ExtensionDataGetter <ExtensionDataGetter>k__BackingField;

		// Token: 0x0400022A RID: 554
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x400022A")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x3F770", Offset = "0x3EB70")]
		private Func<string, string> <ExtensionDataNameResolver>k__BackingField;

		// Token: 0x0400022B RID: 555
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400022B")]
		internal bool ExtensionDataIsJToken;

		// Token: 0x0400022C RID: 556
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400022C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3F890", Offset = "0x3EC90")]
		private ObjectConstructor<object> _overrideCreator;

		// Token: 0x0400022D RID: 557
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400022D")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3F950", Offset = "0x3ED50")]
		private ObjectConstructor<object> _parameterizedCreator;

		// Token: 0x0400022E RID: 558
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400022E")]
		private JsonPropertyCollection _creatorParameters;

		// Token: 0x0400022F RID: 559
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400022F")]
		private Type _extensionDataValueType;
	}
}
