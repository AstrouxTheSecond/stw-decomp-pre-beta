using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a weak reference, which references an object while still allowing that object to be reclaimed by garbage collection.</summary>
	// Token: 0x020001A9 RID: 425
	[Token(Token = "0x20001A9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class WeakReference : ISerializable
	{
		// Token: 0x06000FBE RID: 4030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FBE")]
		[Address(RVA = "0xFFB980", Offset = "0xFFAD80", VA = "0x10FFB980")]
		private void AllocateHandle(object target)
		{
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FBF")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected WeakReference()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.WeakReference" /> class, referencing the specified object.</summary>
		/// <param name="target">The object to track or <see langword="null" />.</param>
		// Token: 0x06000FC0 RID: 4032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FC0")]
		[Address(RVA = "0xFFBBA0", Offset = "0xFFAFA0", VA = "0x10FFBBA0")]
		public WeakReference(object target)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.WeakReference" /> class, referencing the specified object and using the specified resurrection tracking.</summary>
		/// <param name="target">An object to track.</param>
		/// <param name="trackResurrection">Indicates when to stop tracking the object. If <see langword="true" />, the object is tracked after finalization; if <see langword="false" />, the object is only tracked until finalization.</param>
		// Token: 0x06000FC1 RID: 4033 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FC1")]
		[Address(RVA = "0xFFBBD0", Offset = "0xFFAFD0", VA = "0x10FFBBD0")]
		public WeakReference(object target, bool trackResurrection)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.WeakReference" /> class, using deserialized data from the specified serialization and stream objects.</summary>
		/// <param name="info">An object that holds all the data needed to serialize or deserialize the current <see cref="T:System.WeakReference" /> object.</param>
		/// <param name="context">(Reserved) Describes the source and destination of the serialized stream specified by <paramref name="info" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000FC2 RID: 4034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FC2")]
		[Address(RVA = "0xFFBC00", Offset = "0xFFB000", VA = "0x10FFBC00")]
		protected WeakReference(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets an indication whether the object referenced by the current <see cref="T:System.WeakReference" /> object has been garbage collected.</summary>
		/// <returns>
		///   <see langword="true" /> if the object referenced by the current <see cref="T:System.WeakReference" /> object has not been garbage collected and is still accessible; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0000CA98 File Offset: 0x0000AC98
		[Token(Token = "0x17000179")]
		public virtual bool IsAlive
		{
			[Token(Token = "0x6000FC3")]
			[Address(RVA = "0xFFBCF0", Offset = "0xFFB0F0", VA = "0x10FFBCF0", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the object (the target) referenced by the current <see cref="T:System.WeakReference" /> object.</summary>
		/// <returns>
		///   <see langword="null" /> if the object referenced by the current <see cref="T:System.WeakReference" /> object has been garbage collected; otherwise, a reference to the object referenced by the current <see cref="T:System.WeakReference" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The reference to the target object is invalid. This exception can be thrown while setting this property if the value is a null reference or if the object has been finalized during the set operation.</exception>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017A")]
		public virtual object Target
		{
			[Token(Token = "0x6000FC4")]
			[Address(RVA = "0xFFBD20", Offset = "0xFFB120", VA = "0x10FFBD20", Slot = "6")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FC5")]
			[Address(RVA = "0xFFBD50", Offset = "0xFFB150", VA = "0x10FFBD50", Slot = "7")]
			set
			{
			}
		}

		/// <summary>Gets an indication whether the object referenced by the current <see cref="T:System.WeakReference" /> object is tracked after it is finalized.</summary>
		/// <returns>
		///   <see langword="true" /> if the object the current <see cref="T:System.WeakReference" /> object refers to is tracked after finalization; or <see langword="false" /> if the object is only tracked until finalization.</returns>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
		[Token(Token = "0x1700017B")]
		public virtual bool TrackResurrection
		{
			[Token(Token = "0x6000FC6")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Discards the reference to the target represented by the current <see cref="T:System.WeakReference" /> object.</summary>
		// Token: 0x06000FC7 RID: 4039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FC7")]
		[Address(RVA = "0xFFB9B0", Offset = "0xFFADB0", VA = "0x10FFB9B0", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with all the data needed to serialize the current <see cref="T:System.WeakReference" /> object.</summary>
		/// <param name="info">An object that holds all the data needed to serialize or deserialize the current <see cref="T:System.WeakReference" /> object.</param>
		/// <param name="context">(Reserved) The location where serialized data is stored and retrieved.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000FC8 RID: 4040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FC8")]
		[Address(RVA = "0xFFBA60", Offset = "0xFFAE60", VA = "0x10FFBA60", Slot = "9")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000886 RID: 2182
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000886")]
		private bool isLongReference;

		// Token: 0x04000887 RID: 2183
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000887")]
		private GCHandle gcHandle;
	}
}
