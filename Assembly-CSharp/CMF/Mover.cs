using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000128 RID: 296
	[Token(Token = "0x2000128")]
	public class Mover : MonoBehaviour
	{
		// Token: 0x06003368 RID: 13160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003368")]
		[Address(RVA = "0xDD1BA0", Offset = "0xDD0FA0", VA = "0x10DD1BA0")]
		public Collider LGJIIPLHKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x001296C0 File Offset: 0x001278C0
		[Token(Token = "0x6003369")]
		[Address(RVA = "0xDD31D0", Offset = "0xDD25D0", VA = "0x10DD31D0")]
		private void LateUpdate()
		{
			if (this.isInDebugMode && this.PKKIDKIDOLC != 0)
			{
				return;
			}
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600336A")]
		[Address(RVA = "0xDD1780", Offset = "0xDD0B80", VA = "0x10DD1780")]
		public Collider GetGroundCollider()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600336B")]
		[Address(RVA = "0xDD1780", Offset = "0xDD0B80", VA = "0x10DD1780")]
		public Collider DHCFMLDJONJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x001296E0 File Offset: 0x001278E0
		[Token(Token = "0x600336C")]
		[Address(RVA = "0xDD12A0", Offset = "0xDD06A0", VA = "0x10DD12A0")]
		public void CIKCKHIPEGP()
		{
			int kkniabhmmfl = this.KKNIABHMMFL;
			int layer = base.gameObject.layer;
			if (kkniabhmmfl != layer)
			{
				this.GJIGCMJIKBK();
			}
			this.CBKJEGDGFCO();
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600336D")]
		[Address(RVA = "0xDD0F30", Offset = "0xDD0330", VA = "0x10DD0F30")]
		public Vector3 IOIDHNDOFAB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x00129718 File Offset: 0x00127918
		[Token(Token = "0x600336E")]
		[Address(RVA = "0xDD3620", Offset = "0xDD2A20", VA = "0x10DD3620")]
		public void OGAGHKCPDEL()
		{
			int kkniabhmmfl = this.KKNIABHMMFL;
			int layer = base.gameObject.layer;
			if (kkniabhmmfl != layer)
			{
				this.LIINFKPMFGD();
			}
			this.JIPONAANHIL();
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x00129750 File Offset: 0x00127950
		[Token(Token = "0x600336F")]
		[Address(RVA = "0xDD18C0", Offset = "0xDD0CC0", VA = "0x10DD18C0")]
		public void DNGPHOPEOMK(float BLBBFNHIIEO)
		{
			this.RecalculateColliderDimensions();
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003370")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 GetGroundPoint()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x00129764 File Offset: 0x00127964
		[Token(Token = "0x6003371")]
		[Address(RVA = "0xDD0C10", Offset = "0xDD0010", VA = "0x10DD0C10")]
		private void AFGFPJLGMNJ()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider component = base.GetComponent<Collider>();
			this.JMDIGHCKDMP = component;
			bool flag;
			if (flag)
			{
				CapsuleCollider capsuleCollider = this.MELMJJADPFG.gameObject.AddComponent<CapsuleCollider>();
				Collider component2 = base.GetComponent<Collider>();
				this.JMDIGHCKDMP = component2;
			}
			Rigidbody component3 = base.GetComponent<Rigidbody>();
			this.LEAJGOJBECK = component3;
			bool flag2;
			if (flag2)
			{
				Rigidbody rigidbody = this.MELMJJADPFG.gameObject.AddComponent<Rigidbody>();
				Rigidbody component4 = base.GetComponent<Rigidbody>();
				this.LEAJGOJBECK = component4;
			}
			BoxCollider component5 = base.GetComponent<BoxCollider>();
			this.MHGBJIMMMIJ = component5;
			SphereCollider component6 = base.GetComponent<SphereCollider>();
			this.KIFIMOADHNO = component6;
			CapsuleCollider component7 = base.GetComponent<CapsuleCollider>();
			this.DEJNGMAPBCL = component7;
			this.LEAJGOJBECK.freezeRotation = true;
			this.LEAJGOJBECK.useGravity = false;
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x00129838 File Offset: 0x00127A38
		[Token(Token = "0x6003372")]
		[Address(RVA = "0xDD4010", Offset = "0xDD3410", VA = "0x10DD4010")]
		private void PPLLLFDNPEP()
		{
			if (this.isInDebugMode && this.PKKIDKIDOLC != 0)
			{
				return;
			}
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003373")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 CDJHFEJHNBJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x00129858 File Offset: 0x00127A58
		[Token(Token = "0x6003374")]
		[Address(RVA = "0xDD1270", Offset = "0xDD0670", VA = "0x10DD1270")]
		public void SetColliderHeight(float HIFIGBCELEA)
		{
			this.colliderHeight = HIFIGBCELEA;
			this.RecalculateColliderDimensions();
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003375")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 OHHGCIAEONG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x00129874 File Offset: 0x00127A74
		[Token(Token = "0x6003376")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void JIOJPKNOJBD(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x00129888 File Offset: 0x00127A88
		[Token(Token = "0x6003377")]
		[Address(RVA = "0xDD0B70", Offset = "0xDCFF70", VA = "0x10DD0B70")]
		private void ACLNHOEDPCO()
		{
			int msg = 0;
			int layer = base.gameObject.layer;
			int num = LayerMask.NameToLayer("TRUE");
			if (0 == 0)
			{
				int num2 = LayerMask.NameToLayer("FurColorR");
			}
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			string text = Locale.GetText(msg);
			pkkidkidolc.layermask = text;
			int kkniabhmmfl = layer;
			this.KKNIABHMMFL = kkniabhmmfl;
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x001298E8 File Offset: 0x00127AE8
		[Token(Token = "0x6003378")]
		[Address(RVA = "0xDD1CC0", Offset = "0xDD10C0", VA = "0x10DD1CC0")]
		public void FGBMLPJGGKP(Vector3 DJCHLCPEEGI)
		{
			Rigidbody leajgojbeck = this.LEAJGOJBECK;
			Vector3 vector;
			float z = vector.z;
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x0012990C File Offset: 0x00127B0C
		[Token(Token = "0x6003379")]
		[Address(RVA = "0xDD1710", Offset = "0xDD0B10", VA = "0x10DD1710")]
		private void DFPPOALODOH()
		{
			this.FPPDLCHIHEI();
			Transform melmjjadpfg = this.MELMJJADPFG;
			Collider jmdighckdmp = this.JMDIGHCKDMP;
			Sensor pkkidkidolc = new Sensor(melmjjadpfg, jmdighckdmp);
			this.PKKIDKIDOLC = pkkidkidolc;
			this.RecalculateColliderDimensions();
			this.OMLCEGGANIA();
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600337A")]
		[Address(RVA = "0xDD0F30", Offset = "0xDD0330", VA = "0x10DD0F30")]
		public Vector3 GetGroundNormal()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x00129948 File Offset: 0x00127B48
		[Token(Token = "0x600337B")]
		[Address(RVA = "0xDD0E10", Offset = "0xDD0210", VA = "0x10DD0E10")]
		private void BANALBKGILM()
		{
			while (Physics.GetIgnoreLayerCollision(base.gameObject.layer, 0))
			{
			}
			throw new NullReferenceException();
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x00129970 File Offset: 0x00127B70
		[Token(Token = "0x600337C")]
		[Address(RVA = "0xDD30C0", Offset = "0xDD24C0", VA = "0x10DD30C0")]
		private void LIINFKPMFGD()
		{
			int layer = base.gameObject.layer;
			int msg = 0;
			int num = LayerMask.NameToLayer("Prefab Name: ");
			if (0 == 0)
			{
				int num2 = LayerMask.NameToLayer("Hidden/Post FX/Grain Generator");
			}
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			string text = Locale.GetText(msg);
			pkkidkidolc.layermask = text;
			int kkniabhmmfl = layer;
			this.KKNIABHMMFL = kkniabhmmfl;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x001299D0 File Offset: 0x00127BD0
		[Token(Token = "0x600337D")]
		[Address(RVA = "0xDD1E70", Offset = "0xDD1270", VA = "0x10DD1E70")]
		private void FPPDLCHIHEI()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider component = base.GetComponent<Collider>();
			this.JMDIGHCKDMP = component;
			bool flag;
			if (flag)
			{
				CapsuleCollider capsuleCollider = this.MELMJJADPFG.gameObject.AddComponent<CapsuleCollider>();
				Collider component2 = base.GetComponent<Collider>();
				this.JMDIGHCKDMP = component2;
			}
			Rigidbody component3 = base.GetComponent<Rigidbody>();
			this.LEAJGOJBECK = component3;
			bool flag2;
			if (flag2)
			{
				Rigidbody rigidbody = this.MELMJJADPFG.gameObject.AddComponent<Rigidbody>();
				Rigidbody component4 = base.GetComponent<Rigidbody>();
				this.LEAJGOJBECK = component4;
			}
			BoxCollider component5 = base.GetComponent<BoxCollider>();
			this.MHGBJIMMMIJ = component5;
			SphereCollider component6 = base.GetComponent<SphereCollider>();
			this.KIFIMOADHNO = component6;
			CapsuleCollider component7 = base.GetComponent<CapsuleCollider>();
			this.DEJNGMAPBCL = component7;
			this.LEAJGOJBECK.freezeRotation = true;
			this.LEAJGOJBECK.useGravity = true;
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x00129AA4 File Offset: 0x00127CA4
		[Token(Token = "0x600337E")]
		[Address(RVA = "0xDD0F60", Offset = "0xDD0360", VA = "0x10DD0F60")]
		private void MKKAKPBENJP()
		{
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x00129AB4 File Offset: 0x00127CB4
		[Token(Token = "0x600337F")]
		[Address(RVA = "0xDD1540", Offset = "0xDD0940", VA = "0x10DD1540")]
		public void CPIBNHBDHJL(Vector3 DJCHLCPEEGI)
		{
			Rigidbody leajgojbeck = this.LEAJGOJBECK;
			Vector3 vector;
			float z = vector.z;
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x00129AD8 File Offset: 0x00127CD8
		[Token(Token = "0x6003380")]
		[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
		public bool PLHBKDNKAPH()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003381")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 IKGBFMDPGJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x00129AEC File Offset: 0x00127CEC
		[Token(Token = "0x6003382")]
		[Address(RVA = "0xDD3CF0", Offset = "0xDD30F0", VA = "0x10DD3CF0")]
		private Vector3 PCJMGCMAOJE()
		{
			bool flag;
			if (flag)
			{
			}
			Bounds bounds;
			float z = bounds.center.z;
			throw new NullReferenceException();
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x00129B10 File Offset: 0x00127D10
		[Token(Token = "0x6003383")]
		[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
		public bool AACBAAHHIDB()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003384")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 GNDDHOOBLFL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x00129B24 File Offset: 0x00127D24
		[Token(Token = "0x6003385")]
		[Address(RVA = "0xDD0F60", Offset = "0xDD0360", VA = "0x10DD0F60")]
		private void GNDPCIOFJMF()
		{
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x00129B34 File Offset: 0x00127D34
		[Token(Token = "0x6003386")]
		[Address(RVA = "0xDD2160", Offset = "0xDD1560", VA = "0x10DD2160")]
		private void GJIGCMJIKBK()
		{
			int num = 0;
			int layer = base.gameObject.layer;
			int num2 = 0;
			if (!Physics.GetIgnoreLayerCollision(layer, num2))
			{
			}
			num2++;
			int num3 = LayerMask.NameToLayer("Ignore Raycast");
			if (num == 0)
			{
				int num4 = LayerMask.NameToLayer("Ignore Raycast");
			}
			string text = Locale.GetText(num);
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x00129B88 File Offset: 0x00127D88
		[Token(Token = "0x6003387")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void POLILONNNDN(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x00129B9C File Offset: 0x00127D9C
		[Token(Token = "0x6003388")]
		[Address(RVA = "0xDD20C0", Offset = "0xDD14C0", VA = "0x10DD20C0")]
		private void GIPPPDOKIHA()
		{
			int msg = 0;
			int layer = base.gameObject.layer;
			int num = LayerMask.NameToLayer("_FadeFX");
			if (0 == 0)
			{
				int num2 = LayerMask.NameToLayer("Player");
			}
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			string text = Locale.GetText(msg);
			pkkidkidolc.layermask = text;
			int kkniabhmmfl = layer;
			this.KKNIABHMMFL = kkniabhmmfl;
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x00129BFC File Offset: 0x00127DFC
		[Token(Token = "0x6003389")]
		[Address(RVA = "0xDD32F0", Offset = "0xDD26F0", VA = "0x10DD32F0")]
		private void NCEBJJDILIG()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.OIDIPIPAFCJ();
			if (this.PKKIDKIDOLC.hasDetectedHit)
			{
				this.AOOIFMIKMDE = true;
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
				return;
			}
			this.AOOIFMIKMDE = false;
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600338A")]
		[Address(RVA = "0xDD0F30", Offset = "0xDD0330", VA = "0x10DD0F30")]
		public Vector3 BNNNGMNCEFO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x00129CD4 File Offset: 0x00127ED4
		[Token(Token = "0x600338B")]
		[Address(RVA = "0xDD1650", Offset = "0xDD0A50", VA = "0x10DD1650")]
		public void DDCACPEOOKN(Vector3 DJCHLCPEEGI)
		{
			Rigidbody leajgojbeck = this.LEAJGOJBECK;
			Vector3 vector;
			float z = vector.z;
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600338C")]
		[Address(RVA = "0xDD1780", Offset = "0xDD0B80", VA = "0x10DD1780")]
		public Collider NGAOHFDGOFC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x00129CF8 File Offset: 0x00127EF8
		[Token(Token = "0x600338D")]
		[Address(RVA = "0xDD36D0", Offset = "0xDD2AD0", VA = "0x10DD36D0")]
		private void OMLCEGGANIA()
		{
			/*
An exception occurred when decompiling this method (0600338D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CMF.Mover::OMLCEGGANIA()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x00129F08 File Offset: 0x00128108
		[Token(Token = "0x600338E")]
		[Address(RVA = "0xDD2FE0", Offset = "0xDD23E0", VA = "0x10DD2FE0")]
		public void KPIIMEKFPBM()
		{
			int kkniabhmmfl = this.KKNIABHMMFL;
			int layer = base.gameObject.layer;
			if (kkniabhmmfl != layer)
			{
				int msg = 0;
				int layer2 = base.gameObject.layer;
				int num = LayerMask.NameToLayer("_FadeFX");
				if (0 == 0)
				{
					int num2 = LayerMask.NameToLayer("Player");
				}
				Sensor pkkidkidolc = this.PKKIDKIDOLC;
				string text = Locale.GetText(msg);
				pkkidkidolc.layermask = text;
			}
			this.CMGPADGBMCE();
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x00129F7C File Offset: 0x0012817C
		[Token(Token = "0x600338F")]
		[Address(RVA = "0xDD0F70", Offset = "0xDD0370", VA = "0x10DD0F70")]
		private void CBKJEGDGFCO()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.KPAIKPLILBP();
			bool hasDetectedHit = this.PKKIDKIDOLC.hasDetectedHit;
			this.AOOIFMIKMDE = true;
			if (hasDetectedHit)
			{
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
			}
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003390")]
		[Address(RVA = "0xDD0F30", Offset = "0xDD0330", VA = "0x10DD0F30")]
		public Vector3 OLJHEBHAPMA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x0012A050 File Offset: 0x00128250
		[Token(Token = "0x6003391")]
		[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
		public bool IsGrounded()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x0012A064 File Offset: 0x00128264
		[Token(Token = "0x6003392")]
		[Address(RVA = "0xDD1270", Offset = "0xDD0670", VA = "0x10DD1270")]
		public void DFFHFCDEOIM(float HIFIGBCELEA)
		{
			this.colliderHeight = HIFIGBCELEA;
			this.RecalculateColliderDimensions();
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x0012A080 File Offset: 0x00128280
		[Token(Token = "0x6003393")]
		[Address(RVA = "0xDD1940", Offset = "0xDD0D40", VA = "0x10DD1940")]
		private void EHHNEIHCJJF()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.PKOLPBDAHLI();
			if (this.PKKIDKIDOLC.hasDetectedHit)
			{
				this.AOOIFMIKMDE = true;
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
				return;
			}
			this.AOOIFMIKMDE = false;
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x0012A158 File Offset: 0x00128358
		[Token(Token = "0x6003394")]
		[Address(RVA = "0xDD0F60", Offset = "0xDD0360", VA = "0x10DD0F60")]
		private void BOMDKMNAHAB()
		{
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x0012A168 File Offset: 0x00128368
		[Token(Token = "0x6003395")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void GONLEDFOBGI(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x0012A17C File Offset: 0x0012837C
		[Token(Token = "0x6003396")]
		[Address(RVA = "0xDD2D90", Offset = "0xDD2190", VA = "0x10DD2D90")]
		private void JIPONAANHIL()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.IHEOFGJKPJL();
			bool hasDetectedHit = this.PKKIDKIDOLC.hasDetectedHit;
			this.AOOIFMIKMDE = true;
			if (hasDetectedHit)
			{
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
			}
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x0012A250 File Offset: 0x00128450
		[Token(Token = "0x6003397")]
		[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
		public bool MGNEEMHEMNN()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x0012A264 File Offset: 0x00128464
		[Token(Token = "0x6003398")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void SetExtendSensorRange(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x0012A278 File Offset: 0x00128478
		[Token(Token = "0x6003399")]
		[Address(RVA = "0xDD4860", Offset = "0xDD3C60", VA = "0x10DD4860")]
		public void SetVelocity(Vector3 DJCHLCPEEGI)
		{
			Rigidbody leajgojbeck = this.LEAJGOJBECK;
			Vector3 vector;
			float z = vector.z;
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600339A")]
		[Address(RVA = "0xDD1BA0", Offset = "0xDD0FA0", VA = "0x10DD1BA0")]
		public Collider EKBGPNDMFGP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x0012A29C File Offset: 0x0012849C
		[Token(Token = "0x600339B")]
		[Address(RVA = "0xDD12F0", Offset = "0xDD06F0", VA = "0x10DD12F0")]
		private void CMGPADGBMCE()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.OIDIPIPAFCJ();
			bool hasDetectedHit = this.PKKIDKIDOLC.hasDetectedHit;
			this.AOOIFMIKMDE = false;
			if (hasDetectedHit)
			{
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
			}
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x0012A370 File Offset: 0x00128570
		[Token(Token = "0x600339C")]
		[Address(RVA = "0xDD35D0", Offset = "0xDD29D0", VA = "0x10DD35D0")]
		public void NEDIMBALKBG()
		{
			int kkniabhmmfl = this.KKNIABHMMFL;
			int layer = base.gameObject.layer;
			if (kkniabhmmfl != layer)
			{
				this.LIINFKPMFGD();
			}
			this.EHHNEIHCJJF();
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600339D")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 KNJNJKDMOJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x0012A3A8 File Offset: 0x001285A8
		[Token(Token = "0x600339E")]
		[Address(RVA = "0xDD3270", Offset = "0xDD2670", VA = "0x10DD3270")]
		public void MEBPLDHGGAB(float BLBBFNHIIEO)
		{
			this.RecalculateColliderDimensions();
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x0012A3BC File Offset: 0x001285BC
		[Token(Token = "0x600339F")]
		[Address(RVA = "0xDD3C30", Offset = "0xDD3030", VA = "0x10DD3C30")]
		private Vector3 PAKKCMJIKDH()
		{
			bool flag;
			if (flag)
			{
			}
			Bounds bounds;
			float z = bounds.center.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x0012A3E0 File Offset: 0x001285E0
		[Token(Token = "0x60033A0")]
		[Address(RVA = "0xDD29C0", Offset = "0xDD1DC0", VA = "0x10DD29C0")]
		private void IAEBPENEIIL()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.OIDIPIPAFCJ();
			bool hasDetectedHit = this.PKKIDKIDOLC.hasDetectedHit;
			this.AOOIFMIKMDE = false;
			if (hasDetectedHit)
			{
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
			}
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x0012A4B4 File Offset: 0x001286B4
		[Token(Token = "0x60033A1")]
		[Address(RVA = "0xDD2CD0", Offset = "0xDD20D0", VA = "0x10DD2CD0")]
		private Vector3 JGJAFMGHMDE()
		{
			bool flag;
			if (flag)
			{
			}
			Bounds bounds;
			float z = bounds.center.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x0012A4D8 File Offset: 0x001286D8
		[Token(Token = "0x60033A2")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void FLBKAFEBNBN(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x0012A4EC File Offset: 0x001286EC
		[Token(Token = "0x60033A3")]
		[Address(RVA = "0xDD4040", Offset = "0xDD3440", VA = "0x10DD4040")]
		public void RecalculateColliderDimensions()
		{
			/*
An exception occurred when decompiling this method (060033A3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CMF.Mover::RecalculateColliderDimensions()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x0012A764 File Offset: 0x00128964
		[Token(Token = "0x60033A4")]
		[Address(RVA = "0xDD0E70", Offset = "0xDD0270", VA = "0x10DD0E70")]
		private Vector3 BBCNJEIOOEK()
		{
			bool flag;
			if (flag)
			{
			}
			Bounds bounds;
			float z = bounds.center.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x0012A788 File Offset: 0x00128988
		[Token(Token = "0x60033A5")]
		[Address(RVA = "0xDD1D80", Offset = "0xDD1180", VA = "0x10DD1D80")]
		public void FJPPNBFOANB(Vector3 DJCHLCPEEGI)
		{
			Rigidbody leajgojbeck = this.LEAJGOJBECK;
			Vector3 vector;
			float z = vector.z;
		}

		// Token: 0x060033A6 RID: 13222 RVA: 0x0012A7AC File Offset: 0x001289AC
		[Token(Token = "0x60033A6")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void FDBCMCBBOCE(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x0012A7C0 File Offset: 0x001289C0
		[Token(Token = "0x60033A7")]
		[Address(RVA = "0xDD17E0", Offset = "0xDD0BE0", VA = "0x10DD17E0")]
		public void DIHNENFAFCB()
		{
			int kkniabhmmfl = this.KKNIABHMMFL;
			int layer = base.gameObject.layer;
			if (kkniabhmmfl != layer)
			{
				int msg = 0;
				int layer2 = base.gameObject.layer;
				int num = LayerMask.NameToLayer("TRUE");
				if (0 == 0)
				{
					int num2 = LayerMask.NameToLayer("FurColorR");
				}
				Sensor pkkidkidolc = this.PKKIDKIDOLC;
				string text = Locale.GetText(msg);
				pkkidkidolc.layermask = text;
			}
			this.JIPONAANHIL();
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x0012A834 File Offset: 0x00128A34
		[Token(Token = "0x60033A8")]
		[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
		public bool MONGHBFHAPB()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x0012A848 File Offset: 0x00128A48
		[Token(Token = "0x60033A9")]
		[Address(RVA = "0xDD0F60", Offset = "0xDD0360", VA = "0x10DD0F60")]
		private void CNACGEKMAOL()
		{
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x0012A858 File Offset: 0x00128A58
		[Token(Token = "0x60033AA")]
		[Address(RVA = "0xDD1C00", Offset = "0xDD1000", VA = "0x10DD1C00")]
		private Vector3 FDCNIMFGEBE()
		{
			bool flag;
			if (flag)
			{
			}
			Bounds bounds;
			float z = bounds.center.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x0012A87C File Offset: 0x00128A7C
		[Token(Token = "0x60033AB")]
		[Address(RVA = "0xDD4920", Offset = "0xDD3D20", VA = "0x10DD4920")]
		public Mover()
		{
			float z = Vector3.zero.z;
			this.colliderOffset.z = z;
			this.OHHJGFCLEMB = 0.8f;
			this.sensorArrayRows = (int)((ulong)1L);
			this.sensorArrayRayCount = (int)((ulong)6L);
			this.IEMGENCHKNB = true;
			float z2 = Vector3.zero.z;
			this.NBEMCNACGGM.z = z2;
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x0012A8FC File Offset: 0x00128AFC
		[Token(Token = "0x60033AC")]
		[Address(RVA = "0xDD47E0", Offset = "0xDD3BE0", VA = "0x10DD47E0")]
		public void SetStepHeightRatio(float BLBBFNHIIEO)
		{
			this.RecalculateColliderDimensions();
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x0012A910 File Offset: 0x00128B10
		[Token(Token = "0x60033AD")]
		[Address(RVA = "0xDD3DB0", Offset = "0xDD31B0", VA = "0x10DD3DB0")]
		private void PKBNKHELAJO()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.OIDIPIPAFCJ();
			if (this.PKKIDKIDOLC.hasDetectedHit)
			{
				this.AOOIFMIKMDE = true;
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
				return;
			}
			this.AOOIFMIKMDE = false;
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033AE")]
		[Address(RVA = "0xDD0F30", Offset = "0xDD0330", VA = "0x10DD0F30")]
		public Vector3 OKEJDKBOMGO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x0012A9E8 File Offset: 0x00128BE8
		[Token(Token = "0x60033AF")]
		[Address(RVA = "0xDD2000", Offset = "0xDD1400", VA = "0x10DD2000")]
		public void GHCDHKBJPKP(Vector3 DJCHLCPEEGI)
		{
			Rigidbody leajgojbeck = this.LEAJGOJBECK;
			Vector3 vector;
			float z = vector.z;
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x0012AA0C File Offset: 0x00128C0C
		[Token(Token = "0x60033B0")]
		[Address(RVA = "0xDD1600", Offset = "0xDD0A00", VA = "0x10DD1600")]
		public void CheckForGround()
		{
			int kkniabhmmfl = this.KKNIABHMMFL;
			int layer = base.gameObject.layer;
			if (kkniabhmmfl != layer)
			{
				this.GJIGCMJIKBK();
			}
			this.EHHNEIHCJJF();
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x0012AA44 File Offset: 0x00128C44
		[Token(Token = "0x60033B1")]
		[Address(RVA = "0xDD3670", Offset = "0xDD2A70", VA = "0x10DD3670")]
		private void OHNPHOEGIEP()
		{
			bool ignoreLayerCollision = Physics.GetIgnoreLayerCollision(base.gameObject.layer, 0);
			throw new NullReferenceException();
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x0012AA68 File Offset: 0x00128C68
		[Token(Token = "0x60033B2")]
		[Address(RVA = "0xDD3BC0", Offset = "0xDD2FC0", VA = "0x10DD3BC0")]
		private void OnValidate()
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.RecalculateColliderDimensions();
			}
			if (this.sensorType == Sensor.MPNHLJMANLG.RaycastArray)
			{
				ulong pcnlnklnfnh;
				Vector3[] array = Sensor.FHIAKGDOFMG((int)pcnlnklnfnh, 0, false, 0f);
				this.raycastArrayPreviewPositions = array;
			}
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x0012AAB0 File Offset: 0x00128CB0
		[Token(Token = "0x60033B3")]
		[Address(RVA = "0xDD11C0", Offset = "0xDD05C0", VA = "0x10DD11C0")]
		public void CCFDALCFAGA(float BLBBFNHIIEO)
		{
			this.HJOHDOFLAFI();
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x0012AAC4 File Offset: 0x00128CC4
		[Token(Token = "0x60033B4")]
		[Address(RVA = "0xDD1270", Offset = "0xDD0670", VA = "0x10DD1270")]
		public void CIJBBKCJNEN(float HIFIGBCELEA)
		{
			this.colliderHeight = HIFIGBCELEA;
			this.RecalculateColliderDimensions();
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x0012AAE0 File Offset: 0x00128CE0
		[Token(Token = "0x60033B5")]
		[Address(RVA = "0xDD3160", Offset = "0xDD2560", VA = "0x10DD3160")]
		private void LLDLNPHMCKG()
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.HJOHDOFLAFI();
			}
			if (this.sensorType == Sensor.MPNHLJMANLG.RaycastArray)
			{
				ulong pcnlnklnfnh;
				Vector3[] array = Sensor.GKKACEIPBMI((int)pcnlnklnfnh, 0, false, 0f);
				this.raycastArrayPreviewPositions = array;
			}
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x0012AB28 File Offset: 0x00128D28
		[Token(Token = "0x60033B6")]
		[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
		public bool NFLJGFGLIJJ()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x0012AB3C File Offset: 0x00128D3C
		[Token(Token = "0x60033B7")]
		[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
		public void JDOMJEDMAEP(bool JHFKEIOLPFP)
		{
			this.IEMGENCHKNB = JHFKEIOLPFP;
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x0012AB50 File Offset: 0x00128D50
		[Token(Token = "0x60033B8")]
		[Address(RVA = "0xDD3200", Offset = "0xDD2600", VA = "0x10DD3200")]
		private void MBEHCBLPNEA()
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.RecalculateColliderDimensions();
			}
			if (this.sensorType == Sensor.MPNHLJMANLG.RaycastArray)
			{
				ulong pcnlnklnfnh;
				Vector3[] array = Sensor.GKKACEIPBMI((int)pcnlnklnfnh, 0, false, 0f);
				this.raycastArrayPreviewPositions = array;
			}
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x0012AB98 File Offset: 0x00128D98
		[Token(Token = "0x60033B9")]
		[Address(RVA = "0xDD2C10", Offset = "0xDD2010", VA = "0x10DD2C10")]
		private Vector3 JEONMDHMBOH()
		{
			bool flag;
			if (flag)
			{
			}
			Bounds bounds;
			float z = bounds.center.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033BA")]
		[Address(RVA = "0xDD1240", Offset = "0xDD0640", VA = "0x10DD1240")]
		public Vector3 HFLGIMIEOHN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x0012ABBC File Offset: 0x00128DBC
		[Token(Token = "0x60033BB")]
		[Address(RVA = "0xDD2230", Offset = "0xDD1630", VA = "0x10DD2230")]
		public void HJOHDOFLAFI()
		{
			/*
An exception occurred when decompiling this method (060033BB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void CMF.Mover::HJOHDOFLAFI()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x0012AE2C File Offset: 0x0012902C
		[Token(Token = "0x60033BC")]
		[Address(RVA = "0xDD0910", Offset = "0xDCFD10", VA = "0x10DD0910")]
		private void ACJMOIGANJM()
		{
			float z = Vector3.zero.z;
			Sensor pkkidkidolc = this.PKKIDKIDOLC;
			this.NBEMCNACGGM.z = z;
			if (!this.IEMGENCHKNB)
			{
				float kbmnhghggmf = this.KBMNHGHGGMF;
				pkkidkidolc.castLength = kbmnhghggmf;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float num = this.colliderHeight;
			Vector3 localScale = melmjjadpfg.localScale;
			float castLength;
			pkkidkidolc.castLength = castLength;
			this.PKKIDKIDOLC.KPAIKPLILBP();
			if (this.PKKIDKIDOLC.hasDetectedHit)
			{
				this.AOOIFMIKMDE = false;
				Vector3 localScale2 = this.MELMJJADPFG.localScale;
				Vector3 localScale3 = this.MELMJJADPFG.localScale;
				Vector3 up = this.MELMJJADPFG.up;
				float fixedDeltaTime = Time.fixedDeltaTime;
				Vector3 vector;
				float z2 = vector.z;
				this.NBEMCNACGGM.z = z2;
				return;
			}
			this.AOOIFMIKMDE = true;
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x0012AF04 File Offset: 0x00129104
		[Token(Token = "0x60033BD")]
		[Address(RVA = "0xDD1E40", Offset = "0xDD1240", VA = "0x10DD1E40")]
		private void FMHIPLNLOJH()
		{
			if (this.isInDebugMode && this.PKKIDKIDOLC != 0)
			{
				return;
			}
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x0012AF24 File Offset: 0x00129124
		[Token(Token = "0x60033BE")]
		[Address(RVA = "0xDD08A0", Offset = "0xDCFCA0", VA = "0x10DD08A0")]
		private void AAAGOJBHHCH()
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.HJOHDOFLAFI();
			}
			if (this.sensorType == Sensor.MPNHLJMANLG.Raycast)
			{
				ulong pcnlnklnfnh;
				Vector3[] array = Sensor.OLHCPHMFEJC((int)pcnlnklnfnh, 0, false, 0f);
				this.raycastArrayPreviewPositions = array;
			}
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x0012AF6C File Offset: 0x0012916C
		[Token(Token = "0x60033BF")]
		[Address(RVA = "0xDD47D0", Offset = "0xDD3BD0", VA = "0x10DD47D0")]
		private void Reset()
		{
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x0012AF7C File Offset: 0x0012917C
		[Token(Token = "0x60033C0")]
		[Address(RVA = "0xDD3550", Offset = "0xDD2950", VA = "0x10DD3550")]
		public void NDGKIIPIFGJ(float BLBBFNHIIEO)
		{
			this.RecalculateColliderDimensions();
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x0012AF90 File Offset: 0x00129190
		[Token(Token = "0x60033C1")]
		[Address(RVA = "0xDD0DA0", Offset = "0xDD01A0", VA = "0x10DD0DA0")]
		private void Awake()
		{
			this.AFGFPJLGMNJ();
			Transform melmjjadpfg = this.MELMJJADPFG;
			Collider jmdighckdmp = this.JMDIGHCKDMP;
			Sensor pkkidkidolc = new Sensor(melmjjadpfg, jmdighckdmp);
			this.PKKIDKIDOLC = pkkidkidolc;
			this.RecalculateColliderDimensions();
			this.OMLCEGGANIA();
		}

		// Token: 0x0400086F RID: 2159
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400086F")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4A200", Offset = "0x49600")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4A200", Offset = "0x49600")]
		public float stepHeightRatio = 0.25f;

		// Token: 0x04000870 RID: 2160
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000870")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4A2E0", Offset = "0x496E0")]
		public float colliderHeight = 2f;

		// Token: 0x04000871 RID: 2161
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000871")]
		[SerializeField]
		public float colliderThickness = 1f;

		// Token: 0x04000872 RID: 2162
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000872")]
		[SerializeField]
		public Vector3 colliderOffset;

		// Token: 0x04000873 RID: 2163
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000873")]
		private BoxCollider MHGBJIMMMIJ;

		// Token: 0x04000874 RID: 2164
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000874")]
		private SphereCollider KIFIMOADHNO;

		// Token: 0x04000875 RID: 2165
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000875")]
		private CapsuleCollider DEJNGMAPBCL;

		// Token: 0x04000876 RID: 2166
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000876")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4A5F0", Offset = "0x499F0")]
		public Sensor.MPNHLJMANLG sensorType;

		// Token: 0x04000877 RID: 2167
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000877")]
		private float OHHJGFCLEMB;

		// Token: 0x04000878 RID: 2168
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000878")]
		private int KKNIABHMMFL;

		// Token: 0x04000879 RID: 2169
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000879")]
		[SerializeField]
		public bool isInDebugMode;

		// Token: 0x0400087A RID: 2170
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400087A")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x4A690", Offset = "0x49A90")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4A690", Offset = "0x49A90")]
		public int sensorArrayRows;

		// Token: 0x0400087B RID: 2171
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400087B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x4A8F0", Offset = "0x49CF0")]
		public int sensorArrayRayCount;

		// Token: 0x0400087C RID: 2172
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400087C")]
		[SerializeField]
		public bool sensorArrayRowsAreOffset;

		// Token: 0x0400087D RID: 2173
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400087D")]
		[HideInInspector]
		public Vector3[] raycastArrayPreviewPositions;

		// Token: 0x0400087E RID: 2174
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400087E")]
		private bool AOOIFMIKMDE;

		// Token: 0x0400087F RID: 2175
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x400087F")]
		private bool IEMGENCHKNB;

		// Token: 0x04000880 RID: 2176
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000880")]
		private float KBMNHGHGGMF;

		// Token: 0x04000881 RID: 2177
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000881")]
		private Vector3 NBEMCNACGGM;

		// Token: 0x04000882 RID: 2178
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000882")]
		private Collider JMDIGHCKDMP;

		// Token: 0x04000883 RID: 2179
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000883")]
		private Rigidbody LEAJGOJBECK;

		// Token: 0x04000884 RID: 2180
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000884")]
		private Transform MELMJJADPFG;

		// Token: 0x04000885 RID: 2181
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000885")]
		private Sensor PKKIDKIDOLC;
	}
}
