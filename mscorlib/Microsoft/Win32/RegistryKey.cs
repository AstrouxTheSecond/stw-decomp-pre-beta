using System;
using System.IO;
using Cpp2IlInjected;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Win32
{
	/// <summary>Represents a key-level node in the Windows registry. This class is a registry encapsulation.</summary>
	// Token: 0x02000065 RID: 101
	[Token(Token = "0x2000065")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class RegistryKey : MarshalByRefObject, IDisposable
	{
		// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x8A5740", Offset = "0x8A4B40", VA = "0x108A5740")]
		static RegistryKey()
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x8A5A30", Offset = "0x8A4E30", VA = "0x108A5A30")]
		internal RegistryKey(RegistryHive hiveId)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x8A5850", Offset = "0x8A4C50", VA = "0x108A5850")]
		internal RegistryKey(RegistryHive hiveId, IntPtr keyHandle, bool remoteRoot)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x8A5820", Offset = "0x8A4C20", VA = "0x108A5820")]
		internal RegistryKey(object data, string keyName, bool writable)
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x8A5260", Offset = "0x8A4660", VA = "0x108A5260")]
		internal static bool IsEquals(RegistryKey a, RegistryKey b)
		{
			return default(bool);
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:Microsoft.Win32.RegistryKey" /> class.</summary>
		// Token: 0x06000265 RID: 613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x8A4C60", Offset = "0x8A4060", VA = "0x108A4C60", Slot = "6")]
		public void Dispose()
		{
		}

		/// <summary>Retrieves the name of the key.</summary>
		/// <returns>The absolute (qualified) name of the key.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> is closed (closed keys cannot be accessed).</exception>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000055")]
		public string Name
		{
			[Token(Token = "0x6000266")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Writes all the attributes of the specified open registry key into the registry.</summary>
		// Token: 0x06000267 RID: 615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x8A4D90", Offset = "0x8A4190", VA = "0x108A4D90")]
		public void Flush()
		{
		}

		/// <summary>Closes the key and flushes it to disk if its contents have been modified.</summary>
		// Token: 0x06000268 RID: 616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000268")]
		[Address(RVA = "0x8A4AA0", Offset = "0x8A3EA0", VA = "0x108A4AA0")]
		public void Close()
		{
		}

		/// <summary>Gets a <see cref="T:Microsoft.Win32.SafeHandles.SafeRegistryHandle" /> object that represents the registry key that the current <see cref="T:Microsoft.Win32.RegistryKey" /> object encapsulates.</summary>
		/// <returns>The handle to the registry key.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The registry key is closed. Closed keys cannot be accessed.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The user does not have the necessary registry rights.</exception>
		/// <exception cref="T:System.IO.IOException">A system error occurred, such as deletion of the current key.</exception>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the permissions required to read the key.</exception>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000056")]
		[MonoTODO]
		[Attribute(Name = "MonoTODOAttribute", RVA = "0x38EB0", Offset = "0x382B0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x38EB0", Offset = "0x382B0")]
		public SafeRegistryHandle Handle
		{
			[Token(Token = "0x6000269")]
			[Address(RVA = "0x8A5C20", Offset = "0x8A5020", VA = "0x108A5C20")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves a subkey as read-only.</summary>
		/// <param name="name">The name or path of the subkey to open as read-only.</param>
		/// <returns>The subkey requested, or <see langword="null" /> if the operation failed.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" /></exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> is closed (closed keys cannot be accessed).</exception>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the permissions required to read the registry key.</exception>
		// Token: 0x0600026A RID: 618 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600026A")]
		[Address(RVA = "0x8A52C0", Offset = "0x8A46C0", VA = "0x108A52C0")]
		public RegistryKey OpenSubKey(string name)
		{
			return null;
		}

		/// <summary>Retrieves a specified subkey, and specifies whether write access is to be applied to the key.</summary>
		/// <param name="name">Name or path of the subkey to open.</param>
		/// <param name="writable">Set to <see langword="true" /> if you need write access to the key.</param>
		/// <returns>The subkey requested, or <see langword="null" /> if the operation failed.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> is closed (closed keys cannot be accessed).</exception>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the permissions required to access the registry key in the specified mode.</exception>
		// Token: 0x0600026B RID: 619 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600026B")]
		[Address(RVA = "0x8A5470", Offset = "0x8A4870", VA = "0x108A5470")]
		public RegistryKey OpenSubKey(string name, bool writable)
		{
			return null;
		}

		/// <summary>Retrieves the value associated with the specified name. Returns <see langword="null" /> if the name/value pair does not exist in the registry.</summary>
		/// <param name="name">The name of the value to retrieve. This string is not case-sensitive.</param>
		/// <returns>The value associated with <paramref name="name" />, or <see langword="null" /> if <paramref name="name" /> is not found.</returns>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the permissions required to read from the registry key.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> that contains the specified value is closed (closed keys cannot be accessed).</exception>
		/// <exception cref="T:System.IO.IOException">The <see cref="T:Microsoft.Win32.RegistryKey" /> that contains the specified value has been marked for deletion.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The user does not have the necessary registry rights.</exception>
		// Token: 0x0600026C RID: 620 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600026C")]
		[Address(RVA = "0x8A5140", Offset = "0x8A4540", VA = "0x108A5140")]
		public object GetValue(string name)
		{
			return null;
		}

		/// <summary>Retrieves the value associated with the specified name. If the name is not found, returns the default value that you provide.</summary>
		/// <param name="name">The name of the value to retrieve. This string is not case-sensitive.</param>
		/// <param name="defaultValue">The value to return if <paramref name="name" /> does not exist.</param>
		/// <returns>The value associated with <paramref name="name" />, with any embedded environment variables left unexpanded, or <paramref name="defaultValue" /> if <paramref name="name" /> is not found.</returns>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the permissions required to read from the registry key.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> that contains the specified value is closed (closed keys cannot be accessed).</exception>
		/// <exception cref="T:System.IO.IOException">The <see cref="T:Microsoft.Win32.RegistryKey" /> that contains the specified value has been marked for deletion.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The user does not have the necessary registry rights.</exception>
		// Token: 0x0600026D RID: 621 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600026D")]
		[Address(RVA = "0x8A5020", Offset = "0x8A4420", VA = "0x108A5020")]
		public object GetValue(string name, object defaultValue)
		{
			return null;
		}

		/// <summary>Retrieves an array of strings that contains all the subkey names.</summary>
		/// <returns>An array of strings that contains the names of the subkeys for the current key.</returns>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the permissions required to read from the key.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> being manipulated is closed (closed keys cannot be accessed).</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The user does not have the necessary registry rights.</exception>
		/// <exception cref="T:System.IO.IOException">A system error occurred, for example the current key has been deleted.</exception>
		// Token: 0x0600026E RID: 622 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600026E")]
		[Address(RVA = "0x8A4F00", Offset = "0x8A4300", VA = "0x108A4F00")]
		public string[] GetSubKeyNames()
		{
			return null;
		}

		/// <summary>Retrieves a string representation of this key.</summary>
		/// <returns>A string representing the key. If the specified key is invalid (cannot be found) then <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:Microsoft.Win32.RegistryKey" /> being accessed is closed (closed keys cannot be accessed).</exception>
		// Token: 0x0600026F RID: 623 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x8A5620", Offset = "0x8A4A20", VA = "0x108A5620", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000270 RID: 624 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x17000057")]
		internal bool IsRoot
		{
			[Token(Token = "0x6000270")]
			[Address(RVA = "0x8A5E10", Offset = "0x8A5210", VA = "0x108A5E10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x17000058")]
		internal RegistryHive Hive
		{
			[Token(Token = "0x6000271")]
			[Address(RVA = "0x8A5D90", Offset = "0x8A5190", VA = "0x108A5D90")]
			get
			{
				return (RegistryHive)0;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000059")]
		internal object InternalHandle
		{
			[Token(Token = "0x6000272")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000273")]
		[Address(RVA = "0x8A4A40", Offset = "0x8A3E40", VA = "0x108A4A40")]
		private void AssertKeyStillValid()
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x8A49D0", Offset = "0x8A3DD0", VA = "0x108A49D0")]
		private void AssertKeyNameLength(string name)
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000275")]
		[Address(RVA = "0x8A4BD0", Offset = "0x8A3FD0", VA = "0x108A4BD0")]
		internal static string DecodeString(byte[] data)
		{
			return null;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000276")]
		[Address(RVA = "0x8A4B80", Offset = "0x8A3F80", VA = "0x108A4B80")]
		internal static IOException CreateMarkedForDeletionException()
		{
			return null;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000277")]
		[Address(RVA = "0x8A4E00", Offset = "0x8A4200", VA = "0x108A4E00")]
		private static string GetHiveName(RegistryHive hive)
		{
			return null;
		}

		// Token: 0x04000190 RID: 400
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000190")]
		private object handle;

		// Token: 0x04000191 RID: 401
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000191")]
		private SafeRegistryHandle safe_handle;

		// Token: 0x04000192 RID: 402
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000192")]
		private object hive;

		// Token: 0x04000193 RID: 403
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000193")]
		private readonly string qname;

		// Token: 0x04000194 RID: 404
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000194")]
		private readonly bool isRemoteRoot;

		// Token: 0x04000195 RID: 405
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x4000195")]
		private readonly bool isWritable;

		// Token: 0x04000196 RID: 406
		[Token(Token = "0x4000196")]
		private static readonly IRegistryApi RegistryApi;
	}
}
