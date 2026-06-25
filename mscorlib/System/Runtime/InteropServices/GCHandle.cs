using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Provides a way to access a managed object from unmanaged memory.</summary>
	// Token: 0x02000530 RID: 1328
	[Token(Token = "0x2000530")]
	[MonoTODO]
	[Attribute(Name = "MonoTODOAttribute", RVA = "0x2BF60", Offset = "0x2B360")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BF60", Offset = "0x2B360")]
	public struct GCHandle
	{
		// Token: 0x06002711 RID: 10001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002711")]
		[Address(RVA = "0x692E20", Offset = "0x692220", VA = "0x10692E20")]
		private GCHandle(IntPtr h)
		{
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002712")]
		[Address(RVA = "0x692DD0", Offset = "0x6921D0", VA = "0x10692DD0")]
		private GCHandle(object obj)
		{
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002713")]
		[Address(RVA = "0x692DF0", Offset = "0x6921F0", VA = "0x10692DF0")]
		internal GCHandle(object value, GCHandleType type)
		{
		}

		/// <summary>Gets a value indicating whether the handle is allocated.</summary>
		/// <returns>
		///   <see langword="true" /> if the handle is allocated; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06002714 RID: 10004 RVA: 0x00015408 File Offset: 0x00013608
		[Token(Token = "0x170005B6")]
		public bool IsAllocated
		{
			[Token(Token = "0x6002714")]
			[Address(RVA = "0x2AFEA0", Offset = "0x2AF2A0", VA = "0x102AFEA0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the object this handle represents.</summary>
		/// <returns>The object this handle represents.</returns>
		/// <exception cref="T:System.InvalidOperationException">The handle was freed, or never initialized.</exception>
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002716 RID: 10006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005B7")]
		public object Target
		{
			[Token(Token = "0x6002715")]
			[Address(RVA = "0x692E40", Offset = "0x692240", VA = "0x10692E40")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002716")]
			[Address(RVA = "0x692EB0", Offset = "0x6922B0", VA = "0x10692EB0")]
			set
			{
			}
		}

		/// <summary>Retrieves the address of an object in a <see cref="F:System.Runtime.InteropServices.GCHandleType.Pinned" /> handle.</summary>
		/// <returns>The address of the pinned object as an <see cref="T:System.IntPtr" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The handle is any type other than <see cref="F:System.Runtime.InteropServices.GCHandleType.Pinned" />.</exception>
		// Token: 0x06002717 RID: 10007 RVA: 0x00015420 File Offset: 0x00013620
		[Token(Token = "0x6002717")]
		[Address(RVA = "0x692AB0", Offset = "0x691EB0", VA = "0x10692AB0")]
		public IntPtr AddrOfPinnedObject()
		{
			return 0;
		}

		/// <summary>Allocates a <see cref="F:System.Runtime.InteropServices.GCHandleType.Normal" /> handle for the specified object.</summary>
		/// <param name="value">The object that uses the <see cref="T:System.Runtime.InteropServices.GCHandle" />.</param>
		/// <returns>A new <see cref="T:System.Runtime.InteropServices.GCHandle" /> that protects the object from garbage collection. This <see cref="T:System.Runtime.InteropServices.GCHandle" /> must be released with <see cref="M:System.Runtime.InteropServices.GCHandle.Free" /> when it is no longer needed.</returns>
		/// <exception cref="T:System.ArgumentException">An instance with nonprimitive (non-blittable) members cannot be pinned.</exception>
		// Token: 0x06002718 RID: 10008 RVA: 0x00015438 File Offset: 0x00013638
		[Token(Token = "0x6002718")]
		[Address(RVA = "0x692BA0", Offset = "0x691FA0", VA = "0x10692BA0")]
		public static GCHandle Alloc(object value)
		{
			return default(GCHandle);
		}

		/// <summary>Allocates a handle of the specified type for the specified object.</summary>
		/// <param name="value">The object that uses the <see cref="T:System.Runtime.InteropServices.GCHandle" />.</param>
		/// <param name="type">One of the <see cref="T:System.Runtime.InteropServices.GCHandleType" /> values, indicating the type of <see cref="T:System.Runtime.InteropServices.GCHandle" /> to create.</param>
		/// <returns>A new <see cref="T:System.Runtime.InteropServices.GCHandle" /> of the specified type. This <see cref="T:System.Runtime.InteropServices.GCHandle" /> must be released with <see cref="M:System.Runtime.InteropServices.GCHandle.Free" /> when it is no longer needed.</returns>
		/// <exception cref="T:System.ArgumentException">An instance with nonprimitive (non-blittable) members cannot be pinned.</exception>
		// Token: 0x06002719 RID: 10009 RVA: 0x00015450 File Offset: 0x00013650
		[Token(Token = "0x6002719")]
		[Address(RVA = "0x692B70", Offset = "0x691F70", VA = "0x10692B70")]
		public static GCHandle Alloc(object value, GCHandleType type)
		{
			return default(GCHandle);
		}

		/// <summary>Releases a <see cref="T:System.Runtime.InteropServices.GCHandle" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The handle was freed or never initialized.</exception>
		// Token: 0x0600271A RID: 10010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600271A")]
		[Address(RVA = "0x692C50", Offset = "0x692050", VA = "0x10692C50")]
		public void Free()
		{
		}

		/// <summary>A <see cref="T:System.Runtime.InteropServices.GCHandle" /> is stored using an internal integer representation.</summary>
		/// <param name="value">The <see cref="T:System.Runtime.InteropServices.GCHandle" /> for which the integer is required.</param>
		/// <returns>The integer value.</returns>
		// Token: 0x0600271B RID: 10011 RVA: 0x00015468 File Offset: 0x00013668
		[Token(Token = "0x600271B")]
		[Address(RVA = "0x692DC0", Offset = "0x6921C0", VA = "0x10692DC0")]
		public static explicit operator IntPtr(GCHandle value)
		{
			return 0;
		}

		/// <summary>A <see cref="T:System.Runtime.InteropServices.GCHandle" /> is stored using an internal integer representation.</summary>
		/// <param name="value">An <see cref="T:System.IntPtr" /> that indicates the handle for which the conversion is required.</param>
		/// <returns>The stored <see cref="T:System.Runtime.InteropServices.GCHandle" /> object using an internal integer representation.</returns>
		// Token: 0x0600271C RID: 10012 RVA: 0x00015480 File Offset: 0x00013680
		[Token(Token = "0x600271C")]
		[Address(RVA = "0x692CD0", Offset = "0x6920D0", VA = "0x10692CD0")]
		public static explicit operator GCHandle(IntPtr value)
		{
			return default(GCHandle);
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x00015498 File Offset: 0x00013698
		[Token(Token = "0x600271D")]
		[Address(RVA = "0x692BC0", Offset = "0x691FC0", VA = "0x10692BC0")]
		private static bool CheckCurrentDomain(int handle)
		{
			return default(bool);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600271E")]
		[Address(RVA = "0x692DB0", Offset = "0x6921B0", VA = "0x10692DB0")]
		private static object GetTarget(int handle)
		{
			return null;
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x000154B0 File Offset: 0x000136B0
		[Token(Token = "0x600271F")]
		[Address(RVA = "0x692D90", Offset = "0x692190", VA = "0x10692D90")]
		private static int GetTargetHandle(object obj, int handle, GCHandleType type)
		{
			return 0;
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002720")]
		[Address(RVA = "0x692C40", Offset = "0x692040", VA = "0x10692C40")]
		private static void FreeHandle(int handle)
		{
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x000154C8 File Offset: 0x000136C8
		[Token(Token = "0x6002721")]
		[Address(RVA = "0x692D80", Offset = "0x692180", VA = "0x10692D80")]
		private static IntPtr GetAddrOfPinnedObject(int handle)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether two <see cref="T:System.Runtime.InteropServices.GCHandle" /> objects are equal.</summary>
		/// <param name="a">A <see cref="T:System.Runtime.InteropServices.GCHandle" /> object to compare with the <paramref name="b" /> parameter.</param>
		/// <param name="b">A <see cref="T:System.Runtime.InteropServices.GCHandle" /> object to compare with the <paramref name="a" /> parameter.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="a" /> and <paramref name="b" /> parameters are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002722 RID: 10018 RVA: 0x000154E0 File Offset: 0x000136E0
		[Token(Token = "0x6002722")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		public static bool operator ==(GCHandle a, GCHandle b)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Runtime.InteropServices.GCHandle" /> object is equal to the current <see cref="T:System.Runtime.InteropServices.GCHandle" /> object.</summary>
		/// <param name="o">The <see cref="T:System.Runtime.InteropServices.GCHandle" /> object to compare with the current <see cref="T:System.Runtime.InteropServices.GCHandle" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Runtime.InteropServices.GCHandle" /> object is equal to the current <see cref="T:System.Runtime.InteropServices.GCHandle" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002723 RID: 10019 RVA: 0x000154F8 File Offset: 0x000136F8
		[Token(Token = "0x6002723")]
		[Address(RVA = "0x692BD0", Offset = "0x691FD0", VA = "0x10692BD0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		/// <summary>Returns an identifier for the current <see cref="T:System.Runtime.InteropServices.GCHandle" /> object.</summary>
		/// <returns>An identifier for the current <see cref="T:System.Runtime.InteropServices.GCHandle" /> object.</returns>
		// Token: 0x06002724 RID: 10020 RVA: 0x00015510 File Offset: 0x00013710
		[Token(Token = "0x6002724")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a new <see cref="T:System.Runtime.InteropServices.GCHandle" /> object created from a handle to a managed object.</summary>
		/// <param name="value">An <see cref="T:System.IntPtr" /> handle to a managed object to create a <see cref="T:System.Runtime.InteropServices.GCHandle" /> object from.</param>
		/// <returns>A new <see cref="T:System.Runtime.InteropServices.GCHandle" /> object that corresponds to the value parameter.</returns>
		/// <exception cref="T:System.InvalidOperationException">The value of the <paramref name="value" /> parameter is <see cref="F:System.IntPtr.Zero" />.</exception>
		// Token: 0x06002725 RID: 10021 RVA: 0x00015528 File Offset: 0x00013728
		[Token(Token = "0x6002725")]
		[Address(RVA = "0x692CD0", Offset = "0x6920D0", VA = "0x10692CD0")]
		public static GCHandle FromIntPtr(IntPtr value)
		{
			return default(GCHandle);
		}

		/// <summary>Returns the internal integer representation of a <see cref="T:System.Runtime.InteropServices.GCHandle" /> object.</summary>
		/// <param name="value">A <see cref="T:System.Runtime.InteropServices.GCHandle" /> object to retrieve an internal integer representation from.</param>
		/// <returns>An <see cref="T:System.IntPtr" /> object that represents a <see cref="T:System.Runtime.InteropServices.GCHandle" /> object.</returns>
		// Token: 0x06002726 RID: 10022 RVA: 0x00015540 File Offset: 0x00013740
		[Token(Token = "0x6002726")]
		[Address(RVA = "0x692DC0", Offset = "0x6921C0", VA = "0x10692DC0")]
		public static IntPtr ToIntPtr(GCHandle value)
		{
			return 0;
		}

		// Token: 0x04001728 RID: 5928
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001728")]
		private int handle;
	}
}
