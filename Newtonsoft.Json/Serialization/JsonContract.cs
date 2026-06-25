using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public abstract class JsonContract
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000087")]
		public Type UnderlyingType
		{
			[Token(Token = "0x6000314")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000088")]
		public Type CreatedType
		{
			[Token(Token = "0x6000315")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000316")]
			[Address(RVA = "0x440D80", Offset = "0x440180", VA = "0x10440D80")]
			set
			{
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00002FA0 File Offset: 0x000011A0
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000089")]
		public bool? IsReference
		{
			[Token(Token = "0x6000317")]
			[Address(RVA = "0x440B90", Offset = "0x43FF90", VA = "0x10440B90")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000318")]
			[Address(RVA = "0x440E00", Offset = "0x440200", VA = "0x10440E00")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008A")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public JsonConverter Converter
		{
			[Token(Token = "0x6000319")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x113E0", Offset = "0x107E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600031A")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x39410", Offset = "0x38810")]
			set
			{
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public JsonConverter InternalConverter
		{
			[Token(Token = "0x600031B")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x113E0", Offset = "0x107E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600031C")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x113E0", Offset = "0x107E0")]
			internal set
			{
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700008C")]
		public IList<SerializationCallback> OnDeserializedCallbacks
		{
			[Token(Token = "0x600031D")]
			[Address(RVA = "0x440BA0", Offset = "0x43FFA0", VA = "0x10440BA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700008D")]
		public IList<SerializationCallback> OnDeserializingCallbacks
		{
			[Token(Token = "0x600031E")]
			[Address(RVA = "0x440C00", Offset = "0x440000", VA = "0x10440C00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700008E")]
		public IList<SerializationCallback> OnSerializedCallbacks
		{
			[Token(Token = "0x600031F")]
			[Address(RVA = "0x440CC0", Offset = "0x4400C0", VA = "0x10440CC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700008F")]
		public IList<SerializationCallback> OnSerializingCallbacks
		{
			[Token(Token = "0x6000320")]
			[Address(RVA = "0x440D20", Offset = "0x440120", VA = "0x10440D20")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000090")]
		public IList<SerializationErrorCallback> OnErrorCallbacks
		{
			[Token(Token = "0x6000321")]
			[Address(RVA = "0x440C60", Offset = "0x440060", VA = "0x10440C60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000322 RID: 802 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000091")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3A960", Offset = "0x39D60")]
		public Func<object> DefaultCreator
		{
			[Token(Token = "0x6000322")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x3A8B0", Offset = "0x39CB0")]
			set
			{
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00002FB8 File Offset: 0x000011B8
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000092")]
		public bool DefaultCreatorNonPublic
		{
			[Token(Token = "0x6000324")]
			[Address(RVA = "0x39EAF0", Offset = "0x39DEF0", VA = "0x1039EAF0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000325")]
			[Address(RVA = "0x39EB30", Offset = "0x39DF30", VA = "0x1039EB30")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000326")]
		[Address(RVA = "0x440A10", Offset = "0x43FE10", VA = "0x10440A10")]
		internal JsonContract(Type underlyingType)
		{
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x4408E0", Offset = "0x43FCE0", VA = "0x104408E0")]
		internal void InvokeOnSerializing(object o, StreamingContext context)
		{
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x4407B0", Offset = "0x43FBB0", VA = "0x104407B0")]
		internal void InvokeOnSerialized(object o, StreamingContext context)
		{
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x440680", Offset = "0x43FA80", VA = "0x10440680")]
		internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext)
		{
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600032A")]
		[Address(RVA = "0x4405A0", Offset = "0x43F9A0", VA = "0x104405A0")]
		internal static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo)
		{
			return null;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x440610", Offset = "0x43FA10", VA = "0x10440610")]
		internal static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo)
		{
			return null;
		}

		// Token: 0x040001FB RID: 507
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001FB")]
		internal bool IsNullable;

		// Token: 0x040001FC RID: 508
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x40001FC")]
		internal bool IsConvertable;

		// Token: 0x040001FD RID: 509
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40001FD")]
		internal bool IsEnum;

		// Token: 0x040001FE RID: 510
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001FE")]
		internal Type NonNullableUnderlyingType;

		// Token: 0x040001FF RID: 511
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001FF")]
		internal ReadType InternalReadType;

		// Token: 0x04000200 RID: 512
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000200")]
		internal JsonContractType ContractType;

		// Token: 0x04000201 RID: 513
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000201")]
		internal bool IsReadOnlyOrFixedSize;

		// Token: 0x04000202 RID: 514
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000202")]
		internal bool IsSealed;

		// Token: 0x04000203 RID: 515
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000203")]
		internal bool IsInstantiable;

		// Token: 0x04000204 RID: 516
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000204")]
		[Attribute(Name = "NullableAttribute", RVA = "0x370C0", Offset = "0x364C0")]
		private List<SerializationCallback> _onDeserializedCallbacks;

		// Token: 0x04000205 RID: 517
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000205")]
		[Attribute(Name = "NullableAttribute", RVA = "0x37390", Offset = "0x36790")]
		private List<SerializationCallback> _onDeserializingCallbacks;

		// Token: 0x04000206 RID: 518
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000206")]
		[Attribute(Name = "NullableAttribute", RVA = "0x37590", Offset = "0x36990")]
		private List<SerializationCallback> _onSerializedCallbacks;

		// Token: 0x04000207 RID: 519
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000207")]
		[Attribute(Name = "NullableAttribute", RVA = "0x37680", Offset = "0x36A80")]
		private List<SerializationCallback> _onSerializingCallbacks;

		// Token: 0x04000208 RID: 520
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000208")]
		[Attribute(Name = "NullableAttribute", RVA = "0x377E0", Offset = "0x36BE0")]
		private List<SerializationErrorCallback> _onErrorCallbacks;

		// Token: 0x04000209 RID: 521
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000209")]
		private Type _createdType;

		// Token: 0x0400020A RID: 522
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400020A")]
		[CompilerGenerated]
		private readonly Type <UnderlyingType>k__BackingField;

		// Token: 0x0400020B RID: 523
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400020B")]
		[CompilerGenerated]
		private bool? <IsReference>k__BackingField;

		// Token: 0x0400020C RID: 524
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400020C")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x1B590", Offset = "0x1A990")]
		private JsonConverter <Converter>k__BackingField;

		// Token: 0x0400020D RID: 525
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400020D")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x1B590", Offset = "0x1A990")]
		private JsonConverter <InternalConverter>k__BackingField;

		// Token: 0x0400020E RID: 526
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400020E")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x38EF0", Offset = "0x382F0")]
		private Func<object> <DefaultCreator>k__BackingField;

		// Token: 0x0400020F RID: 527
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400020F")]
		[CompilerGenerated]
		private bool <DefaultCreatorNonPublic>k__BackingField;

		// Token: 0x0200009A RID: 154
		[Token(Token = "0x200009A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass57_0
		{
			// Token: 0x0600032C RID: 812 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass57_0()
			{
			}

			// Token: 0x0600032D RID: 813 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600032D")]
			[Address(RVA = "0x44E9F0", Offset = "0x44DDF0", VA = "0x1044E9F0")]
			internal void <CreateSerializationCallback>b__0(object o, StreamingContext context)
			{
			}

			// Token: 0x04000210 RID: 528
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000210")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public MethodInfo callbackMethodInfo;
		}

		// Token: 0x0200009B RID: 155
		[Token(Token = "0x200009B")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass58_0
		{
			// Token: 0x0600032E RID: 814 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600032E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass58_0()
			{
			}

			// Token: 0x0600032F RID: 815 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600032F")]
			[Address(RVA = "0x44EAB0", Offset = "0x44DEB0", VA = "0x1044EAB0")]
			internal void <CreateSerializationErrorCallback>b__0(object o, StreamingContext context, ErrorContext econtext)
			{
			}

			// Token: 0x04000211 RID: 529
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000211")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public MethodInfo callbackMethodInfo;
		}
	}
}
