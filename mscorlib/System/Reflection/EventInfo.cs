using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mono;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of an event and provides access to event metadata.</summary>
	// Token: 0x02000239 RID: 569
	[Token(Token = "0x2000239")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xC870", Offset = "0xBC70")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xC870", Offset = "0xBC70")]
	[ComDefaultInterface(typeof(_EventInfo))]
	[Serializable]
	[StructLayout(0)]
	public abstract class EventInfo : MemberInfo, _EventInfo
	{
		/// <summary>Gets the <see langword="Type" /> object of the underlying event-handler delegate associated with this event.</summary>
		/// <returns>A read-only <see langword="Type" /> object representing the delegate event handler.</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700020A")]
		public virtual Type EventHandlerType
		{
			[Token(Token = "0x60013BB")]
			[Address(RVA = "0xAFF420", Offset = "0xAFE820", VA = "0x10AFF420", Slot = "17")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is an event.</summary>
		/// <returns>A <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is an event.</returns>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x0000EA60 File Offset: 0x0000CC60
		[Token(Token = "0x1700020B")]
		public override MemberTypes MemberType
		{
			[Token(Token = "0x60013BC")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "7")]
			get
			{
				return (MemberTypes)0;
			}
		}

		/// <summary>Initializes a new instance of the <see langword="EventInfo" /> class.</summary>
		// Token: 0x060013BD RID: 5053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013BD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected EventInfo()
		{
		}

		/// <summary>When overridden in a derived class, retrieves the <see langword="MethodInfo" /> object for the <see cref="M:System.Reflection.EventInfo.AddEventHandler(System.Object,System.Delegate)" /> method of the event, specifying whether to return non-public methods.</summary>
		/// <param name="nonPublic">
		///   <see langword="true" /> if non-public methods can be returned; otherwise, <see langword="false" />.</param>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> object representing the method used to add an event handler delegate to the event source.</returns>
		/// <exception cref="T:System.MethodAccessException">
		///   <paramref name="nonPublic" /> is <see langword="true" />, the method used to add an event handler delegate is non-public, and the caller does not have permission to reflect on non-public methods.</exception>
		// Token: 0x060013BE RID: 5054
		[Token(Token = "0x60013BE")]
		[Address(Slot = "18")]
		public abstract MethodInfo GetAddMethod(bool nonPublic);

		/// <summary>When overridden in a derived class, returns the method that is called when the event is raised, specifying whether to return non-public methods.</summary>
		/// <param name="nonPublic">
		///   <see langword="true" /> if non-public methods can be returned; otherwise, <see langword="false" />.</param>
		/// <returns>A <see langword="MethodInfo" /> object that was called when the event was raised.</returns>
		/// <exception cref="T:System.MethodAccessException">
		///   <paramref name="nonPublic" /> is <see langword="true" />, the method used to add an event handler delegate is non-public, and the caller does not have permission to reflect on non-public methods.</exception>
		// Token: 0x060013BF RID: 5055
		[Token(Token = "0x60013BF")]
		[Address(Slot = "19")]
		public abstract MethodInfo GetRaiseMethod(bool nonPublic);

		/// <summary>When overridden in a derived class, retrieves the <see langword="MethodInfo" /> object for removing a method of the event, specifying whether to return non-public methods.</summary>
		/// <param name="nonPublic">
		///   <see langword="true" /> if non-public methods can be returned; otherwise, <see langword="false" />.</param>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> object representing the method used to remove an event handler delegate from the event source.</returns>
		/// <exception cref="T:System.MethodAccessException">
		///   <paramref name="nonPublic" /> is <see langword="true" />, the method used to add an event handler delegate is non-public, and the caller does not have permission to reflect on non-public methods.</exception>
		// Token: 0x060013C0 RID: 5056
		[Token(Token = "0x60013C0")]
		[Address(Slot = "20")]
		public abstract MethodInfo GetRemoveMethod(bool nonPublic);

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013C1 RID: 5057 RVA: 0x0000EA78 File Offset: 0x0000CC78
		[Token(Token = "0x60013C1")]
		[Address(RVA = "0x34FBD0", Offset = "0x34EFD0", VA = "0x1034FBD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060013C2 RID: 5058 RVA: 0x0000EA90 File Offset: 0x0000CC90
		[Token(Token = "0x60013C2")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.EventInfo" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013C3 RID: 5059 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		[Token(Token = "0x60013C3")]
		[Address(RVA = "0x696000", Offset = "0x695400", VA = "0x10696000")]
		public static bool operator ==(EventInfo left, EventInfo right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.EventInfo" /> objects are not equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013C4 RID: 5060 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
		[Token(Token = "0x60013C4")]
		[Address(RVA = "0x696050", Offset = "0x695450", VA = "0x10696050")]
		public static bool operator !=(EventInfo left, EventInfo right)
		{
			return default(bool);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013C5")]
		[Address(RVA = "0xAFF490", Offset = "0xAFE890", VA = "0x10AFF490")]
		private static EventInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle)
		{
			return null;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013C6")]
		[Address(RVA = "0xAFF390", Offset = "0xAFE790", VA = "0x10AFF390")]
		internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType)
		{
			return null;
		}

		// Token: 0x04000B02 RID: 2818
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B02")]
		private EventInfo.AddEventAdapter cached_add_event;

		// Token: 0x0200023A RID: 570
		// (Invoke) Token: 0x060013C8 RID: 5064
		[Token(Token = "0x200023A")]
		private delegate void AddEventAdapter(object _this, Delegate dele);
	}
}
