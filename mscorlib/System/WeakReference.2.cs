using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a typed weak reference, which references an object while still allowing that object to be reclaimed by garbage collection.</summary>
	/// <typeparam name="T">The type of the object referenced.</typeparam>
	// Token: 0x020001AA RID: 426
	[Token(Token = "0x20001AA")]
	[Serializable]
	public sealed class WeakReference<T> : ISerializable where T : class
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.WeakReference`1" /> class that references the specified object.</summary>
		/// <param name="target">The object to reference, or <see langword="null" />.</param>
		// Token: 0x06000FC9 RID: 4041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FC9")]
		[Address(RVA = "0x95D180", Offset = "0x95C580", VA = "0x1095D180")]
		public WeakReference(T target)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.WeakReference`1" /> class that references the specified object and uses the specified resurrection tracking.</summary>
		/// <param name="target">The object to reference, or <see langword="null" />.</param>
		/// <param name="trackResurrection">
		///   <see langword="true" /> to track the object after finalization; <see langword="false" /> to track the object only until finalization.</param>
		// Token: 0x06000FCA RID: 4042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCA")]
		[Address(RVA = "0x95D1B0", Offset = "0x95C5B0", VA = "0x1095D1B0")]
		public WeakReference(T target, bool trackResurrection)
		{
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCB")]
		[Address(RVA = "0x95D090", Offset = "0x95C490", VA = "0x1095D090")]
		private WeakReference(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with all the data necessary to serialize the current <see cref="T:System.WeakReference`1" /> object.</summary>
		/// <param name="info">An object that holds all the data necessary to serialize or deserialize the current <see cref="T:System.WeakReference`1" /> object.</param>
		/// <param name="context">The location where serialized data is stored and retrieved.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000FCC RID: 4044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCC")]
		[Address(RVA = "0x95CF20", Offset = "0x95C320", VA = "0x1095CF20", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Tries to retrieve the target object that is referenced by the current <see cref="T:System.WeakReference`1" /> object.</summary>
		/// <param name="target">When this method returns, contains the target object, if it is available. This parameter is treated as uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the target was retrieved; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000FCD RID: 4045 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		[Token(Token = "0x6000FCD")]
		[Address(RVA = "0x95CFD0", Offset = "0x95C3D0", VA = "0x1095CFD0")]
		public bool TryGetTarget(out T target)
		{
			return default(bool);
		}

		/// <summary>Discards the reference to the target that is represented by the current <see cref="T:System.WeakReference`1" /> object.</summary>
		// Token: 0x06000FCE RID: 4046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCE")]
		[Address(RVA = "0x95CE80", Offset = "0x95C280", VA = "0x1095CE80", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x04000888 RID: 2184
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000888")]
		private GCHandle handle;

		// Token: 0x04000889 RID: 2185
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000889")]
		private bool trackResurrection;
	}
}
