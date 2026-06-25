using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Stores all the resources localized for one particular culture, ignoring all other cultures, including any fallback rules.</summary>
	// Token: 0x020001F5 RID: 501
	[Token(Token = "0x20001F5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ResourceSet : IDisposable, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.ResourceSet" /> class with default properties.</summary>
		// Token: 0x06001291 RID: 4753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001291")]
		[Address(RVA = "0x69D3F0", Offset = "0x69C7F0", VA = "0x1069D3F0")]
		protected ResourceSet()
		{
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001292")]
		[Address(RVA = "0x69D3D0", Offset = "0x69C7D0", VA = "0x1069D3D0")]
		internal ResourceSet(bool junk)
		{
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001293")]
		[Address(RVA = "0x69CA70", Offset = "0x69BE70", VA = "0x1069CA70")]
		private void CommonInit()
		{
		}

		/// <summary>Releases resources (other than memory) associated with the current instance, closing internal managed objects if requested.</summary>
		/// <param name="disposing">Indicates whether the objects contained in the current instance should be explicitly closed.</param>
		// Token: 0x06001294 RID: 4756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001294")]
		[Address(RVA = "0x69CAC0", Offset = "0x69BEC0", VA = "0x1069CAC0", Slot = "6")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Disposes of the resources (other than memory) used by the current instance of <see cref="T:System.Resources.ResourceSet" />.</summary>
		// Token: 0x06001295 RID: 4757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001295")]
		[Address(RVA = "0x69CB30", Offset = "0x69BF30", VA = "0x1069CB30", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> that can iterate through the <see cref="T:System.Resources.ResourceSet" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for this <see cref="T:System.Resources.ResourceSet" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The resource set has been closed or disposed.</exception>
		// Token: 0x06001296 RID: 4758 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001296")]
		[Address(RVA = "0x69CE10", Offset = "0x69C210", VA = "0x1069CE10", Slot = "7")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> object to avoid a race condition with <see langword="Dispose" />. This member is not intended to be used directly from your code.</summary>
		/// <returns>An enumerator for the current <see cref="T:System.Resources.ResourceSet" /> object.</returns>
		// Token: 0x06001297 RID: 4759 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001297")]
		[Address(RVA = "0x69CE10", Offset = "0x69C210", VA = "0x1069CE10", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001298")]
		[Address(RVA = "0x69CD90", Offset = "0x69C190", VA = "0x1069CD90")]
		private IDictionaryEnumerator GetEnumeratorHelper()
		{
			return null;
		}

		/// <summary>Searches for a <see cref="T:System.String" /> resource with the specified name.</summary>
		/// <param name="name">Name of the resource to search for.</param>
		/// <returns>The value of a resource, if the value is a <see cref="T:System.String" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The resource specified by <paramref name="name" /> is not a <see cref="T:System.String" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has been closed or disposed.</exception>
		// Token: 0x06001299 RID: 4761 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001299")]
		[Address(RVA = "0x69CFA0", Offset = "0x69C3A0", VA = "0x1069CFA0", Slot = "8")]
		public virtual string GetString(string name)
		{
			return null;
		}

		/// <summary>Searches for a <see cref="T:System.String" /> resource with the specified name in a case-insensitive manner, if requested.</summary>
		/// <param name="name">Name of the resource to search for.</param>
		/// <param name="ignoreCase">Indicates whether the case of the case of the specified name should be ignored.</param>
		/// <returns>The value of a resource, if the value is a <see cref="T:System.String" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The resource specified by <paramref name="name" /> is not a <see cref="T:System.String" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has been closed or disposed.</exception>
		// Token: 0x0600129A RID: 4762 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600129A")]
		[Address(RVA = "0x69D180", Offset = "0x69C580", VA = "0x1069D180", Slot = "9")]
		public virtual string GetString(string name, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Searches for a resource object with the specified name.</summary>
		/// <param name="name">Case-sensitive name of the resource to search for.</param>
		/// <returns>The requested resource.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has been closed or disposed.</exception>
		// Token: 0x0600129B RID: 4763 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600129B")]
		[Address(RVA = "0x69CE20", Offset = "0x69C220", VA = "0x1069CE20", Slot = "10")]
		public virtual object GetObject(string name)
		{
			return null;
		}

		/// <summary>Searches for a resource object with the specified name in a case-insensitive manner, if requested.</summary>
		/// <param name="name">Name of the resource to search for.</param>
		/// <param name="ignoreCase">Indicates whether the case of the specified name should be ignored.</param>
		/// <returns>The requested resource.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has been closed or disposed.</exception>
		// Token: 0x0600129C RID: 4764 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600129C")]
		[Address(RVA = "0x69CED0", Offset = "0x69C2D0", VA = "0x1069CED0", Slot = "11")]
		public virtual object GetObject(string name, bool ignoreCase)
		{
			return null;
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600129D")]
		[Address(RVA = "0x69CE20", Offset = "0x69C220", VA = "0x1069CE20")]
		private object GetObjectInternal(string name)
		{
			return null;
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600129E")]
		[Address(RVA = "0x69CB50", Offset = "0x69BF50", VA = "0x1069CB50")]
		private object GetCaseInsensitiveObjectInternal(string name)
		{
			return null;
		}

		/// <summary>Indicates the <see cref="T:System.Resources.IResourceReader" /> used to read the resources.</summary>
		// Token: 0x040009C3 RID: 2499
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009C3")]
		[NonSerialized]
		protected IResourceReader Reader;

		/// <summary>The <see cref="T:System.Collections.Hashtable" /> in which the resources are stored.</summary>
		// Token: 0x040009C4 RID: 2500
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009C4")]
		protected Hashtable Table;

		// Token: 0x040009C5 RID: 2501
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009C5")]
		private Hashtable _caseInsensitiveTable;
	}
}
