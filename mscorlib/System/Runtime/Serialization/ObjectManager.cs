using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Keeps track of objects as they are deserialized.</summary>
	// Token: 0x020003F9 RID: 1017
	[Token(Token = "0x20003F9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class ObjectManager
	{
		// Token: 0x060020F5 RID: 8437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020F5")]
		[Address(RVA = "0x34E2A0", Offset = "0x34D6A0", VA = "0x1034E2A0")]
		internal ObjectManager(ISurrogateSelector selector, StreamingContext context, bool checkSecurity, bool isCrossAppDomain)
		{
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000141F0 File Offset: 0x000123F0
		[Token(Token = "0x60020F6")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		private bool CanCallGetType(object obj)
		{
			return default(bool);
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060020F8 RID: 8440 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060020F7 RID: 8439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700046D")]
		internal object TopObject
		{
			[Token(Token = "0x60020F8")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x60020F7")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700046E")]
		internal ObjectHolderList SpecialFixupObjects
		{
			[Token(Token = "0x60020F9")]
			[Address(RVA = "0x34E300", Offset = "0x34D700", VA = "0x1034E300")]
			get
			{
				return null;
			}
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020FA")]
		[Address(RVA = "0x34CB10", Offset = "0x34BF10", VA = "0x1034CB10")]
		internal ObjectHolder FindObjectHolder(long objectID)
		{
			return null;
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020FB")]
		[Address(RVA = "0x34CB70", Offset = "0x34BF70", VA = "0x1034CB70")]
		internal ObjectHolder FindOrCreateObjectHolder(long objectID)
		{
			return null;
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020FC")]
		[Address(RVA = "0x34B640", Offset = "0x34AA40", VA = "0x1034B640")]
		private void AddObjectHolder(ObjectHolder holder)
		{
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x00014208 File Offset: 0x00012408
		[Token(Token = "0x60020FD")]
		[Address(RVA = "0x34CE70", Offset = "0x34C270", VA = "0x1034CE70")]
		private bool GetCompletionInfo(FixupHolder fixup, out ObjectHolder holder, out object member, bool bThrowIfMissing)
		{
			return default(bool);
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020FE")]
		[Address(RVA = "0x34CC50", Offset = "0x34C050", VA = "0x1034CC50")]
		private void FixupSpecialObject(ObjectHolder holder)
		{
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00014220 File Offset: 0x00012420
		[Token(Token = "0x60020FF")]
		[Address(RVA = "0x34DFD0", Offset = "0x34D3D0", VA = "0x1034DFD0")]
		private bool ResolveObjectReference(ObjectHolder holder)
		{
			return default(bool);
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x00014238 File Offset: 0x00012438
		[Token(Token = "0x6002100")]
		[Address(RVA = "0x34C690", Offset = "0x34BA90", VA = "0x1034C690")]
		private bool DoValueTypeFixup(FieldInfo memberToFix, ObjectHolder holder, object value)
		{
			return default(bool);
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002101")]
		[Address(RVA = "0x34BB70", Offset = "0x34AF70", VA = "0x1034BB70")]
		internal void CompleteObject(ObjectHolder holder, bool bObjectFullyComplete)
		{
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002102")]
		[Address(RVA = "0x34C510", Offset = "0x34B910", VA = "0x1034C510")]
		private void DoNewlyRegisteredObjectFixups(ObjectHolder holder)
		{
		}

		/// <summary>Returns the object with the specified object ID.</summary>
		/// <param name="objectID">The ID of the requested object.</param>
		/// <returns>The object with the specified object ID if it has been previously stored or <see langword="null" /> if no such object has been registered.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="objectID" /> parameter is less than or equal to zero.</exception>
		// Token: 0x06002103 RID: 8451 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002103")]
		[Address(RVA = "0x34D200", Offset = "0x34C600", VA = "0x1034D200", Slot = "4")]
		public virtual object GetObject(long objectID)
		{
			return null;
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002104")]
		[Address(RVA = "0x34DED0", Offset = "0x34D2D0", VA = "0x1034DED0")]
		internal void RegisterString(string obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member)
		{
		}

		/// <summary>Registers a member of an array contained in an object while it is deserialized, associating it with <paramref name="objectID" />, and recording the <see cref="T:System.Runtime.Serialization.SerializationInfo" />.</summary>
		/// <param name="obj">The object to register.</param>
		/// <param name="objectID">The ID of the object to register.</param>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> used if <paramref name="obj" /> implements <see cref="T:System.Runtime.Serialization.ISerializable" /> or has a <see cref="T:System.Runtime.Serialization.ISerializationSurrogate" />. <paramref name="info" /> will be completed with any required fixup information and then passed to the required object when that object is completed.</param>
		/// <param name="idOfContainingObj">The ID of the object that contains <paramref name="obj" />. This parameter is required only if <paramref name="obj" /> is a value type.</param>
		/// <param name="member">The field in the containing object where <paramref name="obj" /> exists. This parameter has meaning only if <paramref name="obj" /> is a value type.</param>
		/// <param name="arrayIndex">If <paramref name="obj" /> is a <see cref="T:System.ValueType" /> and a member of an array, <paramref name="arrayIndex" /> contains the index within that array where <paramref name="obj" /> exists. <paramref name="arrayIndex" /> is ignored if <paramref name="obj" /> is not both a <see cref="T:System.ValueType" /> and a member of an array.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="objectID" /> parameter is less than or equal to zero.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <paramref name="objectID" /> has already been registered for an object other than <paramref name="obj" />, or <paramref name="member" /> is not a <see cref="T:System.Reflection.FieldInfo" /> and <paramref name="member" /> isn't <see langword="null" />.</exception>
		// Token: 0x06002105 RID: 8453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002105")]
		[Address(RVA = "0x34DA30", Offset = "0x34CE30", VA = "0x1034DA30")]
		public void RegisterObject(object obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member, int[] arrayIndex)
		{
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002106")]
		[Address(RVA = "0x34B880", Offset = "0x34AC80", VA = "0x1034B880")]
		internal void CompleteISerializableObject(object obj, SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002107")]
		[Address(RVA = "0x34D120", Offset = "0x34C520", VA = "0x1034D120")]
		internal static RuntimeConstructorInfo GetConstructor(RuntimeType t)
		{
			return null;
		}

		/// <summary>Performs all the recorded fixups.</summary>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A fixup was not successfully completed.</exception>
		// Token: 0x06002108 RID: 8456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002108")]
		[Address(RVA = "0x34C1C0", Offset = "0x34B5C0", VA = "0x1034C1C0", Slot = "5")]
		public virtual void DoFixups()
		{
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002109")]
		[Address(RVA = "0x34D7C0", Offset = "0x34CBC0", VA = "0x1034D7C0")]
		private void RegisterFixup(FixupHolder fixup, long objectToBeFixed, long objectRequired)
		{
		}

		/// <summary>Records a fixup for a member of an object, to be executed later.</summary>
		/// <param name="objectToBeFixed">The ID of the object that needs the reference to the <paramref name="objectRequired" /> object.</param>
		/// <param name="member">The member of <paramref name="objectToBeFixed" /> where the fixup will be performed.</param>
		/// <param name="objectRequired">The ID of the object required by <paramref name="objectToBeFixed" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="objectToBeFixed" /> or <paramref name="objectRequired" /> parameter is less than or equal to zero.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="member" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600210A RID: 8458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600210A")]
		[Address(RVA = "0x34D5F0", Offset = "0x34C9F0", VA = "0x1034D5F0", Slot = "6")]
		public virtual void RecordFixup(long objectToBeFixed, MemberInfo member, long objectRequired)
		{
		}

		/// <summary>Records a fixup for an object member, to be executed later.</summary>
		/// <param name="objectToBeFixed">The ID of the object that needs the reference to <paramref name="objectRequired" />.</param>
		/// <param name="memberName">The member name of <paramref name="objectToBeFixed" /> where the fixup will be performed.</param>
		/// <param name="objectRequired">The ID of the object required by <paramref name="objectToBeFixed" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="objectToBeFixed" /> or <paramref name="objectRequired" /> parameter is less than or equal to zero.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="memberName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600210B RID: 8459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600210B")]
		[Address(RVA = "0x34D500", Offset = "0x34C900", VA = "0x1034D500", Slot = "7")]
		public virtual void RecordDelayedFixup(long objectToBeFixed, string memberName, long objectRequired)
		{
		}

		/// <summary>Records fixups for the specified elements in an array, to be executed later.</summary>
		/// <param name="arrayToBeFixed">The ID of the array used to record a fixup.</param>
		/// <param name="indices">The indexes within the multidimensional array that a fixup is requested for.</param>
		/// <param name="objectRequired">The ID of the object the array elements will point to after fixup is completed.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="arrayToBeFixed" /> or <paramref name="objectRequired" /> parameter is less than or equal to zero.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="indices" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600210C RID: 8460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600210C")]
		[Address(RVA = "0x34D410", Offset = "0x34C810", VA = "0x1034D410", Slot = "8")]
		public virtual void RecordArrayElementFixup(long arrayToBeFixed, int[] indices, long objectRequired)
		{
		}

		/// <summary>Raises the deserialization event to any registered object that implements <see cref="T:System.Runtime.Serialization.IDeserializationCallback" />.</summary>
		// Token: 0x0600210D RID: 8461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600210D")]
		[Address(RVA = "0x34D2B0", Offset = "0x34C6B0", VA = "0x1034D2B0", Slot = "9")]
		public virtual void RaiseDeserializationEvent()
		{
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600210E")]
		[Address(RVA = "0x34B790", Offset = "0x34AB90", VA = "0x1034B790", Slot = "10")]
		internal virtual void AddOnDeserialization(DeserializationEventHandler handler)
		{
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600210F")]
		[Address(RVA = "0x34B7F0", Offset = "0x34ABF0", VA = "0x1034B7F0", Slot = "11")]
		internal virtual void AddOnDeserialized(object obj)
		{
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002110")]
		[Address(RVA = "0x34D2F0", Offset = "0x34C6F0", VA = "0x1034D2F0", Slot = "12")]
		internal virtual void RaiseOnDeserializedEvent(object obj)
		{
		}

		/// <summary>Invokes the method marked with the <see cref="T:System.Runtime.Serialization.OnDeserializingAttribute" />.</summary>
		/// <param name="obj">The instance of the type that contains the method to be invoked.</param>
		// Token: 0x06002111 RID: 8465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002111")]
		[Address(RVA = "0x34D380", Offset = "0x34C780", VA = "0x1034D380")]
		public void RaiseOnDeserializingEvent(object obj)
		{
		}

		// Token: 0x04001291 RID: 4753
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001291")]
		private DeserializationEventHandler m_onDeserializationHandler;

		// Token: 0x04001292 RID: 4754
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001292")]
		private SerializationEventHandler m_onDeserializedHandler;

		// Token: 0x04001293 RID: 4755
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001293")]
		internal ObjectHolder[] m_objects;

		// Token: 0x04001294 RID: 4756
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001294")]
		internal object m_topObject;

		// Token: 0x04001295 RID: 4757
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001295")]
		internal ObjectHolderList m_specialFixupObjects;

		// Token: 0x04001296 RID: 4758
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001296")]
		internal long m_fixupCount;

		// Token: 0x04001297 RID: 4759
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001297")]
		internal ISurrogateSelector m_selector;

		// Token: 0x04001298 RID: 4760
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001298")]
		internal StreamingContext m_context;
	}
}
