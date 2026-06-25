using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x02000403 RID: 1027
	[Token(Token = "0x2000403")]
	[Serializable]
	internal sealed class SafeSerializationManager : IObjectReference, ISerializable
	{
		// Token: 0x06002158 RID: 8536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002158")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal SafeSerializationManager()
		{
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002159")]
		[Address(RVA = "0x358300", Offset = "0x357700", VA = "0x10358300")]
		private SafeSerializationManager(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x00014460 File Offset: 0x00012660
		[Token(Token = "0x1700048B")]
		internal bool IsActive
		{
			[Token(Token = "0x600215A")]
			[Address(RVA = "0x3585C0", Offset = "0x3579C0", VA = "0x103585C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600215B")]
		[Address(RVA = "0x357C10", Offset = "0x357010", VA = "0x10357C10")]
		internal void CompleteSerialization(object serializedObject, SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600215C")]
		[Address(RVA = "0x357970", Offset = "0x356D70", VA = "0x10357970")]
		internal void CompleteDeserialization(object deserializedObject)
		{
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600215D")]
		[Address(RVA = "0x358210", Offset = "0x357610", VA = "0x10358210", Slot = "5")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600215E")]
		[Address(RVA = "0x357FB0", Offset = "0x3573B0", VA = "0x10357FB0", Slot = "4")]
		object IObjectReference.GetRealObject(StreamingContext context)
		{
			return null;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600215F")]
		[Address(RVA = "0x357F20", Offset = "0x357320", VA = "0x10357F20")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
		}

		// Token: 0x040012B9 RID: 4793
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012B9")]
		private IList<object> m_serializedStates;

		// Token: 0x040012BA RID: 4794
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012BA")]
		private SerializationInfo m_savedSerializationInfo;

		// Token: 0x040012BB RID: 4795
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012BB")]
		private object m_realObject;

		// Token: 0x040012BC RID: 4796
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012BC")]
		private RuntimeType m_realType;

		// Token: 0x040012BD RID: 4797
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40012BD")]
		[CompilerGenerated]
		private EventHandler<SafeSerializationEventArgs> SerializeObjectState;

		// Token: 0x040012BE RID: 4798
		[Token(Token = "0x40012BE")]
		private const string RealTypeSerializationName = "CLR_SafeSerializationManager_RealType";
	}
}
