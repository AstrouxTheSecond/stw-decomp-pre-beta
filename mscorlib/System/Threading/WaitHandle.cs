using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Microsoft.Win32.SafeHandles;

namespace System.Threading
{
	/// <summary>Encapsulates operating system-specific objects that wait for exclusive access to shared resources.</summary>
	// Token: 0x02000337 RID: 823
	[Token(Token = "0x2000337")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public abstract class WaitHandle : MarshalByRefObject, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.WaitHandle" /> class.</summary>
		// Token: 0x06001CA8 RID: 7336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CA8")]
		[Address(RVA = "0x9E9B50", Offset = "0x9E8F50", VA = "0x109E9B50")]
		protected WaitHandle()
		{
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CA9")]
		[Address(RVA = "0x9E8EA0", Offset = "0x9E82A0", VA = "0x109E8EA0")]
		private void Init()
		{
		}

		/// <summary>Gets or sets the native operating system handle.</summary>
		/// <returns>An <see langword="IntPtr" /> representing the native operating system handle. The default is the value of the <see cref="F:System.Threading.WaitHandle.InvalidHandle" /> field.</returns>
		// Token: 0x170003E8 RID: 1000
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E8")]
		[Obsolete]
		public virtual IntPtr Handle
		{
			[Token(Token = "0x6001CAA")]
			[Address(RVA = "0x9E9C60", Offset = "0x9E9060", VA = "0x109E9C60", Slot = "7")]
			set
			{
			}
		}

		/// <summary>Gets or sets the native operating system handle.</summary>
		/// <returns>A <see cref="T:Microsoft.Win32.SafeHandles.SafeWaitHandle" /> representing the native operating system handle.</returns>
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003E9")]
		public SafeWaitHandle SafeWaitHandle
		{
			[Token(Token = "0x6001CAB")]
			[Address(RVA = "0x9E9BC0", Offset = "0x9E8FC0", VA = "0x109E9BC0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CAC")]
		[Address(RVA = "0x9E8FF0", Offset = "0x9E83F0", VA = "0x109E8FF0")]
		internal void SetHandleInternal(SafeWaitHandle handle)
		{
		}

		/// <summary>Blocks the current thread until the current <see cref="T:System.Threading.WaitHandle" /> receives a signal, using a 32-bit signed integer to specify the time interval and specifying whether to exit the synchronization domain before the wait.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="F:System.Threading.Timeout.Infinite" /> (-1) to wait indefinitely.</param>
		/// <param name="exitContext">
		///   <see langword="true" /> to exit the synchronization domain for the context before the wait (if in a synchronized context), and reacquire it afterward; otherwise, <see langword="false" />.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance receives a signal; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite time-out.</exception>
		/// <exception cref="T:System.Threading.AbandonedMutexException">The wait completed because a thread exited without releasing a mutex. This exception is not thrown on Windows 98 or Windows Millennium Edition.</exception>
		/// <exception cref="T:System.InvalidOperationException">The current instance is a transparent proxy for a <see cref="T:System.Threading.WaitHandle" /> in another application domain.</exception>
		// Token: 0x06001CAD RID: 7341 RVA: 0x00012A80 File Offset: 0x00010C80
		[Token(Token = "0x6001CAD")]
		[Address(RVA = "0x9E9810", Offset = "0x9E8C10", VA = "0x109E9810", Slot = "8")]
		public virtual bool WaitOne(int millisecondsTimeout, bool exitContext)
		{
			return default(bool);
		}

		/// <summary>Blocks the current thread until the current <see cref="T:System.Threading.WaitHandle" /> receives a signal.</summary>
		/// <returns>
		///   <see langword="true" /> if the current instance receives a signal. If the current instance is never signaled, <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> never returns.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		/// <exception cref="T:System.Threading.AbandonedMutexException">The wait completed because a thread exited without releasing a mutex. This exception is not thrown on Windows 98 or Windows Millennium Edition.</exception>
		/// <exception cref="T:System.InvalidOperationException">The current instance is a transparent proxy for a <see cref="T:System.Threading.WaitHandle" /> in another application domain.</exception>
		// Token: 0x06001CAE RID: 7342 RVA: 0x00012A98 File Offset: 0x00010C98
		[Token(Token = "0x6001CAE")]
		[Address(RVA = "0x9E9AD0", Offset = "0x9E8ED0", VA = "0x109E9AD0", Slot = "9")]
		public virtual bool WaitOne()
		{
			return default(bool);
		}

		/// <summary>Blocks the current thread until the current <see cref="T:System.Threading.WaitHandle" /> receives a signal, using a 32-bit signed integer to specify the time interval in milliseconds.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="F:System.Threading.Timeout.Infinite" /> (-1) to wait indefinitely.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance receives a signal; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite time-out.</exception>
		/// <exception cref="T:System.Threading.AbandonedMutexException">The wait completed because a thread exited without releasing a mutex. This exception is not thrown on Windows 98 or Windows Millennium Edition.</exception>
		/// <exception cref="T:System.InvalidOperationException">The current instance is a transparent proxy for a <see cref="T:System.Threading.WaitHandle" /> in another application domain.</exception>
		// Token: 0x06001CAF RID: 7343 RVA: 0x00012AB0 File Offset: 0x00010CB0
		[Token(Token = "0x6001CAF")]
		[Address(RVA = "0x850ED0", Offset = "0x8502D0", VA = "0x10850ED0", Slot = "10")]
		public virtual bool WaitOne(int millisecondsTimeout)
		{
			return default(bool);
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00012AC8 File Offset: 0x00010CC8
		[Token(Token = "0x6001CB0")]
		[Address(RVA = "0x9E99A0", Offset = "0x9E8DA0", VA = "0x109E99A0")]
		private bool WaitOne(long timeout, bool exitContext)
		{
			return default(bool);
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00012AE0 File Offset: 0x00010CE0
		[Token(Token = "0x6001CB1")]
		[Address(RVA = "0x9E8F10", Offset = "0x9E8310", VA = "0x109E8F10")]
		internal static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext)
		{
			return default(bool);
		}

		/// <summary>Waits for any of the elements in the specified array to receive a signal, using a 32-bit signed integer to specify the time interval, and specifying whether to exit the synchronization domain before the wait.</summary>
		/// <param name="waitHandles">A <see langword="WaitHandle" /> array containing the objects for which the current instance will wait.</param>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="F:System.Threading.Timeout.Infinite" /> (-1) to wait indefinitely.</param>
		/// <param name="exitContext">
		///   <see langword="true" /> to exit the synchronization domain for the context before the wait (if in a synchronized context), and reacquire it afterward; otherwise, <see langword="false" />.</param>
		/// <returns>The array index of the object that satisfied the wait, or <see cref="F:System.Threading.WaitHandle.WaitTimeout" /> if no object satisfied the wait and a time interval equivalent to <paramref name="millisecondsTimeout" /> has passed.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="waitHandles" /> parameter is <see langword="null" />.  
		///  -or-  
		///  One or more of the objects in the <paramref name="waitHandles" /> array is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The number of objects in <paramref name="waitHandles" /> is greater than the system permits.</exception>
		/// <exception cref="T:System.ApplicationException">
		///   <paramref name="waitHandles" /> is an array with no elements, and the .NET Framework version is 1.0 or 1.1.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite time-out.</exception>
		/// <exception cref="T:System.Threading.AbandonedMutexException">The wait completed because a thread exited without releasing a mutex. This exception is not thrown on Windows 98 or Windows Millennium Edition.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="waitHandles" /> is an array with no elements, and the .NET Framework version is 2.0 or later.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="waitHandles" /> array contains a transparent proxy for a <see cref="T:System.Threading.WaitHandle" /> in another application domain.</exception>
		// Token: 0x06001CB2 RID: 7346 RVA: 0x00012AF8 File Offset: 0x00010CF8
		[Token(Token = "0x6001CB2")]
		[Address(RVA = "0x9E90C0", Offset = "0x9E84C0", VA = "0x109E90C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public static int WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext)
		{
			return 0;
		}

		/// <summary>Waits for any of the elements in the specified array to receive a signal, using a <see cref="T:System.TimeSpan" /> to specify the time interval and specifying whether to exit the synchronization domain before the wait.</summary>
		/// <param name="waitHandles">A <see langword="WaitHandle" /> array containing the objects for which the current instance will wait.</param>
		/// <param name="timeout">A <see cref="T:System.TimeSpan" /> that represents the number of milliseconds to wait, or a <see cref="T:System.TimeSpan" /> that represents -1 milliseconds to wait indefinitely.</param>
		/// <param name="exitContext">
		///   <see langword="true" /> to exit the synchronization domain for the context before the wait (if in a synchronized context), and reacquire it afterward; otherwise, <see langword="false" />.</param>
		/// <returns>The array index of the object that satisfied the wait, or <see cref="F:System.Threading.WaitHandle.WaitTimeout" /> if no object satisfied the wait and a time interval equivalent to <paramref name="timeout" /> has passed.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="waitHandles" /> parameter is <see langword="null" />.  
		///  -or-  
		///  One or more of the objects in the <paramref name="waitHandles" /> array is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The number of objects in <paramref name="waitHandles" /> is greater than the system permits.</exception>
		/// <exception cref="T:System.ApplicationException">
		///   <paramref name="waitHandles" /> is an array with no elements, and the .NET Framework version is 1.0 or 1.1.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="timeout" /> is a negative number other than -1 milliseconds, which represents an infinite time-out.  
		/// -or-  
		/// <paramref name="timeout" /> is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.Threading.AbandonedMutexException">The wait completed because a thread exited without releasing a mutex. This exception is not thrown on Windows 98 or Windows Millennium Edition.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="waitHandles" /> is an array with no elements, and the .NET Framework version is 2.0 or later.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="waitHandles" /> array contains a transparent proxy for a <see cref="T:System.Threading.WaitHandle" /> in another application domain.</exception>
		// Token: 0x06001CB3 RID: 7347 RVA: 0x00012B10 File Offset: 0x00010D10
		[Token(Token = "0x6001CB3")]
		[Address(RVA = "0x9E93A0", Offset = "0x9E87A0", VA = "0x109E93A0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public static int WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext)
		{
			return 0;
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CB4")]
		[Address(RVA = "0x9E9020", Offset = "0x9E8420", VA = "0x109E9020")]
		private static void ThrowAbandonedMutexException()
		{
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CB5")]
		[Address(RVA = "0x9E9070", Offset = "0x9E8470", VA = "0x109E9070")]
		private static void ThrowAbandonedMutexException(int location, WaitHandle handle)
		{
		}

		/// <summary>Releases all resources held by the current <see cref="T:System.Threading.WaitHandle" />.</summary>
		// Token: 0x06001CB6 RID: 7350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CB6")]
		[Address(RVA = "0x9E8D80", Offset = "0x9E8180", VA = "0x109E8D80", Slot = "11")]
		public virtual void Close()
		{
		}

		/// <summary>When overridden in a derived class, releases the unmanaged resources used by the <see cref="T:System.Threading.WaitHandle" />, and optionally releases the managed resources.</summary>
		/// <param name="explicitDisposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001CB7 RID: 7351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CB7")]
		[Address(RVA = "0x9E8DF0", Offset = "0x9E81F0", VA = "0x109E8DF0", Slot = "12")]
		protected virtual void Dispose(bool explicitDisposing)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.WaitHandle" /> class.</summary>
		// Token: 0x06001CB8 RID: 7352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CB8")]
		[Address(RVA = "0x9E8E30", Offset = "0x9E8230", VA = "0x109E8E30", Slot = "6")]
		public void Dispose()
		{
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00012B28 File Offset: 0x00010D28
		[Token(Token = "0x6001CB9")]
		[Address(RVA = "0x9E9480", Offset = "0x9E8880", VA = "0x109E9480")]
		private static int WaitMultiple(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll)
		{
			return 0;
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00012B40 File Offset: 0x00010D40
		[Token(Token = "0x6001CBA")]
		[Address(RVA = "0x9E96F0", Offset = "0x9E8AF0", VA = "0x109E96F0")]
		private static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext)
		{
			return 0;
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x00012B58 File Offset: 0x00010D58
		[Token(Token = "0x6001CBB")]
		[Address(RVA = "0x9E9AF0", Offset = "0x9E8EF0", VA = "0x109E9AF0")]
		private unsafe static int Wait_internal(IntPtr* handles, int numHandles, bool waitAll, int ms)
		{
			return 0;
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001CBC")]
		[Address(RVA = "0x9E9B10", Offset = "0x9E8F10", VA = "0x109E9B10")]
		static WaitHandle()
		{
		}

		/// <summary>Indicates that a <see cref="M:System.Threading.WaitHandle.WaitAny(System.Threading.WaitHandle[],System.Int32,System.Boolean)" /> operation timed out before any of the wait handles were signaled. This field is constant.</summary>
		// Token: 0x04000FF5 RID: 4085
		[Token(Token = "0x4000FF5")]
		public const int WaitTimeout = 258;

		// Token: 0x04000FF6 RID: 4086
		[Token(Token = "0x4000FF6")]
		private const int MAX_WAITHANDLES = 64;

		// Token: 0x04000FF7 RID: 4087
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FF7")]
		private IntPtr waitHandle;

		// Token: 0x04000FF8 RID: 4088
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FF8")]
		internal SafeWaitHandle safeWaitHandle;

		// Token: 0x04000FF9 RID: 4089
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000FF9")]
		internal bool hasThreadAffinity;

		// Token: 0x04000FFA RID: 4090
		[Token(Token = "0x4000FFA")]
		private const int WAIT_OBJECT_0 = 0;

		// Token: 0x04000FFB RID: 4091
		[Token(Token = "0x4000FFB")]
		private const int WAIT_ABANDONED = 128;

		// Token: 0x04000FFC RID: 4092
		[Token(Token = "0x4000FFC")]
		private const int WAIT_FAILED = 2147483647;

		// Token: 0x04000FFD RID: 4093
		[Token(Token = "0x4000FFD")]
		private const int ERROR_TOO_MANY_POSTS = 298;

		/// <summary>Represents an invalid native operating system handle. This field is read-only.</summary>
		// Token: 0x04000FFE RID: 4094
		[Token(Token = "0x4000FFE")]
		protected static readonly IntPtr InvalidHandle;

		// Token: 0x04000FFF RID: 4095
		[Token(Token = "0x4000FFF")]
		internal const int MaxWaitHandles = 64;
	}
}
