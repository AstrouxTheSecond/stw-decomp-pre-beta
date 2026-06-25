using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace ArchieAndrews.PrefabBrush
{
	// Token: 0x02000151 RID: 337
	[Token(Token = "0x2000151")]
	[CreateAssetMenu]
	[Serializable]
	public class PB_SaveObject : ScriptableObject
	{
		// Token: 0x060038C8 RID: 14536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038C8")]
		[Address(RVA = "0xDBD150", Offset = "0xDBC550", VA = "0x10DBD150")]
		public List<PB_PrefabData> EPJBKPCNDOG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x0013A3BC File Offset: 0x001385BC
		[Token(Token = "0x60038C9")]
		[Address(RVA = "0xDBE6E0", Offset = "0xDBDAE0", VA = "0x10DBE6E0")]
		public void MDPPDHLFEFI(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = false;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038CA")]
		[Address(RVA = "0xDBE380", Offset = "0xDBD780", VA = "0x10DBE380")]
		public void LKCEOGMCICO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038CB")]
		[Address(RVA = "0xDBE480", Offset = "0xDBD880", VA = "0x10DBE480")]
		public void LNGBINDPGIF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038CC")]
		[Address(RVA = "0xDBE750", Offset = "0xDBDB50", VA = "0x10DBE750")]
		public List<PB_PrefabData> MIFDKLJDONA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038CD")]
		[Address(RVA = "0xDBCEF0", Offset = "0xDBC2F0", VA = "0x10DBCEF0")]
		public void CHGMFCFMDJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038CE")]
		[Address(RVA = "0xDBD870", Offset = "0xDBCC70", VA = "0x10DBD870")]
		public void GPHCMHKIKAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x0013A3F4 File Offset: 0x001385F4
		[Token(Token = "0x60038CF")]
		[Address(RVA = "0xDBDA70", Offset = "0xDBCE70", VA = "0x10DBDA70")]
		public void HEDFOIJNOKB(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x0013A42C File Offset: 0x0013862C
		[Token(Token = "0x60038D0")]
		[Address(RVA = "0xDBEF90", Offset = "0xDBE390", VA = "0x10DBEF90")]
		public PB_SaveObject()
		{
			List<GameObject> list = new List();
			this.prefabList = list;
			List<PB_PrefabData> list2 = new List();
			this.prefabData = list2;
			this.brushSize = 1f;
			this.minBrushSize = 0.1f;
			this.maxBrushSize = 20f;
			this.paintDeltaDistance = 0.4f;
			this.maxPaintDeltaDistance = 3f;
			this.minPaintDeltaDistance = 0.1f;
			this.prefabsPerStroke = (int)((ulong)1L);
			this.maxprefabsPerStroke = (int)((ulong)20L);
			this.minprefabsPerStroke = (int)((ulong)1L);
			this.spawnHeight = 10f;
			this.addRigidbodyToPaintedPrefab = true;
			this.physicsIterations = 100f;
			this.rotationSensitivity = 10f;
			this.minScale = 1f;
			this.maxScale = 1f;
			this.minXScale = 1f;
			this.maxXScale = 1f;
			this.minYScale = 1f;
			this.maxYScale = 1f;
			this.minZScale = 1f;
			this.maxZScale = 1f;
			List<GameObject> list3 = new List();
			this.parentList = list3;
			this.eraseBrushSize = 1f;
			this.minEraseBrushSize = 0.1f;
			this.maxEraseBrushSize = 20f;
			this.paintBrushHotKey = (KeyCode)((ulong)112L);
			this.paintBrushHoldKey = true;
			this.removeBrushHotKey = (KeyCode)((ulong)306L);
			this.removeBrushHoldKey = true;
			this.disableBrushHotKey = (KeyCode)((ulong)105L);
			this.disableBrushHoldKey = true;
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x0013A598 File Offset: 0x00138798
		[Token(Token = "0x60038D1")]
		[Address(RVA = "0xDBC920", Offset = "0xDBBD20", VA = "0x10DBC920")]
		public void BAMCDDBAMMD(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x0013A5D0 File Offset: 0x001387D0
		[Token(Token = "0x60038D2")]
		[Address(RVA = "0xDBE210", Offset = "0xDBD610", VA = "0x10DBE210")]
		public void LCPJABIFAJE(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x0013A608 File Offset: 0x00138808
		[Token(Token = "0x60038D3")]
		[Address(RVA = "0xDBE910", Offset = "0xDBDD10", VA = "0x10DBE910")]
		public void NFLDKNJDPBL(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038D4")]
		[Address(RVA = "0xDBD4D0", Offset = "0xDBC8D0", VA = "0x10DBD4D0")]
		public void GEMPALEAOCK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038D5")]
		[Address(RVA = "0xDBC530", Offset = "0xDBB930", VA = "0x10DBC530")]
		public void AALLFEEDFHD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038D6")]
		[Address(RVA = "0xDBC860", Offset = "0xDBBC60", VA = "0x10DBC860")]
		public List<PB_PrefabData> APJFCHDOACL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038D7")]
		[Address(RVA = "0xDBCD20", Offset = "0xDBC120", VA = "0x10DBCD20")]
		public void CCMAKJCLDIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038D8")]
		[Address(RVA = "0xDBDC30", Offset = "0xDBD030", VA = "0x10DBDC30")]
		public List<PB_PrefabData> INHNLNCOBNA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038D9")]
		[Address(RVA = "0xDBECB0", Offset = "0xDBE0B0", VA = "0x10DBECB0")]
		public void OHAOHIBNGMM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038DA")]
		[Address(RVA = "0xDBDB50", Offset = "0xDBCF50", VA = "0x10DBDB50")]
		public List<PB_PrefabData> IGDHDLLGDGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x0013A640 File Offset: 0x00138840
		[Token(Token = "0x60038DB")]
		[Address(RVA = "0xDBD070", Offset = "0xDBC470", VA = "0x10DBD070")]
		public void EIMPIADCOBJ(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = false;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038DC")]
		[Address(RVA = "0xDBDD80", Offset = "0xDBD180", VA = "0x10DBDD80")]
		public List<PB_PrefabData> JIDIDDBCPCN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x0013A678 File Offset: 0x00138878
		[Token(Token = "0x60038DD")]
		[Address(RVA = "0xDBEF20", Offset = "0xDBE320", VA = "0x10DBEF20")]
		public void OMLCGJOGCCN(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = false;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x0013A6B0 File Offset: 0x001388B0
		[Token(Token = "0x60038DE")]
		[Address(RVA = "0xDBC990", Offset = "0xDBBD90", VA = "0x10DBC990")]
		public void BKLADOFKJKI(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038DF")]
		[Address(RVA = "0xDBCE10", Offset = "0xDBC210", VA = "0x10DBCE10")]
		public List<PB_PrefabData> CGNOPBFGLOM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038E0")]
		[Address(RVA = "0xDBD7B0", Offset = "0xDBCBB0", VA = "0x10DBD7B0")]
		public List<PB_PrefabData> GMECMFACFAJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x0013A6E8 File Offset: 0x001388E8
		[Token(Token = "0x60038E1")]
		[Address(RVA = "0xDBDAE0", Offset = "0xDBCEE0", VA = "0x10DBDAE0")]
		public void HPHDIKHMAHJ(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x0013A720 File Offset: 0x00138920
		[Token(Token = "0x60038E2")]
		[Address(RVA = "0xDBD000", Offset = "0xDBC400", VA = "0x10DBD000")]
		public void DLCNIFDIPEL(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = false;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038E3")]
		[Address(RVA = "0xDBD970", Offset = "0xDBCD70", VA = "0x10DBD970")]
		public void HDHBKLCOKHN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038E4")]
		[Address(RVA = "0xDBDF50", Offset = "0xDBD350", VA = "0x10DBDF50")]
		public List<PB_PrefabData> JLAOHKBPFPI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x0013A758 File Offset: 0x00138958
		[Token(Token = "0x60038E5")]
		[Address(RVA = "0xDBC710", Offset = "0xDBBB10", VA = "0x10DBC710")]
		public void AOIDDGPIPBJ(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x0013A790 File Offset: 0x00138990
		[Token(Token = "0x60038E6")]
		[Address(RVA = "0xDBD0E0", Offset = "0xDBC4E0", VA = "0x10DBD0E0")]
		public void EJFIJNDFDAO(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038E7")]
		[Address(RVA = "0xDBEAE0", Offset = "0xDBDEE0", VA = "0x10DBEAE0")]
		public void ODMFJGDENDC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038E8")]
		[Address(RVA = "0xDBCB60", Offset = "0xDBBF60", VA = "0x10DBCB60")]
		public List<PB_PrefabData> BMEPNNMFMCG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038E9")]
		[Address(RVA = "0xDBC620", Offset = "0xDBBA20", VA = "0x10DBC620")]
		public void ABIKOHAMFED()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x0013A7C8 File Offset: 0x001389C8
		[Token(Token = "0x60038EA")]
		[Address(RVA = "0xDBE670", Offset = "0xDBDA70", VA = "0x10DBE670")]
		public void MAKFAFAJKPA(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038EB")]
		[Address(RVA = "0xDBEDC0", Offset = "0xDBE1C0", VA = "0x10DBEDC0")]
		public void OILNFJPHKEP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038EC")]
		[Address(RVA = "0xDBE120", Offset = "0xDBD520", VA = "0x10DBE120")]
		public void LAIBKPEAEPC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038ED")]
		[Address(RVA = "0xDBD230", Offset = "0xDBC630", VA = "0x10DBD230")]
		public void FJEKNBNONPH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x0013A800 File Offset: 0x00138A00
		[Token(Token = "0x60038EE")]
		[Address(RVA = "0xDBE980", Offset = "0xDBDD80", VA = "0x10DBE980")]
		public void NIDGDOAGLKP(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038EF")]
		[Address(RVA = "0xDBE590", Offset = "0xDBD990", VA = "0x10DBE590")]
		public List<PB_PrefabData> MAGOOCDCKAD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F0")]
		[Address(RVA = "0xDBD6B0", Offset = "0xDBCAB0", VA = "0x10DBD6B0")]
		public void GJOJNLFOIFO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F1")]
		[Address(RVA = "0xDBD330", Offset = "0xDBC730", VA = "0x10DBD330")]
		public List<PB_PrefabData> FKOJMBGPLOF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F2")]
		[Address(RVA = "0xDBE280", Offset = "0xDBD680", VA = "0x10DBE280")]
		public void LEELBPJBBED()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F3")]
		[Address(RVA = "0xDBD410", Offset = "0xDBC810", VA = "0x10DBD410")]
		public List<PB_PrefabData> GBNKDBDGPFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x0013A838 File Offset: 0x00138A38
		[Token(Token = "0x60038F4")]
		[Address(RVA = "0xDBDD10", Offset = "0xDBD110", VA = "0x10DBDD10")]
		public void INOCLAEHKJM(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = false;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F5")]
		[Address(RVA = "0xDBCC40", Offset = "0xDBC040", VA = "0x10DBCC40")]
		public List<PB_PrefabData> CAKGOAPEAIE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x0013A870 File Offset: 0x00138A70
		[Token(Token = "0x60038F6")]
		[Address(RVA = "0xDBEEB0", Offset = "0xDBE2B0", VA = "0x10DBEEB0")]
		public void OIPNOCCFIMG(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F7")]
		[Address(RVA = "0xDBCA70", Offset = "0xDBBE70", VA = "0x10DBCA70")]
		public void BLDNAEOEJCA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x0013A8A8 File Offset: 0x00138AA8
		[Token(Token = "0x60038F8")]
		[Address(RVA = "0xDBE830", Offset = "0xDBDC30", VA = "0x10DBE830")]
		public void MNGLMJEFNBM(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038F9")]
		[Address(RVA = "0xDBE9F0", Offset = "0xDBDDF0", VA = "0x10DBE9F0")]
		public void NPACMPGJDKK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038FA")]
		[Address(RVA = "0xDBD5C0", Offset = "0xDBC9C0", VA = "0x10DBD5C0")]
		public void GHBALDLANBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038FB")]
		[Address(RVA = "0xDBE010", Offset = "0xDBD410", VA = "0x10DBE010")]
		public void LAHKCDODILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x0013A8E0 File Offset: 0x00138AE0
		[Token(Token = "0x60038FC")]
		[Address(RVA = "0xDBE8A0", Offset = "0xDBDCA0", VA = "0x10DBE8A0")]
		public void MOHBPFFFFCF(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038FD")]
		[Address(RVA = "0xDBEBF0", Offset = "0xDBDFF0", VA = "0x10DBEBF0")]
		public List<PB_PrefabData> OEMFJBFCBDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038FE")]
		[Address(RVA = "0xDBC780", Offset = "0xDBBB80", VA = "0x10DBC780")]
		public List<PB_PrefabData> APINIJNKANN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60038FF")]
		[Address(RVA = "0xDBDE60", Offset = "0xDBD260", VA = "0x10DBDE60")]
		public void JJGCGJBGMHE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x0013A918 File Offset: 0x00138B18
		[Token(Token = "0x6003900")]
		[Address(RVA = "0xDBCA00", Offset = "0xDBBE00", VA = "0x10DBCA00")]
		public void BKNPEOGJIIP(GameObject FLMPAJJHMKE)
		{
			PB_PrefabData pb_PrefabData = new PB_PrefabData();
			pb_PrefabData.selected = true;
			pb_PrefabData.prefab = FLMPAJJHMKE;
			pb_PrefabData.selected = true;
			List<PB_PrefabData> list = this.prefabData;
		}

		// Token: 0x04000943 RID: 2371
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000943")]
		public List<GameObject> prefabList;

		// Token: 0x04000944 RID: 2372
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000944")]
		public List<PB_PrefabData> prefabData;

		// Token: 0x04000945 RID: 2373
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000945")]
		public GLPKMDKKOPC paintType;

		// Token: 0x04000946 RID: 2374
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000946")]
		public float brushSize;

		// Token: 0x04000947 RID: 2375
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000947")]
		public float minBrushSize;

		// Token: 0x04000948 RID: 2376
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000948")]
		public float maxBrushSize;

		// Token: 0x04000949 RID: 2377
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000949")]
		public float paintDeltaDistance;

		// Token: 0x0400094A RID: 2378
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400094A")]
		public float maxPaintDeltaDistance;

		// Token: 0x0400094B RID: 2379
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400094B")]
		public float minPaintDeltaDistance;

		// Token: 0x0400094C RID: 2380
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400094C")]
		public int prefabsPerStroke;

		// Token: 0x0400094D RID: 2381
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400094D")]
		public int maxprefabsPerStroke;

		// Token: 0x0400094E RID: 2382
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400094E")]
		public int minprefabsPerStroke;

		// Token: 0x0400094F RID: 2383
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400094F")]
		public float spawnHeight;

		// Token: 0x04000950 RID: 2384
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000950")]
		public bool addRigidbodyToPaintedPrefab;

		// Token: 0x04000951 RID: 2385
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000951")]
		public float physicsIterations;

		// Token: 0x04000952 RID: 2386
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000952")]
		public bool checkLayer;

		// Token: 0x04000953 RID: 2387
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000953")]
		public bool checkTag;

		// Token: 0x04000954 RID: 2388
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000954")]
		public bool checkSlope;

		// Token: 0x04000955 RID: 2389
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000955")]
		public bool ignorePaintedPrefabs;

		// Token: 0x04000956 RID: 2390
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000956")]
		public bool ignoreTriggers;

		// Token: 0x04000957 RID: 2391
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000957")]
		public JHNGBHPBBEK chainPivotAxis;

		// Token: 0x04000958 RID: 2392
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000958")]
		public JHNGBHPBBEK chainDirection;

		// Token: 0x04000959 RID: 2393
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000959")]
		public int requiredTagMask;

		// Token: 0x0400095A RID: 2394
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400095A")]
		public int requiredLayerMask;

		// Token: 0x0400095B RID: 2395
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400095B")]
		public float minRequiredSlope;

		// Token: 0x0400095C RID: 2396
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400095C")]
		public float maxRequiredSlope;

		// Token: 0x0400095D RID: 2397
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400095D")]
		public Vector3 prefabOriginOffset;

		// Token: 0x0400095E RID: 2398
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400095E")]
		public Vector3 prefabRotationOffset;

		// Token: 0x0400095F RID: 2399
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400095F")]
		public PLPEPHOOCLM draggingAction;

		// Token: 0x04000960 RID: 2400
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000960")]
		public JHNGBHPBBEK rotationAxis;

		// Token: 0x04000961 RID: 2401
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000961")]
		public float rotationSensitivity;

		// Token: 0x04000962 RID: 2402
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000962")]
		public PDLIOCPGMKD parentingStyle;

		// Token: 0x04000963 RID: 2403
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000963")]
		public GameObject parent;

		// Token: 0x04000964 RID: 2404
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000964")]
		public bool rotateToMatchSurface;

		// Token: 0x04000965 RID: 2405
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000965")]
		public JHNGBHPBBEK rotateSurfaceDirection;

		// Token: 0x04000966 RID: 2406
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000966")]
		public bool randomizeRotation;

		// Token: 0x04000967 RID: 2407
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000967")]
		public float minXRotation;

		// Token: 0x04000968 RID: 2408
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000968")]
		public float maxXRotation;

		// Token: 0x04000969 RID: 2409
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000969")]
		public float minYRotation;

		// Token: 0x0400096A RID: 2410
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x400096A")]
		public float maxYRotation;

		// Token: 0x0400096B RID: 2411
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400096B")]
		public float minZRotation;

		// Token: 0x0400096C RID: 2412
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x400096C")]
		public float maxZRotation;

		// Token: 0x0400096D RID: 2413
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400096D")]
		public IJOCNEFLFGM scaleType;

		// Token: 0x0400096E RID: 2414
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x400096E")]
		public OIJIFHEFIGG scaleApplicationType;

		// Token: 0x0400096F RID: 2415
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400096F")]
		public float minScale;

		// Token: 0x04000970 RID: 2416
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000970")]
		public float maxScale;

		// Token: 0x04000971 RID: 2417
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000971")]
		public float minXScale;

		// Token: 0x04000972 RID: 2418
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000972")]
		public float maxXScale;

		// Token: 0x04000973 RID: 2419
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000973")]
		public float minYScale;

		// Token: 0x04000974 RID: 2420
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x4000974")]
		public float maxYScale;

		// Token: 0x04000975 RID: 2421
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x4000975")]
		public float minZScale;

		// Token: 0x04000976 RID: 2422
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x4000976")]
		public float maxZScale;

		// Token: 0x04000977 RID: 2423
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000977")]
		public List<GameObject> parentList;

		// Token: 0x04000978 RID: 2424
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x4000978")]
		public float eraseBrushSize;

		// Token: 0x04000979 RID: 2425
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x4000979")]
		public float minEraseBrushSize;

		// Token: 0x0400097A RID: 2426
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x400097A")]
		public float maxEraseBrushSize;

		// Token: 0x0400097B RID: 2427
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x400097B")]
		public NHPBPCIHFBB eraseType;

		// Token: 0x0400097C RID: 2428
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x400097C")]
		public bool checkLayerForErase;

		// Token: 0x0400097D RID: 2429
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400097D")]
		public bool checkTagForErase;

		// Token: 0x0400097E RID: 2430
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400097E")]
		public bool checkSlopeForErase;

		// Token: 0x0400097F RID: 2431
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400097F")]
		public bool mustBeSelectedInBrush;

		// Token: 0x04000980 RID: 2432
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000980")]
		public int requiredTagMaskForErase;

		// Token: 0x04000981 RID: 2433
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x4000981")]
		public int requiredLayerMaskForErase;

		// Token: 0x04000982 RID: 2434
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x4000982")]
		public float minRequiredSlopeForErase;

		// Token: 0x04000983 RID: 2435
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x4000983")]
		public float maxRequiredSlopeForErase;

		// Token: 0x04000984 RID: 2436
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x4000984")]
		public GFLMEAABAAF eraseDetection;

		// Token: 0x04000985 RID: 2437
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x4000985")]
		public KeyCode paintBrushHotKey;

		// Token: 0x04000986 RID: 2438
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x4000986")]
		public bool paintBrushHoldKey;

		// Token: 0x04000987 RID: 2439
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x4000987")]
		public KeyCode removeBrushHotKey;

		// Token: 0x04000988 RID: 2440
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4000988")]
		public bool removeBrushHoldKey;

		// Token: 0x04000989 RID: 2441
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x4000989")]
		public KeyCode disableBrushHotKey;

		// Token: 0x0400098A RID: 2442
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x400098A")]
		public bool disableBrushHoldKey;
	}
}
