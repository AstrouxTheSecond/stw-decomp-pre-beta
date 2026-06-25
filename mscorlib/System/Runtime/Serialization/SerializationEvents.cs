using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x0200040A RID: 1034
	[Token(Token = "0x200040A")]
	internal class SerializationEvents
	{
		// Token: 0x06002168 RID: 8552 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002168")]
		[Address(RVA = "0x359470", Offset = "0x358870", VA = "0x10359470")]
		private List<MethodInfo> GetMethodsWithAttribute(Type attribute, Type t)
		{
			return null;
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002169")]
		[Address(RVA = "0x359C10", Offset = "0x359010", VA = "0x10359C10")]
		internal SerializationEvents(Type t)
		{
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x00014478 File Offset: 0x00012678
		[Token(Token = "0x1700048D")]
		internal bool HasOnSerializingEvents
		{
			[Token(Token = "0x600216A")]
			[Address(RVA = "0x359CE0", Offset = "0x3590E0", VA = "0x10359CE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600216B")]
		[Address(RVA = "0x359A00", Offset = "0x358E00", VA = "0x10359A00")]
		internal void InvokeOnSerializing(object obj, StreamingContext context)
		{
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600216C")]
		[Address(RVA = "0x3597F0", Offset = "0x358BF0", VA = "0x103597F0")]
		internal void InvokeOnDeserializing(object obj, StreamingContext context)
		{
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600216D")]
		[Address(RVA = "0x3595E0", Offset = "0x3589E0", VA = "0x103595E0")]
		internal void InvokeOnDeserialized(object obj, StreamingContext context)
		{
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600216E")]
		[Address(RVA = "0x359280", Offset = "0x358680", VA = "0x10359280")]
		internal SerializationEventHandler AddOnSerialized(object obj, SerializationEventHandler handler)
		{
			return null;
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600216F")]
		[Address(RVA = "0x359090", Offset = "0x358490", VA = "0x10359090")]
		internal SerializationEventHandler AddOnDeserialized(object obj, SerializationEventHandler handler)
		{
			return null;
		}

		// Token: 0x040012C0 RID: 4800
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012C0")]
		private List<MethodInfo> m_OnSerializingMethods;

		// Token: 0x040012C1 RID: 4801
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012C1")]
		private List<MethodInfo> m_OnSerializedMethods;

		// Token: 0x040012C2 RID: 4802
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012C2")]
		private List<MethodInfo> m_OnDeserializingMethods;

		// Token: 0x040012C3 RID: 4803
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012C3")]
		private List<MethodInfo> m_OnDeserializedMethods;
	}
}
