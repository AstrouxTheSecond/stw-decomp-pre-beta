using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a multicast delegate; that is, a delegate that can have more than one element in its invocation list.</summary>
	// Token: 0x0200017D RID: 381
	[Token(Token = "0x200017D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	[StructLayout(0)]
	public abstract class MulticastDelegate : Delegate
	{
		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with all the data needed to serialize this instance.</summary>
		/// <param name="info">An object that holds all the data needed to serialize or deserialize this instance.</param>
		/// <param name="context">(Reserved) The location where serialized data is stored and retrieved.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.MemberAccessException">Cannot create an instance of an abstract class, or this member was invoked with a late-binding mechanism.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A serialization error occurred.</exception>
		// Token: 0x06000E83 RID: 3715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E83")]
		[Address(RVA = "0x834B60", Offset = "0x833F60", VA = "0x10834B60", Slot = "8")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Determines whether this multicast delegate and the specified object are equal.</summary>
		/// <param name="obj">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> and this instance have the same invocation lists; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.MemberAccessException">Cannot create an instance of an abstract class, or this member was invoked with a late-binding mechanism.</exception>
		// Token: 0x06000E84 RID: 3716 RVA: 0x0000C108 File Offset: 0x0000A308
		[Token(Token = "0x6000E84")]
		[Address(RVA = "0x834920", Offset = "0x833D20", VA = "0x10834920", Slot = "0")]
		public sealed override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		/// <exception cref="T:System.MemberAccessException">Cannot create an instance of an abstract class, or this member was invoked with a late-binding mechanism.</exception>
		// Token: 0x06000E85 RID: 3717 RVA: 0x0000C120 File Offset: 0x0000A320
		[Token(Token = "0x6000E85")]
		[Address(RVA = "0x834A40", Offset = "0x833E40", VA = "0x10834A40", Slot = "2")]
		public sealed override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a static method represented by the current <see cref="T:System.MulticastDelegate" />.</summary>
		/// <returns>A static method represented by the current <see cref="T:System.MulticastDelegate" />.</returns>
		// Token: 0x06000E86 RID: 3718 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E86")]
		[Address(RVA = "0x834B10", Offset = "0x833F10", VA = "0x10834B10", Slot = "7")]
		protected override MethodInfo GetMethodImpl()
		{
			return null;
		}

		/// <summary>Returns the invocation list of this multicast delegate, in invocation order.</summary>
		/// <returns>An array of delegates whose invocation lists collectively match the invocation list of this instance.</returns>
		/// <exception cref="T:System.MemberAccessException">Cannot create an instance of an abstract class, or this member was invoked with a late-binding mechanism.</exception>
		// Token: 0x06000E87 RID: 3719 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E87")]
		[Address(RVA = "0x834A50", Offset = "0x833E50", VA = "0x10834A50", Slot = "9")]
		public sealed override Delegate[] GetInvocationList()
		{
			return null;
		}

		/// <summary>Combines this <see cref="T:System.Delegate" /> with the specified <see cref="T:System.Delegate" /> to form a new delegate.</summary>
		/// <param name="follow">The delegate to combine with this delegate.</param>
		/// <returns>A delegate that is the new root of the <see cref="T:System.MulticastDelegate" /> invocation list.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="follow" /> does not have the same type as this instance.</exception>
		/// <exception cref="T:System.MemberAccessException">Cannot create an instance of an abstract class, or this member was invoked with a late-binding mechanism.</exception>
		// Token: 0x06000E88 RID: 3720 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E88")]
		[Address(RVA = "0x834650", Offset = "0x833A50", VA = "0x10834650", Slot = "10")]
		protected sealed override Delegate CombineImpl(Delegate follow)
		{
			return null;
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0000C138 File Offset: 0x0000A338
		[Token(Token = "0x6000E89")]
		[Address(RVA = "0x834B80", Offset = "0x833F80", VA = "0x10834B80")]
		private int LastIndexOf(Delegate[] haystack, Delegate[] needle)
		{
			return 0;
		}

		/// <summary>Removes an element from the invocation list of this <see cref="T:System.MulticastDelegate" /> that is equal to the specified delegate.</summary>
		/// <param name="value">The delegate to search for in the invocation list.</param>
		/// <returns>If <paramref name="value" /> is found in the invocation list for this instance, then a new <see cref="T:System.Delegate" /> without <paramref name="value" /> in its invocation list; otherwise, this instance with its original invocation list.</returns>
		/// <exception cref="T:System.MemberAccessException">Cannot create an instance of an abstract class, or this member was invoked with a late-binding mechanism.</exception>
		// Token: 0x06000E8A RID: 3722 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E8A")]
		[Address(RVA = "0x834C80", Offset = "0x834080", VA = "0x10834C80", Slot = "11")]
		protected sealed override Delegate RemoveImpl(Delegate value)
		{
			return null;
		}

		// Token: 0x0400061B RID: 1563
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400061B")]
		private Delegate[] delegates;
	}
}
