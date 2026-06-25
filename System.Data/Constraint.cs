using System;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a constraint that can be enforced on one or more <see cref="T:System.Data.DataColumn" /> objects.</summary>
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[TypeConverter]
	[TypeConverter(typeof(ConstraintConverter))]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x3BB70", Offset = "0x3AF70")]
	public abstract class Constraint
	{
		/// <summary>The name of a constraint in the <see cref="T:System.Data.ConstraintCollection" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.Constraint" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Data.Constraint" /> name is a null value or empty string.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The <see cref="T:System.Data.ConstraintCollection" /> already contains a <see cref="T:System.Data.Constraint" /> with the same name (The comparison is not case-sensitive.).</exception>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000004")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public virtual string ConstraintName
		{
			[Token(Token = "0x600001D")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x600001E")]
			[Address(RVA = "0x960120", Offset = "0x95F520", VA = "0x10960120", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000005")]
		internal string SchemaName
		{
			[Token(Token = "0x600001F")]
			[Address(RVA = "0x9600E0", Offset = "0x95F4E0", VA = "0x109600E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x960330", Offset = "0x95F730", VA = "0x10960330")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000020FC File Offset: 0x000002FC
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000006")]
		internal virtual bool InCollection
		{
			[Token(Token = "0x6000021")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630", Slot = "6")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000022")]
			[Address(RVA = "0x9602F0", Offset = "0x95F6F0", VA = "0x109602F0", Slot = "7")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> to which the constraint applies.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> to which the constraint applies.</returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000023 RID: 35
		[Token(Token = "0x17000007")]
		public abstract DataTable Table { [Token(Token = "0x6000023")] [Address(Slot = "8")] get; }

		/// <summary>Gets the collection of user-defined constraint properties.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> of custom information.</returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000008")]
		public PropertyCollection ExtendedProperties
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x960090", Offset = "0x95F490", VA = "0x10960090")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000025 RID: 37
		[Token(Token = "0x6000025")]
		[Address(Slot = "9")]
		internal abstract bool ContainsColumn(DataColumn column);

		// Token: 0x06000026 RID: 38
		[Token(Token = "0x6000026")]
		[Address(Slot = "10")]
		internal abstract bool CanEnableConstraint();

		// Token: 0x06000027 RID: 39
		[Token(Token = "0x6000027")]
		[Address(Slot = "11")]
		internal abstract Constraint Clone(DataSet destination);

		// Token: 0x06000028 RID: 40
		[Token(Token = "0x6000028")]
		[Address(Slot = "12")]
		internal abstract Constraint Clone(DataSet destination, bool ignoreNSforTableLookup);

		// Token: 0x06000029 RID: 41 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x95FEA0", Offset = "0x95F2A0", VA = "0x1095FEA0")]
		internal void CheckConstraint()
		{
		}

		// Token: 0x0600002A RID: 42
		[Token(Token = "0x600002A")]
		[Address(Slot = "13")]
		internal abstract void CheckCanAddToCollection(ConstraintCollection constraint);

		// Token: 0x0600002B RID: 43
		[Token(Token = "0x600002B")]
		[Address(Slot = "14")]
		internal abstract bool CanBeRemovedFromCollection(ConstraintCollection constraint, bool fThrowException);

		// Token: 0x0600002C RID: 44
		[Token(Token = "0x600002C")]
		[Address(Slot = "15")]
		internal abstract void CheckConstraint(DataRow row, DataRowAction action);

		// Token: 0x0600002D RID: 45
		[Token(Token = "0x600002D")]
		[Address(Slot = "16")]
		internal abstract void CheckState();

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which this constraint belongs.</summary>
		// Token: 0x0600002E RID: 46 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x95FF00", Offset = "0x95F300", VA = "0x1095FF00")]
		protected void CheckStateForProperty()
		{
		}

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which this constraint belongs.</summary>
		/// <returns>The <see cref="T:System.Data.DataSet" /> to which the constraint belongs.</returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000009")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		protected virtual DataSet _DataSet
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000030 RID: 48
		[Token(Token = "0x6000030")]
		[Address(Slot = "18")]
		internal abstract bool IsConstraintViolated();

		/// <summary>Gets the <see cref="P:System.Data.Constraint.ConstraintName" />, if there is one, as a string.</summary>
		/// <returns>The string value of the <see cref="P:System.Data.Constraint.ConstraintName" />.</returns>
		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x4508F0", Offset = "0x44FCF0", VA = "0x104508F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Constraint" /> class.</summary>
		// Token: 0x06000032 RID: 50 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x960040", Offset = "0x95F440", VA = "0x10960040")]
		protected Constraint()
		{
		}

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000012")]
		private string _schemaName;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000013")]
		private bool _inCollection;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000014")]
		private DataSet _dataSet;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000015")]
		internal string _name;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000016")]
		internal PropertyCollection _extendedProperties;
	}
}
