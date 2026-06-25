using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A7 RID: 167
	[Token(Token = "0x20000A7")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class JsonSerializerInternalWriter : JsonSerializerInternalBase
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0x449D60", Offset = "0x449160", VA = "0x10449D60")]
		public JsonSerializerInternalWriter(JsonSerializer serializer)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A4")]
		[Address(RVA = "0x448700", Offset = "0x447B00", VA = "0x10448700")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public void Serialize([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonWriter jsonWriter, object value, Type objectType)
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003A5")]
		[Address(RVA = "0x443E30", Offset = "0x443230", VA = "0x10443E30")]
		private JsonSerializerProxy GetInternalSerializer()
		{
			return null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003A6")]
		[Address(RVA = "0x443D60", Offset = "0x443160", VA = "0x10443D60")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private JsonContract GetContractSafe(object value)
		{
			return null;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x443DD0", Offset = "0x4431D0", VA = "0x10443DD0")]
		private JsonContract GetContract(object value)
		{
			return null;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A8")]
		[Address(RVA = "0x447EB0", Offset = "0x4472B0", VA = "0x10447EB0")]
		private void SerializePrimitive(JsonWriter writer, object value, JsonPrimitiveContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract containerContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A9")]
		[Address(RVA = "0x448250", Offset = "0x447650", VA = "0x10448250")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private void SerializeValue([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonWriter writer, object value, JsonContract valueContract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty)
		{
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0x444CC0", Offset = "0x4440C0", VA = "0x10444CC0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private bool? ResolveIsReference([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonContract contract, JsonProperty property, JsonContainerContract collectionContract, JsonProperty containerProperty)
		{
			return null;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x448CE0", Offset = "0x4480E0", VA = "0x10448CE0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private bool ShouldWriteReference(object value, JsonProperty property, JsonContract valueContract, JsonContainerContract collectionContract, JsonProperty containerProperty)
		{
			return default(bool);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0x448B40", Offset = "0x447F40", VA = "0x10448B40")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private bool ShouldWriteProperty(object memberValue, JsonObjectContract containerContract, [Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonProperty property)
		{
			return default(bool);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0x443A20", Offset = "0x442E20", VA = "0x10443A20")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private bool CheckForCircularReference([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonWriter writer, object value, JsonProperty property, JsonContract contract, JsonContainerContract containerContract, JsonProperty containerProperty)
		{
			return default(bool);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AE")]
		[Address(RVA = "0x449620", Offset = "0x448A20", VA = "0x10449620")]
		private void WriteReference(JsonWriter writer, object value)
		{
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x4445D0", Offset = "0x4439D0", VA = "0x104445D0")]
		private string GetReference(JsonWriter writer, object value)
		{
			return null;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x449090", Offset = "0x448490", VA = "0x10449090")]
		internal static bool TryConvertToString(object value, Type type, [Attribute(Name = "NullableAttribute", RVA = "0x20A30", Offset = "0x1FE30")] [Attribute(Name = "NotNullWhenAttribute", RVA = "0x20A30", Offset = "0x1FE30")] out string s)
		{
			return default(bool);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x4481D0", Offset = "0x4475D0", VA = "0x104481D0")]
		private void SerializeString(JsonWriter writer, object value, JsonStringContract contract)
		{
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x444B90", Offset = "0x443F90", VA = "0x10444B90")]
		private void OnSerializing(JsonWriter writer, JsonContract contract, object value)
		{
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x444A60", Offset = "0x443E60", VA = "0x10444A60")]
		private void OnSerialized(JsonWriter writer, JsonContract contract, object value)
		{
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x4475A0", Offset = "0x4469A0", VA = "0x104475A0")]
		private void SerializeObject(JsonWriter writer, object value, JsonObjectContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x4434E0", Offset = "0x4428E0", VA = "0x104434E0")]
		private bool CalculatePropertyValues(JsonWriter writer, object value, JsonContainerContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, JsonProperty property, [Attribute(Name = "NotNullWhenAttribute", RVA = "0x1CD10", Offset = "0x1C110")] [Attribute(Name = "NullableAttribute", RVA = "0x1CD10", Offset = "0x1C110")] out JsonContract memberContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] out object memberValue)
		{
			return default(bool);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x449170", Offset = "0x448570", VA = "0x10449170")]
		private void WriteObjectStart(JsonWriter writer, object value, JsonContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x444830", Offset = "0x443C30", VA = "0x10444830")]
		private bool HasCreatorParameter([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract contract, JsonProperty property)
		{
			return default(bool);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x4494D0", Offset = "0x4488D0", VA = "0x104494D0")]
		private void WriteReferenceIdProperty(JsonWriter writer, Type type, object value)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x449BE0", Offset = "0x448FE0", VA = "0x10449BE0")]
		private void WriteTypeProperty(JsonWriter writer, Type type)
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x2AB310", Offset = "0x2AA710", VA = "0x102AB310")]
		private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag)
		{
			return default(bool);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x2AB310", Offset = "0x2AA710", VA = "0x102AB310")]
		private bool HasFlag(PreserveReferencesHandling value, PreserveReferencesHandling flag)
		{
			return default(bool);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x2AB310", Offset = "0x2AA710", VA = "0x102AB310")]
		private bool HasFlag(TypeNameHandling value, TypeNameHandling flag)
		{
			return default(bool);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0x444D60", Offset = "0x444160", VA = "0x10444D60")]
		private void SerializeConvertable(JsonWriter writer, JsonConverter converter, object value, JsonContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x446D00", Offset = "0x446100", VA = "0x10446D00")]
		private void SerializeList(JsonWriter writer, IEnumerable values, JsonArrayContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x447100", Offset = "0x446500", VA = "0x10447100")]
		private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x447290", Offset = "0x446690", VA = "0x10447290")]
		private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, int initialDepth, int[] indices)
		{
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x4497A0", Offset = "0x448BA0", VA = "0x104497A0")]
		private bool WriteStartArray(JsonWriter writer, object values, JsonArrayContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract containerContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
			return default(bool);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x446600", Offset = "0x445A00", VA = "0x10446600")]
		private void SerializeISerializable(JsonWriter writer, ISerializable value, JsonISerializableContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x445920", Offset = "0x444D20", VA = "0x10445920")]
		private void SerializeDynamic(JsonWriter writer, IDynamicMetaObjectProvider value, JsonDynamicContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x448AA0", Offset = "0x447EA0", VA = "0x10448AA0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private bool ShouldWriteDynamicProperty(object memberValue)
		{
			return default(bool);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x448E90", Offset = "0x448290", VA = "0x10448E90")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		private bool ShouldWriteType(TypeNameHandling typeNameHandlingFlag, [Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty)
		{
			return default(bool);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x4450B0", Offset = "0x4444B0", VA = "0x104450B0")]
		private void SerializeDictionary(JsonWriter writer, IDictionary values, JsonDictionaryContract contract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty member, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonContainerContract collectionContract, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonProperty containerProperty)
		{
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x443EC0", Offset = "0x4432C0", VA = "0x10443EC0")]
		private string GetPropertyName(JsonWriter writer, object name, JsonContract contract, out bool escape)
		{
			return null;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x444770", Offset = "0x443B70", VA = "0x10444770")]
		private void HandleError(JsonWriter writer, int initialDepth)
		{
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x448940", Offset = "0x447D40", VA = "0x10448940")]
		private bool ShouldSerialize(JsonWriter writer, JsonProperty property, object target)
		{
			return default(bool);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x444900", Offset = "0x443D00", VA = "0x10444900")]
		private bool IsSpecified(JsonWriter writer, JsonProperty property, object target)
		{
			return default(bool);
		}

		// Token: 0x04000258 RID: 600
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000258")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private Type _rootType;

		// Token: 0x04000259 RID: 601
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000259")]
		private int _rootLevel;

		// Token: 0x0400025A RID: 602
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400025A")]
		private readonly List<object> _serializeStack;
	}
}
