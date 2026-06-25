using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a customized view of a <see cref="T:System.Data.DataRow" />.</summary>
	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000035")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class DataRowView : ICustomTypeDescriptor
	{
		// Token: 0x0600031F RID: 799 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600031F")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal DataRowView(DataView dataView, DataRow row)
		{
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Data.DataRowView" /> is identical to the specified object.</summary>
		/// <param name="other">An <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="object" /> is a <see cref="T:System.Data.DataRowView" /> and it returns the same row as the current <see cref="T:System.Data.DataRowView" />; otherwise <see langword="false" />.</returns>
		// Token: 0x06000320 RID: 800 RVA: 0x00002B4C File Offset: 0x00000D4C
		[Token(Token = "0x6000320")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code of the <see cref="T:System.Data.DataRow" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code 1, which represents Boolean <see langword="true" /> if the value of this instance is nonzero; otherwise the integer zero, which represents Boolean <see langword="false" />.</returns>
		// Token: 0x06000321 RID: 801 RVA: 0x00002B64 File Offset: 0x00000D64
		[Token(Token = "0x6000321")]
		[Address(RVA = "0x2C30E0", Offset = "0x2C24E0", VA = "0x102C30E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets the <see cref="T:System.Data.DataView" /> to which this row belongs.</summary>
		/// <returns>The <see langword="DataView" /> to which this row belongs.</returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000322 RID: 802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000080")]
		public DataView DataView
		{
			[Token(Token = "0x6000322")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00002B7C File Offset: 0x00000D7C
		[Token(Token = "0x17000081")]
		private DataRowVersion RowVersionDefault
		{
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x2C3450", Offset = "0x2C2850", VA = "0x102C3450")]
			get
			{
				return (DataRowVersion)0;
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00002B94 File Offset: 0x00000D94
		[Token(Token = "0x6000324")]
		[Address(RVA = "0x2C3110", Offset = "0x2C2510", VA = "0x102C3110")]
		internal int GetRecord()
		{
			return 0;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00002BAC File Offset: 0x00000DAC
		[Token(Token = "0x6000325")]
		[Address(RVA = "0x2C3150", Offset = "0x2C2550", VA = "0x102C3150")]
		internal bool HasRecord()
		{
			return default(bool);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000326")]
		[Address(RVA = "0x2C30A0", Offset = "0x2C24A0", VA = "0x102C30A0")]
		internal object GetColumnValue(DataColumn column)
		{
			return null;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x2C31F0", Offset = "0x2C25F0", VA = "0x102C31F0")]
		internal void SetColumnValue(DataColumn column, object value)
		{
		}

		/// <summary>Returns a <see cref="T:System.Data.DataView" /> for the child <see cref="T:System.Data.DataTable" /> with the specified <see cref="T:System.Data.DataRelation" /> and parent.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> object.</param>
		/// <param name="followParent">The parent object.</param>
		/// <returns>A <see cref="T:System.Data.DataView" /> for the child <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x2C2EC0", Offset = "0x2C22C0", VA = "0x102C2EC0")]
		public DataView CreateChildView(DataRelation relation, bool followParent)
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Data.DataView" /> for the child <see cref="T:System.Data.DataTable" /> with the specified child <see cref="T:System.Data.DataRelation" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> object.</param>
		/// <returns>a <see cref="T:System.Data.DataView" /> for the child <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x06000329 RID: 809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x2C3020", Offset = "0x2C2420", VA = "0x102C3020")]
		public DataView CreateChildView(DataRelation relation)
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Data.DataRow" /> being viewed.</summary>
		/// <returns>The <see cref="T:System.Data.DataRow" /> being viewed by the <see cref="T:System.Data.DataRowView" />.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000082")]
		public DataRow Row
		{
			[Token(Token = "0x600032A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Commits changes to the underlying <see cref="T:System.Data.DataRow" /> and ends the editing session that was begun with <see cref="M:System.Data.DataRowView.BeginEdit" />.  Use <see cref="M:System.Data.DataRowView.CancelEdit" /> to discard the changes made to the <see cref="T:System.Data.DataRow" />.</summary>
		// Token: 0x0600032B RID: 811 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x2C3040", Offset = "0x2C2440", VA = "0x102C3040", Slot = "9")]
		public void EndEdit()
		{
		}

		/// <summary>Indicates whether a <see cref="T:System.Data.DataRowView" /> is new.</summary>
		/// <returns>
		///   <see langword="true" /> if the row is new; otherwise <see langword="false" />.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00002BC4 File Offset: 0x00000DC4
		[Token(Token = "0x17000083")]
		public bool IsNew
		{
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x2C3430", Offset = "0x2C2830", VA = "0x102C3430")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600032D")]
		[Address(RVA = "0x2C3190", Offset = "0x2C2590", VA = "0x102C3190")]
		internal void RaisePropertyChangedEvent(string propName)
		{
		}

		/// <summary>Returns a collection of custom attributes for this instance of a component.</summary>
		/// <returns>An AttributeCollection containing the attributes for this object.</returns>
		// Token: 0x0600032E RID: 814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x2C32A0", Offset = "0x2C26A0", VA = "0x102C32A0", Slot = "4")]
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return null;
		}

		/// <summary>Returns a type converter for this instance of a component.</summary>
		/// <returns>The type converter for this instance of a component.</returns>
		// Token: 0x0600032F RID: 815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		/// <summary>Returns the properties for this instance of a component.</summary>
		/// <returns>The properties for this instance of a component.</returns>
		// Token: 0x06000330 RID: 816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x2C32E0", Offset = "0x2C26E0", VA = "0x102C32E0", Slot = "6")]
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return null;
		}

		/// <summary>Returns the properties for this instance of a component with specified attributes.</summary>
		/// <param name="attributes">The attributes.</param>
		/// <returns>The properties for this instance of a component.</returns>
		// Token: 0x06000331 RID: 817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x2C3370", Offset = "0x2C2770", VA = "0x102C3370", Slot = "7")]
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return null;
		}

		/// <summary>Returns an object that contains the property described by the specified property descriptor.</summary>
		/// <param name="pd">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the property whose owner is to be found.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the owner of the specified property.</returns>
		// Token: 0x06000332 RID: 818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "8")]
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return null;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x2C33E0", Offset = "0x2C27E0", VA = "0x102C33E0")]
		static DataRowView()
		{
		}

		// Token: 0x040000A8 RID: 168
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A8")]
		private readonly DataView _dataView;

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A9")]
		private readonly DataRow _row;

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AA")]
		private bool _delayBeginEdit;

		// Token: 0x040000AB RID: 171
		[Token(Token = "0x40000AB")]
		private static readonly PropertyDescriptorCollection s_zeroPropertyDescriptorCollection;

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000AC")]
		[CompilerGenerated]
		private PropertyChangedEventHandler PropertyChanged;
	}
}
