using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000054 RID: 84
	[Token(Token = "0x2000054")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class FSharpUtils
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x43E3F0", Offset = "0x43D7F0", VA = "0x1043E3F0")]
		private FSharpUtils(Assembly fsharpCoreAssembly)
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700005B")]
		public static FSharpUtils Instance
		{
			[Token(Token = "0x60001A7")]
			[Address(RVA = "0x43E7A0", Offset = "0x43DBA0", VA = "0x1043E7A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005C RID: 92
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005C")]
		private Assembly FSharpCoreAssembly
		{
			[Token(Token = "0x60001A8")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005D")]
		[Attribute(Name = "NullableAttribute", RVA = "0x23540", Offset = "0x22940")]
		public MethodCall<object, object> IsUnion
		{
			[Token(Token = "0x60001A9")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001AA")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x22750", Offset = "0x21B50")]
			private set
			{
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		[Attribute(Name = "NullableAttribute", RVA = "0x236E0", Offset = "0x22AE0")]
		public MethodCall<object, object> GetUnionCases
		{
			[Token(Token = "0x60001AB")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001AC")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x228D0", Offset = "0x21CD0")]
			private set
			{
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005F")]
		[Attribute(Name = "NullableAttribute", RVA = "0x23820", Offset = "0x22C20")]
		public MethodCall<object, object> PreComputeUnionTagReader
		{
			[Token(Token = "0x60001AD")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001AE")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x22B40", Offset = "0x21F40")]
			private set
			{
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000060")]
		[Attribute(Name = "NullableAttribute", RVA = "0x238C0", Offset = "0x22CC0")]
		public MethodCall<object, object> PreComputeUnionReader
		{
			[Token(Token = "0x60001AF")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B0")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x22EF0", Offset = "0x222F0")]
			private set
			{
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		[Attribute(Name = "NullableAttribute", RVA = "0x23910", Offset = "0x22D10")]
		public MethodCall<object, object> PreComputeUnionConstructor
		{
			[Token(Token = "0x60001B1")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B2")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x230B0", Offset = "0x224B0")]
			private set
			{
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000062")]
		public Func<object, object> GetUnionCaseInfoDeclaringType
		{
			[Token(Token = "0x60001B3")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B4")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public Func<object, object> GetUnionCaseInfoName
		{
			[Token(Token = "0x60001B5")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B6")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000064")]
		public Func<object, object> GetUnionCaseInfoTag
		{
			[Token(Token = "0x60001B7")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B8")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000065")]
		[Attribute(Name = "NullableAttribute", RVA = "0x23960", Offset = "0x22D60")]
		public MethodCall<object, object> GetUnionCaseInfoFields
		{
			[Token(Token = "0x60001B9")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001BA")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x234A0", Offset = "0x228A0")]
			private set
			{
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x43E1B0", Offset = "0x43D5B0", VA = "0x1043E1B0")]
		public static void EnsureInitialized(Assembly fsharpCoreAssembly)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x43E340", Offset = "0x43D740", VA = "0x1043E340")]
		private static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags)
		{
			return null;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x43DDC0", Offset = "0x43D1C0", VA = "0x1043DDC0")]
		private static MethodCall<object, object> CreateFSharpFuncCall(Type type, string methodName)
		{
			return null;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x43E0C0", Offset = "0x43D4C0", VA = "0x1043E0C0")]
		public ObjectConstructor<object> CreateSeq(Type t)
		{
			return null;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x43DF60", Offset = "0x43D360", VA = "0x1043DF60")]
		public ObjectConstructor<object> CreateMap(Type keyType, Type valueType)
		{
			return null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0xB816F0", Offset = "0xB80AF0", VA = "0x10B816F0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public ObjectConstructor<object> BuildMapCreator<TKey, TValue>()
		{
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x43E3A0", Offset = "0x43D7A0", VA = "0x1043E3A0")]
		static FSharpUtils()
		{
		}

		// Token: 0x04000172 RID: 370
		[Token(Token = "0x4000172")]
		private static readonly object Lock;

		// Token: 0x04000173 RID: 371
		[Token(Token = "0x4000173")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private static FSharpUtils _instance;

		// Token: 0x04000174 RID: 372
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000174")]
		private MethodInfo _ofSeq;

		// Token: 0x04000175 RID: 373
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000175")]
		private Type _mapType;

		// Token: 0x04000176 RID: 374
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000176")]
		[CompilerGenerated]
		private Assembly <FSharpCoreAssembly>k__BackingField;

		// Token: 0x04000177 RID: 375
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000177")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x216B0", Offset = "0x20AB0")]
		private MethodCall<object, object> <IsUnion>k__BackingField;

		// Token: 0x04000178 RID: 376
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000178")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x21850", Offset = "0x20C50")]
		private MethodCall<object, object> <GetUnionCases>k__BackingField;

		// Token: 0x04000179 RID: 377
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000179")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x21BC0", Offset = "0x20FC0")]
		private MethodCall<object, object> <PreComputeUnionTagReader>k__BackingField;

		// Token: 0x0400017A RID: 378
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400017A")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x21D50", Offset = "0x21150")]
		private MethodCall<object, object> <PreComputeUnionReader>k__BackingField;

		// Token: 0x0400017B RID: 379
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400017B")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x21FB0", Offset = "0x213B0")]
		private MethodCall<object, object> <PreComputeUnionConstructor>k__BackingField;

		// Token: 0x0400017C RID: 380
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400017C")]
		[CompilerGenerated]
		private Func<object, object> <GetUnionCaseInfoDeclaringType>k__BackingField;

		// Token: 0x0400017D RID: 381
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400017D")]
		[CompilerGenerated]
		private Func<object, object> <GetUnionCaseInfoName>k__BackingField;

		// Token: 0x0400017E RID: 382
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400017E")]
		[CompilerGenerated]
		private Func<object, object> <GetUnionCaseInfoTag>k__BackingField;

		// Token: 0x0400017F RID: 383
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400017F")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x22450", Offset = "0x21850")]
		private MethodCall<object, object> <GetUnionCaseInfoFields>k__BackingField;

		// Token: 0x02000055 RID: 85
		[Token(Token = "0x2000055")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c__55<TKey, TValue>
		{
			// Token: 0x060001C2 RID: 450 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60001C2")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c__55()
			{
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__55()
			{
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0xE74ED0", Offset = "0xE742D0", VA = "0x10E74ED0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal Tuple<TKey, TValue> <BuildMapCreator>b__55_1(KeyValuePair<TKey, TValue> kv)
			{
				return null;
			}

			// Token: 0x04000180 RID: 384
			[Token(Token = "0x4000180")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly FSharpUtils.<>c__55<TKey, TValue> <>9;

			// Token: 0x04000181 RID: 385
			[Token(Token = "0x4000181")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>> <>9__55_1;
		}

		// Token: 0x02000056 RID: 86
		[Token(Token = "0x2000056")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass52_0
		{
			// Token: 0x060001C5 RID: 453 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass52_0()
			{
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0x44E980", Offset = "0x44DD80", VA = "0x1044E980")]
			internal object <CreateFSharpFuncCall>b__0([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object target, [Attribute(Name = "NullableAttribute", RVA = "0x23E00", Offset = "0x23200")] object[] args)
			{
				return null;
			}

			// Token: 0x04000182 RID: 386
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000182")]
			[Attribute(Name = "NullableAttribute", RVA = "0x23C10", Offset = "0x23010")]
			public MethodCall<object, object> call;

			// Token: 0x04000183 RID: 387
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000183")]
			[Attribute(Name = "NullableAttribute", RVA = "0x23CB0", Offset = "0x230B0")]
			public MethodCall<object, object> invoke;
		}

		// Token: 0x02000057 RID: 87
		[Token(Token = "0x2000057")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass55_0<TKey, TValue>
		{
			// Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass55_0()
			{
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0xE74F80", Offset = "0xE74380", VA = "0x10E74F80")]
			internal object <BuildMapCreator>b__0([Attribute(Name = "NullableAttribute", RVA = "0x24130", Offset = "0x23530")] object[] args)
			{
				return null;
			}

			// Token: 0x04000184 RID: 388
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000184")]
			[Attribute(Name = "NullableAttribute", RVA = "0x23F70", Offset = "0x23370")]
			public ObjectConstructor<object> ctorDelegate;
		}
	}
}
