using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200043F RID: 1087
	[Token(Token = "0x200043F")]
	internal sealed class WriteObjectInfo
	{
		// Token: 0x06002278 RID: 8824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002278")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal WriteObjectInfo()
		{
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002279")]
		[Address(RVA = "0x35EE40", Offset = "0x35E240", VA = "0x1035EE40")]
		internal void ObjectEnd()
		{
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600227A")]
		[Address(RVA = "0x35EDB0", Offset = "0x35E1B0", VA = "0x1035EDB0")]
		private void InternalInit()
		{
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600227B")]
		[Address(RVA = "0x35EEF0", Offset = "0x35E2F0", VA = "0x1035EEF0")]
		internal static WriteObjectInfo Serialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder)
		{
			return null;
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600227C")]
		[Address(RVA = "0x35E220", Offset = "0x35D620", VA = "0x1035E220")]
		internal void InitSerialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder)
		{
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600227D")]
		[Address(RVA = "0x35EEA0", Offset = "0x35E2A0", VA = "0x1035EEA0")]
		internal static WriteObjectInfo Serialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder)
		{
			return null;
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600227E")]
		[Address(RVA = "0x35DE30", Offset = "0x35D230", VA = "0x1035DE30")]
		internal void InitSerialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder)
		{
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600227F")]
		[Address(RVA = "0x35E9B0", Offset = "0x35DDB0", VA = "0x1035E9B0")]
		private void InitSiWrite()
		{
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002280")]
		[Address(RVA = "0x35D600", Offset = "0x35CA00", VA = "0x1035D600")]
		private static void CheckTypeForwardedFrom(SerObjectInfoCache cache, Type objectType, string binderAssemblyString)
		{
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002281")]
		[Address(RVA = "0x35DD60", Offset = "0x35D160", VA = "0x1035DD60")]
		private void InitNoMembers()
		{
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002282")]
		[Address(RVA = "0x35DA80", Offset = "0x35CE80", VA = "0x1035DA80")]
		private void InitMemberInfo()
		{
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002283")]
		[Address(RVA = "0x35DA60", Offset = "0x35CE60", VA = "0x1035DA60")]
		internal string GetTypeFullName()
		{
			return null;
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002284")]
		[Address(RVA = "0x35D740", Offset = "0x35CB40", VA = "0x1035D740")]
		internal string GetAssemblyString()
		{
			return null;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002285")]
		[Address(RVA = "0x35EE10", Offset = "0x35E210", VA = "0x1035EE10")]
		private void InvokeSerializationBinder(SerializationBinder binder)
		{
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002286")]
		[Address(RVA = "0x35D800", Offset = "0x35CC00", VA = "0x1035D800")]
		internal Type GetMemberType(MemberInfo objMember)
		{
			return null;
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002287")]
		[Address(RVA = "0x35D760", Offset = "0x35CB60", VA = "0x1035D760")]
		internal void GetMemberInfo(out string[] outMemberNames, out Type[] outMemberTypes, out object[] outMemberData)
		{
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002288")]
		[Address(RVA = "0x35D960", Offset = "0x35CD60", VA = "0x1035D960")]
		private static WriteObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit)
		{
			return null;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002289")]
		[Address(RVA = "0x35EE70", Offset = "0x35E270", VA = "0x1035EE70")]
		private static void PutObjectInfo(SerObjectInfoInit serObjectInfoInit, WriteObjectInfo objectInfo)
		{
		}

		// Token: 0x04001428 RID: 5160
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001428")]
		internal int objectInfoId;

		// Token: 0x04001429 RID: 5161
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001429")]
		internal object obj;

		// Token: 0x0400142A RID: 5162
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400142A")]
		internal Type objectType;

		// Token: 0x0400142B RID: 5163
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400142B")]
		internal bool isSi;

		// Token: 0x0400142C RID: 5164
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400142C")]
		internal bool isNamed;

		// Token: 0x0400142D RID: 5165
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400142D")]
		internal bool isTyped;

		// Token: 0x0400142E RID: 5166
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400142E")]
		internal bool isArray;

		// Token: 0x0400142F RID: 5167
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400142F")]
		internal SerializationInfo si;

		// Token: 0x04001430 RID: 5168
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001430")]
		internal SerObjectInfoCache cache;

		// Token: 0x04001431 RID: 5169
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001431")]
		internal object[] memberData;

		// Token: 0x04001432 RID: 5170
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001432")]
		internal ISerializationSurrogate serializationSurrogate;

		// Token: 0x04001433 RID: 5171
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001433")]
		internal StreamingContext context;

		// Token: 0x04001434 RID: 5172
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001434")]
		internal SerObjectInfoInit serObjectInfoInit;

		// Token: 0x04001435 RID: 5173
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001435")]
		internal long objectId;

		// Token: 0x04001436 RID: 5174
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001436")]
		internal long assemId;

		// Token: 0x04001437 RID: 5175
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001437")]
		private string binderTypeName;

		// Token: 0x04001438 RID: 5176
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001438")]
		private string binderAssemblyString;
	}
}
