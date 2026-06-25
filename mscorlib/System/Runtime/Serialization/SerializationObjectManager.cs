using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Manages serialization processes at run time. This class cannot be inherited.</summary>
	// Token: 0x02000411 RID: 1041
	[Token(Token = "0x2000411")]
	public sealed class SerializationObjectManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.SerializationObjectManager" /> class.</summary>
		/// <param name="context">An instance of the <see cref="T:System.Runtime.Serialization.StreamingContext" /> class that contains information about the current serialization operation.</param>
		// Token: 0x060021B8 RID: 8632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021B8")]
		[Address(RVA = "0x35CA50", Offset = "0x35BE50", VA = "0x1035CA50")]
		public SerializationObjectManager(StreamingContext context)
		{
		}

		/// <summary>Registers the object upon which events will be raised.</summary>
		/// <param name="obj">The object to register.</param>
		// Token: 0x060021B9 RID: 8633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021B9")]
		[Address(RVA = "0x35C8E0", Offset = "0x35BCE0", VA = "0x1035C8E0")]
		public void RegisterObject(object obj)
		{
		}

		/// <summary>Invokes the OnSerializing callback event if the type of the object has one; and registers the object for raising the OnSerialized event if the type of the object has one.</summary>
		// Token: 0x060021BA RID: 8634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021BA")]
		[Address(RVA = "0x35C8C0", Offset = "0x35BCC0", VA = "0x1035C8C0")]
		public void RaiseOnSerializedEvent()
		{
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021BB")]
		[Address(RVA = "0x35C830", Offset = "0x35BC30", VA = "0x1035C830")]
		private void AddOnSerialized(object obj)
		{
		}

		// Token: 0x040012E0 RID: 4832
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012E0")]
		private Hashtable m_objectSeenTable;

		// Token: 0x040012E1 RID: 4833
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012E1")]
		private SerializationEventHandler m_onSerializedHandler;

		// Token: 0x040012E2 RID: 4834
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012E2")]
		private StreamingContext m_context;
	}
}
