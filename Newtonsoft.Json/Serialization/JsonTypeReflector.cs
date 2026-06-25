using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000AA RID: 170
	[Token(Token = "0x20000AA")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal static class JsonTypeReflector
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x270E00", Offset = "0x270200", VA = "0x10270E00")]
		public static T GetCachedAttribute<T>(object attributeProvider) where T : Attribute
		{
			return null;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x44A4D0", Offset = "0x4498D0", VA = "0x1044A4D0")]
		public static bool CanTypeDescriptorConvertString(Type type, out TypeConverter typeConverter)
		{
			return default(bool);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x44ACF0", Offset = "0x44A0F0", VA = "0x1044ACF0")]
		public static DataContractAttribute GetDataContractAttribute(Type type)
		{
			return null;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x44ADA0", Offset = "0x44A1A0", VA = "0x1044ADA0")]
		public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo)
		{
			return null;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x44B0F0", Offset = "0x44A4F0", VA = "0x1044B0F0")]
		public static MemberSerialization GetObjectMemberSerialization(Type objectType, bool ignoreSerializableAttribute)
		{
			return MemberSerialization.OptOut;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x44B000", Offset = "0x44A400", VA = "0x1044B000")]
		public static JsonConverter GetJsonConverter(object attributeProvider)
		{
			return null;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x44A660", Offset = "0x449A60", VA = "0x1044A660")]
		public static JsonConverter CreateJsonConverterInstance(Type converterType, [Attribute(Name = "NullableAttribute", RVA = "0x4BE30", Offset = "0x4B230")] object[] args)
		{
			return null;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x44A720", Offset = "0x449B20", VA = "0x1044A720")]
		public static NamingStrategy CreateNamingStrategyInstance(Type namingStrategyType, [Attribute(Name = "NullableAttribute", RVA = "0x4BF60", Offset = "0x4B360")] object[] args)
		{
			return null;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x44AA80", Offset = "0x449E80", VA = "0x1044AA80")]
		public static NamingStrategy GetContainerNamingStrategy(JsonContainerAttribute containerAttribute)
		{
			return null;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x44ABE0", Offset = "0x449FE0", VA = "0x1044ABE0")]
		private static Func<object[], object> GetCreator(Type type)
		{
			return null;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x44AA10", Offset = "0x449E10", VA = "0x1044AA10")]
		private static Type GetAssociatedMetadataType(Type type)
		{
			return null;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x44A7E0", Offset = "0x449BE0", VA = "0x1044A7E0")]
		private static Type GetAssociateMetadataTypeFromAttribute(Type type)
		{
			return null;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x270C80", Offset = "0x270080", VA = "0x10270C80")]
		private static T GetAttribute<T>(Type type) where T : Attribute
		{
			return null;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x2709E0", Offset = "0x26FDE0", VA = "0x102709E0")]
		private static T GetAttribute<T>(MemberInfo memberInfo) where T : Attribute
		{
			return null;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00003420 File Offset: 0x00001620
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x44B290", Offset = "0x44A690", VA = "0x1044B290")]
		public static bool IsNonSerializable(object provider)
		{
			return default(bool);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x44B2F0", Offset = "0x44A6F0", VA = "0x1044B2F0")]
		public static bool IsSerializable(object provider)
		{
			return default(bool);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x2708F0", Offset = "0x26FCF0", VA = "0x102708F0")]
		public static T GetAttribute<T>(object provider) where T : Attribute
		{
			return null;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x170000D8")]
		public static bool FullyTrusted
		{
			[Token(Token = "0x60003F8")]
			[Address(RVA = "0x44B410", Offset = "0x44A810", VA = "0x1044B410")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000D9")]
		public static ReflectionDelegateFactory ReflectionDelegateFactory
		{
			[Token(Token = "0x60003F9")]
			[Address(RVA = "0x44B520", Offset = "0x44A920", VA = "0x1044B520")]
			get
			{
				return null;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x44B350", Offset = "0x44A750", VA = "0x1044B350")]
		static JsonTypeReflector()
		{
		}

		// Token: 0x0400025E RID: 606
		[Token(Token = "0x400025E")]
		private static bool? _fullyTrusted;

		// Token: 0x0400025F RID: 607
		[Token(Token = "0x400025F")]
		[Attribute(Name = "NullableAttribute", RVA = "0x4A870", Offset = "0x49C70")]
		private static readonly ThreadSafeStore<Type, Func<object[], object>> CreatorCache;

		// Token: 0x04000260 RID: 608
		[Token(Token = "0x4000260")]
		[Attribute(Name = "NullableAttribute", RVA = "0x4A9D0", Offset = "0x49DD0")]
		private static readonly ThreadSafeStore<Type, Type> AssociatedMetadataTypesCache;

		// Token: 0x04000261 RID: 609
		[Token(Token = "0x4000261")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private static ReflectionObject _metadataTypeAttributeReflectionObject;

		// Token: 0x020000AB RID: 171
		[Token(Token = "0x20000AB")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060003FB RID: 1019 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60003FB")]
			[Address(RVA = "0x44EE50", Offset = "0x44E250", VA = "0x1044EE50")]
			static <>c()
			{
			}

			// Token: 0x060003FC RID: 1020 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003FC")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60003FD")]
			[Address(RVA = "0x44DD70", Offset = "0x44D170", VA = "0x1044DD70")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal Type <GetCreator>b__22_1(object param)
			{
				return null;
			}

			// Token: 0x04000262 RID: 610
			[Token(Token = "0x4000262")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly JsonTypeReflector.<>c <>9;

			// Token: 0x04000263 RID: 611
			[Token(Token = "0x4000263")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<object, Type> <>9__22_1;
		}

		// Token: 0x020000AC RID: 172
		[Token(Token = "0x20000AC")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			// Token: 0x060003FE RID: 1022 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003FE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass22_0()
			{
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60003FF")]
			[Address(RVA = "0x44E320", Offset = "0x44D720", VA = "0x1044E320")]
			internal object <GetCreator>b__0([Attribute(Name = "NullableAttribute", RVA = "0x4C3C0", Offset = "0x4B7C0")] object[] parameters)
			{
				return null;
			}

			// Token: 0x04000264 RID: 612
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000264")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public Type type;

			// Token: 0x04000265 RID: 613
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000265")]
			[Attribute(Name = "NullableAttribute", RVA = "0x4C2E0", Offset = "0x4B6E0")]
			public Func<object> defaultConstructor;
		}
	}
}
