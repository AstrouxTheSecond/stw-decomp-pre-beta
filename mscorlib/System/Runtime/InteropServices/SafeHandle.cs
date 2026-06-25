using System;
using System.Runtime.ConstrainedExecution;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Represents a wrapper class for operating system handles. This class must be inherited.</summary>
	// Token: 0x0200052F RID: 1327
	[Token(Token = "0x200052F")]
	[StructLayout(0)]
	public abstract class SafeHandle : CriticalFinalizerObject, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.SafeHandle" /> class with the specified invalid handle value.</summary>
		/// <param name="invalidHandleValue">The value of an invalid handle (usually 0 or -1).  Your implementation of <see cref="P:System.Runtime.InteropServices.SafeHandle.IsInvalid" /> should return <see langword="true" /> for this value.</param>
		/// <param name="ownsHandle">
		///   <see langword="true" /> to reliably let <see cref="T:System.Runtime.InteropServices.SafeHandle" /> release the handle during the finalization phase; otherwise, <see langword="false" /> (not recommended).</param>
		/// <exception cref="T:System.TypeLoadException">The derived class resides in an assembly without unmanaged code access permission.</exception>
		// Token: 0x06002701 RID: 9985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002701")]
		[Address(RVA = "0x6A0080", Offset = "0x69F480", VA = "0x106A0080")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		protected SafeHandle(IntPtr invalidHandleValue, bool ownsHandle)
		{
		}

		/// <summary>Frees all resources associated with the handle.</summary>
		// Token: 0x06002702 RID: 9986 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002702")]
		[Address(RVA = "0x69FE80", Offset = "0x69F280", VA = "0x1069FE80", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Sets the handle to the specified pre-existing handle.</summary>
		/// <param name="handle">The pre-existing handle to use.</param>
		// Token: 0x06002703 RID: 9987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002703")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected void SetHandle(IntPtr handle)
		{
		}

		/// <summary>Returns the value of the <see cref="F:System.Runtime.InteropServices.SafeHandle.handle" /> field.</summary>
		/// <returns>An <see langword="IntPtr" /> representing the value of the <see cref="F:System.Runtime.InteropServices.SafeHandle.handle" /> field. If the handle has been marked invalid with <see cref="M:System.Runtime.InteropServices.SafeHandle.SetHandleAsInvalid" />, this method still returns the original handle value, which can be a stale value.</returns>
		// Token: 0x06002704 RID: 9988 RVA: 0x000153D8 File Offset: 0x000135D8
		[Token(Token = "0x6002704")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public IntPtr DangerousGetHandle()
		{
			return 0;
		}

		/// <summary>Gets a value indicating whether the handle is closed.</summary>
		/// <returns>
		///   <see langword="true" /> if the handle is closed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x000153F0 File Offset: 0x000135F0
		[Token(Token = "0x170005B4")]
		public bool IsClosed
		{
			[Token(Token = "0x6002705")]
			[Address(RVA = "0x6A0100", Offset = "0x69F500", VA = "0x106A0100")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>When overridden in a derived class, gets a value indicating whether the handle value is invalid.</summary>
		/// <returns>
		///   <see langword="true" /> if the handle value is invalid; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06002706 RID: 9990
		[Token(Token = "0x170005B5")]
		public abstract bool IsInvalid { [Token(Token = "0x6002706")] [Address(Slot = "5")] [Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")] get; }

		/// <summary>Marks the handle for releasing and freeing resources.</summary>
		// Token: 0x06002707 RID: 9991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002707")]
		[Address(RVA = "0x69CB30", Offset = "0x69BF30", VA = "0x1069CB30")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void Close()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Runtime.InteropServices.SafeHandle" /> class.</summary>
		// Token: 0x06002708 RID: 9992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002708")]
		[Address(RVA = "0x69CB30", Offset = "0x69BF30", VA = "0x1069CB30", Slot = "4")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Runtime.InteropServices.SafeHandle" /> class specifying whether to perform a normal dispose operation.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> for a normal dispose operation; <see langword="false" /> to finalize the handle.</param>
		// Token: 0x06002709 RID: 9993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002709")]
		[Address(RVA = "0x69FDD0", Offset = "0x69F1D0", VA = "0x1069FDD0", Slot = "6")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>When overridden in a derived class, executes the code required to free the handle.</summary>
		/// <returns>
		///   <see langword="true" /> if the handle is released successfully; otherwise, in the event of a catastrophic failure, <see langword="false" />. In this case, it generates a releaseHandleFailed Managed Debugging Assistant.</returns>
		// Token: 0x0600270A RID: 9994
		[Token(Token = "0x600270A")]
		[Address(Slot = "7")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected abstract bool ReleaseHandle();

		/// <summary>Marks a handle as no longer used.</summary>
		// Token: 0x0600270B RID: 9995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600270B")]
		[Address(RVA = "0x69FFF0", Offset = "0x69F3F0", VA = "0x1069FFF0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void SetHandleAsInvalid()
		{
		}

		/// <summary>Manually increments the reference counter on <see cref="T:System.Runtime.InteropServices.SafeHandle" /> instances.</summary>
		/// <param name="success">
		///   <see langword="true" /> if the reference counter was successfully incremented; otherwise, <see langword="false" />.</param>
		// Token: 0x0600270C RID: 9996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600270C")]
		[Address(RVA = "0x69FBB0", Offset = "0x69EFB0", VA = "0x1069FBB0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public void DangerousAddRef(ref bool success)
		{
		}

		/// <summary>Manually decrements the reference counter on a <see cref="T:System.Runtime.InteropServices.SafeHandle" /> instance.</summary>
		// Token: 0x0600270D RID: 9997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600270D")]
		[Address(RVA = "0x69FDB0", Offset = "0x69F1B0", VA = "0x1069FDB0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void DangerousRelease()
		{
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600270E")]
		[Address(RVA = "0x69FF30", Offset = "0x69F330", VA = "0x1069FF30")]
		private void InternalDispose()
		{
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600270F")]
		[Address(RVA = "0x69FFC0", Offset = "0x69F3C0", VA = "0x1069FFC0")]
		private void InternalFinalize()
		{
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002710")]
		[Address(RVA = "0x69FC70", Offset = "0x69F070", VA = "0x1069FC70")]
		private void DangerousReleaseInternal(bool dispose)
		{
		}

		/// <summary>Specifies the handle to be wrapped.</summary>
		// Token: 0x04001722 RID: 5922
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001722")]
		protected IntPtr handle;

		// Token: 0x04001723 RID: 5923
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001723")]
		private int _state;

		// Token: 0x04001724 RID: 5924
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001724")]
		private bool _ownsHandle;

		// Token: 0x04001725 RID: 5925
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4001725")]
		private bool _fullyInitialized;

		// Token: 0x04001726 RID: 5926
		[Token(Token = "0x4001726")]
		private const int RefCount_Mask = 2147483644;

		// Token: 0x04001727 RID: 5927
		[Token(Token = "0x4001727")]
		private const int RefCount_One = 4;
	}
}
