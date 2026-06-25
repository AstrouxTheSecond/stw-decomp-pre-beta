using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200007C RID: 124
	[Token(Token = "0x200007C")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class DefaultContractResolver : IContractResolver
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700006E")]
		internal static IContractResolver Instance
		{
			[Token(Token = "0x6000282")]
			[Address(RVA = "0x29FC20", Offset = "0x29F020", VA = "0x1029FC20")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006F")]
		[Obsolete]
		public BindingFlags DefaultMembersSearchFlags
		{
			[Token(Token = "0x6000283")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return BindingFlags.Default;
			}
			[Token(Token = "0x6000284")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x17000070")]
		public bool SerializeCompilerGeneratedMembers
		{
			[Token(Token = "0x6000285")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x17000071")]
		public bool IgnoreSerializableInterface
		{
			[Token(Token = "0x6000286")]
			[Address(RVA = "0x29FC10", Offset = "0x29F010", VA = "0x1029FC10")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000072")]
		public bool IgnoreSerializableAttribute
		{
			[Token(Token = "0x6000287")]
			[Address(RVA = "0x29FC00", Offset = "0x29F000", VA = "0x1029FC00")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000288")]
			[Address(RVA = "0x29FC80", Offset = "0x29F080", VA = "0x1029FC80")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x17000073")]
		public bool IgnoreIsSpecifiedMembers
		{
			[Token(Token = "0x6000289")]
			[Address(RVA = "0x29FBF0", Offset = "0x29EFF0", VA = "0x1029FBF0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x17000074")]
		public bool IgnoreShouldSerializeMembers
		{
			[Token(Token = "0x600028A")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000075")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public NamingStrategy NamingStrategy
		{
			[Token(Token = "0x600028B")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			[CompilerGenerated]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x113E0", Offset = "0x107E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x29FB10", Offset = "0x29EF10", VA = "0x1029FB10")]
		public DefaultContractResolver()
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x29E0C0", Offset = "0x29D4C0", VA = "0x1029E0C0", Slot = "5")]
		public virtual JsonContract ResolveContract(Type type)
		{
			return null;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x29BA80", Offset = "0x29AE80", VA = "0x1029BA80")]
		private static bool FilterMembers(MemberInfo member)
		{
			return default(bool);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x29CAE0", Offset = "0x29BEE0", VA = "0x1029CAE0", Slot = "6")]
		protected virtual List<MemberInfo> GetSerializableMembers(Type objectType)
		{
			return null;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x29F280", Offset = "0x29E680", VA = "0x1029F280")]
		private bool ShouldSerializeEntityMember(MemberInfo memberInfo)
		{
			return default(bool);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x29AA00", Offset = "0x299E00", VA = "0x1029AA00", Slot = "7")]
		protected virtual JsonObjectContract CreateObjectContract(Type objectType)
		{
			return null;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x29F4C0", Offset = "0x29E8C0", VA = "0x1029F4C0")]
		private static void ThrowUnableToSerializeError(object o, StreamingContext context)
		{
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x29C730", Offset = "0x29BB30", VA = "0x1029C730")]
		private MemberInfo GetExtensionDataMemberForType(Type type)
		{
			return null;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x29E1C0", Offset = "0x29D5C0", VA = "0x1029E1C0")]
		private static void SetExtensionDataDelegates(JsonObjectContract contract, MemberInfo member)
		{
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x29BBC0", Offset = "0x29AFC0", VA = "0x1029BBC0")]
		private ConstructorInfo GetAttributeConstructor(Type objectType)
		{
			return null;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x29C890", Offset = "0x29BC90", VA = "0x1029C890")]
		private ConstructorInfo GetImmutableConstructor(Type objectType, JsonPropertyCollection memberProperties)
		{
			return null;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x29CA70", Offset = "0x29BE70", VA = "0x1029CA70")]
		private ConstructorInfo GetParameterizedConstructor(Type objectType)
		{
			return null;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x2998B0", Offset = "0x298CB0", VA = "0x102998B0", Slot = "8")]
		protected virtual IList<JsonProperty> CreateConstructorParameters(ConstructorInfo constructor, JsonPropertyCollection memberProperties)
		{
			return null;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x29DEA0", Offset = "0x29D2A0", VA = "0x1029DEA0")]
		private JsonProperty MatchProperty(JsonPropertyCollection properties, string name, Type type)
		{
			return null;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x29B4B0", Offset = "0x29A8B0", VA = "0x1029B4B0", Slot = "9")]
		protected virtual JsonProperty CreatePropertyFromConstructorParameter([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty matchingMemberProperty, ParameterInfo parameterInfo)
		{
			return null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x29E070", Offset = "0x29D470", VA = "0x1029E070", Slot = "10")]
		protected virtual JsonConverter ResolveContractConverter(Type objectType)
		{
			return null;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x29C6B0", Offset = "0x29BAB0", VA = "0x1029C6B0")]
		private Func<object> GetDefaultCreator(Type createdType)
		{
			return null;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x29D1C0", Offset = "0x29C5C0", VA = "0x1029D1C0")]
		private void InitializeContract(JsonContract contract)
		{
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x29DF30", Offset = "0x29D330", VA = "0x1029DF30")]
		private void ResolveCallbackMethods(JsonContract contract, Type t)
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x29BF00", Offset = "0x29B300", VA = "0x1029BF00")]
		private void GetCallbackMethodsForType(Type type, [Attribute(Name = "NullableAttribute", RVA = "0x2CB30", Offset = "0x2BF30")] out List<SerializationCallback> onSerializing, [Attribute(Name = "NullableAttribute", RVA = "0x2CD40", Offset = "0x2C140")] out List<SerializationCallback> onSerialized, [Attribute(Name = "NullableAttribute", RVA = "0x2CF00", Offset = "0x2C300")] out List<SerializationCallback> onDeserializing, [Attribute(Name = "NullableAttribute", RVA = "0x2D0E0", Offset = "0x2C4E0")] out List<SerializationCallback> onDeserialized, [Attribute(Name = "NullableAttribute", RVA = "0x2D2D0", Offset = "0x2C6D0")] out List<SerializationErrorCallback> onError)
		{
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x29D520", Offset = "0x29C920", VA = "0x1029D520")]
		private static bool IsConcurrentOrObservableCollection(Type t)
		{
			return default(bool);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002D78 File Offset: 0x00000F78
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x29F360", Offset = "0x29E760", VA = "0x1029F360")]
		private static bool ShouldSkipDeserialized(Type t)
		{
			return default(bool);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00002D90 File Offset: 0x00000F90
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x29F410", Offset = "0x29E810", VA = "0x1029F410")]
		private static bool ShouldSkipSerializing(Type t)
		{
			return default(bool);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x29C4E0", Offset = "0x29B8E0", VA = "0x1029C4E0")]
		private List<Type> GetClassHierarchyForType(Type type)
		{
			return null;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x29A0C0", Offset = "0x2994C0", VA = "0x1029A0C0", Slot = "11")]
		protected virtual JsonDictionaryContract CreateDictionaryContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x2995B0", Offset = "0x2989B0", VA = "0x102995B0", Slot = "12")]
		protected virtual JsonArrayContract CreateArrayContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x29B130", Offset = "0x29A530", VA = "0x1029B130", Slot = "13")]
		protected virtual JsonPrimitiveContract CreatePrimitiveContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x29A960", Offset = "0x299D60", VA = "0x1029A960", Slot = "14")]
		protected virtual JsonLinqContract CreateLinqContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x29A780", Offset = "0x299B80", VA = "0x1029A780", Slot = "15")]
		protected virtual JsonISerializableContract CreateISerializableContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x29A5E0", Offset = "0x2999E0", VA = "0x1029A5E0", Slot = "16")]
		protected virtual JsonDynamicContract CreateDynamicContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x29BA30", Offset = "0x29AE30", VA = "0x1029BA30", Slot = "17")]
		protected virtual JsonStringContract CreateStringContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x299A20", Offset = "0x298E20", VA = "0x10299A20", Slot = "18")]
		protected virtual JsonContract CreateContract(Type objectType)
		{
			return null;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x29D770", Offset = "0x29CB70", VA = "0x1029D770")]
		internal static bool IsJsonPrimitiveType(Type t)
		{
			return default(bool);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002DC0 File Offset: 0x00000FC0
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x29D610", Offset = "0x29CA10", VA = "0x1029D610")]
		internal static bool IsIConvertible(Type t)
		{
			return default(bool);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0x2994B0", Offset = "0x2988B0", VA = "0x102994B0")]
		internal static bool CanConvertToString(Type type)
		{
			return default(bool);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x29D7D0", Offset = "0x29CBD0", VA = "0x1029D7D0")]
		private static bool IsValidCallback(MethodInfo method, ParameterInfo[] parameters, Type attributeType, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] MethodInfo currentCallback, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] ref Type prevAttributeType)
		{
			return default(bool);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0x29C5E0", Offset = "0x29B9E0", VA = "0x1029C5E0")]
		internal static string GetClrTypeFullName(Type type)
		{
			return null;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x29B180", Offset = "0x29A580", VA = "0x1029B180", Slot = "19")]
		protected virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
		{
			return null;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "20")]
		internal virtual DefaultJsonNameTable GetNameTable()
		{
			return null;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x29A9B0", Offset = "0x299DB0", VA = "0x1029A9B0", Slot = "21")]
		protected virtual IValueProvider CreateMemberValueProvider(MemberInfo member)
		{
			return null;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0x29B6C0", Offset = "0x29AAC0", VA = "0x1029B6C0", Slot = "22")]
		protected virtual JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			return null;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x29EBF0", Offset = "0x29DFF0", VA = "0x1029EBF0")]
		private void SetPropertySettingsFromAttributes(JsonProperty property, object attributeProvider, string name, Type declaringType, MemberSerialization memberSerialization, out bool allowNonPublicAccess)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x29B870", Offset = "0x29AC70", VA = "0x1029B870")]
		private Predicate<object> CreateShouldSerializeTest(MemberInfo member)
		{
			return null;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x29E970", Offset = "0x29DD70", VA = "0x1029E970")]
		private void SetIsSpecifiedActions(JsonProperty property, MemberInfo member, bool allowNonPublicAccess)
		{
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x29E190", Offset = "0x29D590", VA = "0x1029E190", Slot = "23")]
		protected virtual string ResolvePropertyName(string propertyName)
		{
			return null;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x29E160", Offset = "0x29D560", VA = "0x1029E160", Slot = "24")]
		protected virtual string ResolveExtensionDataName(string extensionDataName)
		{
			return null;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x29E120", Offset = "0x29D520", VA = "0x1029E120", Slot = "25")]
		protected virtual string ResolveDictionaryKey(string dictionaryKey)
		{
			return null;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x29CAB0", Offset = "0x29BEB0", VA = "0x1029CAB0")]
		public string GetResolvedPropertyName(string propertyName)
		{
			return null;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x29F560", Offset = "0x29E960", VA = "0x1029F560")]
		static DefaultContractResolver()
		{
		}

		// Token: 0x040001B4 RID: 436
		[Token(Token = "0x40001B4")]
		private static readonly IContractResolver _instance;

		// Token: 0x040001B5 RID: 437
		[Token(Token = "0x40001B5")]
		private static readonly string[] BlacklistedTypeNames;

		// Token: 0x040001B6 RID: 438
		[Token(Token = "0x40001B6")]
		private static readonly JsonConverter[] BuiltInConverters;

		// Token: 0x040001B7 RID: 439
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001B7")]
		private readonly DefaultJsonNameTable _nameTable;

		// Token: 0x040001B8 RID: 440
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001B8")]
		private readonly ThreadSafeStore<Type, JsonContract> _contractCache;

		// Token: 0x040001B9 RID: 441
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001B9")]
		[CompilerGenerated]
		private BindingFlags <DefaultMembersSearchFlags>k__BackingField;

		// Token: 0x040001BA RID: 442
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001BA")]
		[CompilerGenerated]
		private bool <SerializeCompilerGeneratedMembers>k__BackingField;

		// Token: 0x040001BB RID: 443
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001BB")]
		[CompilerGenerated]
		private bool <IgnoreSerializableInterface>k__BackingField;

		// Token: 0x040001BC RID: 444
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001BC")]
		[CompilerGenerated]
		private bool <IgnoreSerializableAttribute>k__BackingField;

		// Token: 0x040001BD RID: 445
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001BD")]
		[CompilerGenerated]
		private bool <IgnoreIsSpecifiedMembers>k__BackingField;

		// Token: 0x040001BE RID: 446
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001BE")]
		[CompilerGenerated]
		private bool <IgnoreShouldSerializeMembers>k__BackingField;

		// Token: 0x040001BF RID: 447
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001BF")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14610", Offset = "0x13A10")]
		private NamingStrategy <NamingStrategy>k__BackingField;

		// Token: 0x0200007D RID: 125
		[Token(Token = "0x200007D")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		internal class EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>
		{
		}

		// Token: 0x0200007E RID: 126
		[Token(Token = "0x200007E")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60002BD")]
			[Address(RVA = "0x44EE00", Offset = "0x44E200", VA = "0x1044EE00")]
			static <>c()
			{
			}

			// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002BE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060002BF RID: 703 RVA: 0x00002E08 File Offset: 0x00001008
			[Token(Token = "0x60002BF")]
			[Address(RVA = "0x44E240", Offset = "0x44D640", VA = "0x1044E240")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetSerializableMembers>b__40_0(MemberInfo m)
			{
				return default(bool);
			}

			// Token: 0x060002C0 RID: 704 RVA: 0x00002E20 File Offset: 0x00001020
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0x44E2C0", Offset = "0x44D6C0", VA = "0x1044E2C0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetSerializableMembers>b__40_1(MemberInfo m)
			{
				return default(bool);
			}

			// Token: 0x060002C1 RID: 705 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0x44DDE0", Offset = "0x44D1E0", VA = "0x1044DDE0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal IEnumerable<MemberInfo> <GetExtensionDataMemberForType>b__44_0(Type baseType)
			{
				return null;
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x00002E38 File Offset: 0x00001038
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0x44DE80", Offset = "0x44D280", VA = "0x1044DE80")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetExtensionDataMemberForType>b__44_1(MemberInfo m)
			{
				return default(bool);
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x00002E50 File Offset: 0x00001050
			[Token(Token = "0x60002C3")]
			[Address(RVA = "0x44DCF0", Offset = "0x44D0F0", VA = "0x1044DCF0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetAttributeConstructor>b__47_0(ConstructorInfo c)
			{
				return default(bool);
			}

			// Token: 0x060002C4 RID: 708 RVA: 0x00002E68 File Offset: 0x00001068
			[Token(Token = "0x60002C4")]
			[Address(RVA = "0x44DCB0", Offset = "0x44D0B0", VA = "0x1044DCB0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal int <CreateProperties>b__75_0(JsonProperty p)
			{
				return 0;
			}

			// Token: 0x040001C0 RID: 448
			[Token(Token = "0x40001C0")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly DefaultContractResolver.<>c <>9;

			// Token: 0x040001C1 RID: 449
			[Token(Token = "0x40001C1")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<MemberInfo, bool> <>9__40_0;

			// Token: 0x040001C2 RID: 450
			[Token(Token = "0x40001C2")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<MemberInfo, bool> <>9__40_1;

			// Token: 0x040001C3 RID: 451
			[Token(Token = "0x40001C3")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<Type, IEnumerable<MemberInfo>> <>9__44_0;

			// Token: 0x040001C4 RID: 452
			[Token(Token = "0x40001C4")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<MemberInfo, bool> <>9__44_1;

			// Token: 0x040001C5 RID: 453
			[Token(Token = "0x40001C5")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<ConstructorInfo, bool> <>9__47_0;

			// Token: 0x040001C6 RID: 454
			[Token(Token = "0x40001C6")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<JsonProperty, int> <>9__75_0;
		}

		// Token: 0x0200007F RID: 127
		[Token(Token = "0x200007F")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass42_0
		{
			// Token: 0x060002C5 RID: 709 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass42_0()
			{
			}

			// Token: 0x060002C6 RID: 710 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60002C6")]
			[Address(RVA = "0x44E670", Offset = "0x44DA70", VA = "0x1044E670")]
			internal string <CreateObjectContract>b__0(string s)
			{
				return null;
			}

			// Token: 0x040001C7 RID: 455
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001C7")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public NamingStrategy namingStrategy;
		}

		// Token: 0x02000080 RID: 128
		[Token(Token = "0x2000080")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_0
		{
			// Token: 0x060002C7 RID: 711 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass45_0()
			{
			}

			// Token: 0x040001C8 RID: 456
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001C8")]
			[Attribute(Name = "NullableAttribute", RVA = "0x2E4B0", Offset = "0x2D8B0")]
			public Func<object, object> getExtensionDataDictionary;

			// Token: 0x040001C9 RID: 457
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001C9")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public MemberInfo member;
		}

		// Token: 0x02000081 RID: 129
		[Token(Token = "0x2000081")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_1
		{
			// Token: 0x060002C8 RID: 712 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002C8")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass45_1()
			{
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002C9")]
			[Address(RVA = "0x44E6A0", Offset = "0x44DAA0", VA = "0x1044E6A0")]
			internal void <SetExtensionDataDelegates>b__0(object o, string key, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value)
			{
			}

			// Token: 0x040001CA RID: 458
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001CA")]
			[Attribute(Name = "NullableAttribute", RVA = "0x2E7B0", Offset = "0x2DBB0")]
			public Action<object, object> setExtensionDataDictionary;

			// Token: 0x040001CB RID: 459
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001CB")]
			[Attribute(Name = "NullableAttribute", RVA = "0x2E9F0", Offset = "0x2DDF0")]
			public Func<object> createExtensionDataDictionary;

			// Token: 0x040001CC RID: 460
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40001CC")]
			[Attribute(Name = "NullableAttribute", RVA = "0x2EBA0", Offset = "0x2DFA0")]
			public MethodCall<object, object> setExtensionDataDictionaryValue;

			// Token: 0x040001CD RID: 461
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40001CD")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public DefaultContractResolver.<>c__DisplayClass45_0 CS$<>8__locals1;
		}

		// Token: 0x02000082 RID: 130
		[Token(Token = "0x2000082")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass45_2
		{
			// Token: 0x060002CA RID: 714 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002CA")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass45_2()
			{
			}

			// Token: 0x060002CB RID: 715 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60002CB")]
			[Address(RVA = "0x44E890", Offset = "0x44DC90", VA = "0x1044E890")]
			internal IEnumerable<KeyValuePair<object, object>> <SetExtensionDataDelegates>b__1(object o)
			{
				return null;
			}

			// Token: 0x040001CE RID: 462
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001CE")]
			[Attribute(Name = "NullableAttribute", RVA = "0x2EEB0", Offset = "0x2E2B0")]
			public ObjectConstructor<object> createEnumerableWrapper;

			// Token: 0x040001CF RID: 463
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001CF")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public DefaultContractResolver.<>c__DisplayClass45_0 CS$<>8__locals2;
		}

		// Token: 0x02000083 RID: 131
		[Token(Token = "0x2000083")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_0
		{
			// Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002CC")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass62_0()
			{
			}

			// Token: 0x060002CD RID: 717 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60002CD")]
			[Address(RVA = "0x44E670", Offset = "0x44DA70", VA = "0x1044E670")]
			internal string <CreateDictionaryContract>b__0(string s)
			{
				return null;
			}

			// Token: 0x040001D0 RID: 464
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001D0")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public NamingStrategy namingStrategy;
		}

		// Token: 0x02000084 RID: 132
		[Token(Token = "0x2000084")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass67_0
		{
			// Token: 0x060002CE RID: 718 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002CE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass67_0()
			{
			}

			// Token: 0x060002CF RID: 719 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60002CF")]
			[Address(RVA = "0x44E670", Offset = "0x44DA70", VA = "0x1044E670")]
			internal string <CreateDynamicContract>b__0(string s)
			{
				return null;
			}

			// Token: 0x040001D1 RID: 465
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001D1")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public NamingStrategy namingStrategy;
		}

		// Token: 0x02000085 RID: 133
		[Token(Token = "0x2000085")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass80_0
		{
			// Token: 0x060002D0 RID: 720 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002D0")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass80_0()
			{
			}

			// Token: 0x060002D1 RID: 721 RVA: 0x00002E80 File Offset: 0x00001080
			[Token(Token = "0x60002D1")]
			[Address(RVA = "0x44EBB0", Offset = "0x44DFB0", VA = "0x1044EBB0")]
			internal bool <CreateShouldSerializeTest>b__0(object o)
			{
				return default(bool);
			}

			// Token: 0x040001D2 RID: 466
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001D2")]
			[Attribute(Name = "NullableAttribute", RVA = "0x302F0", Offset = "0x2F6F0")]
			public MethodCall<object, object> shouldSerializeCall;
		}

		// Token: 0x02000086 RID: 134
		[Token(Token = "0x2000086")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass81_0
		{
			// Token: 0x060002D2 RID: 722 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002D2")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass81_0()
			{
			}

			// Token: 0x060002D3 RID: 723 RVA: 0x00002E98 File Offset: 0x00001098
			[Token(Token = "0x60002D3")]
			[Address(RVA = "0x44ECA0", Offset = "0x44E0A0", VA = "0x1044ECA0")]
			internal bool <SetIsSpecifiedActions>b__0(object o)
			{
				return default(bool);
			}

			// Token: 0x040001D3 RID: 467
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001D3")]
			[Attribute(Name = "NullableAttribute", RVA = "0x303F0", Offset = "0x2F7F0")]
			public Func<object, object> specifiedPropertyGet;
		}
	}
}
