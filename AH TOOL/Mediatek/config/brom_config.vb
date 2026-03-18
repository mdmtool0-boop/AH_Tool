Namespace AH_Tools.Mediatek.config
	Public Class DAmodes
		Public Const LEGACY As Integer = 3
		Public Const XFLASH As Integer = 5
		Public Const XML As Integer = 6
	End Class
	Public Class brom_config
		Public chipconfig As chipconfig
	End Class
	Public Class chipconfig
		Public var1 As Object
		Public watchdog As Object
		Public uart As Object
		Public brom_payload_addr As Object
		Public da_payload_addr As Object
		Public pl_payload_addr As Object
		Public cqdma_base As Object
		Public sej_base As Object
		Public dxcc_base As Object
		Public gcpu_base As Object
		Public ap_dma_mem As Object
		Public name As String
		Public description As String
		Public dacode As Object
		Public meid_addr As Object
		Public send_ptr As List(Of UInteger())
		Public socid_addr As Object
		Public blacklist As Object
		Public blacklist_count As Object
		Public ctrl_buffer As Object
		Public cmd_handler As Object
		Public brom_register_access As List(Of UInteger())
		Public damode As Object
		Public loader As Object
		Public prov_addr As Object
		Public efuse_addr? As Integer
		Public hwver As Integer
		Public hw_code As Integer
		Public hwsubcode As Object = Nothing
		Public swver As Integer
		Public has64bit? As Boolean = False

		Public Sub New(Optional ByVal var1 As Object = Nothing, Optional ByVal watchdog As Object = Nothing, Optional ByVal uart As Object = Nothing, Optional ByVal brom_payload_addr As Object = Nothing, Optional ByVal da_payload_addr As Object = Nothing, Optional ByVal pl_payload_addr As Object = Nothing, Optional ByVal cqdma_base As Object = Nothing, Optional ByVal sej_base As Object = Nothing, Optional ByVal dxcc_base As Object = Nothing, Optional ByVal gcpu_base As Object = Nothing, Optional ByVal ap_dma_mem As Object = Nothing, Optional ByVal name As String = "", Optional ByVal description As String = "", Optional ByVal dacode As Object = Nothing, Optional ByVal meid_addr As Object = Nothing, Optional ByVal socid_addr As Object = Nothing, Optional ByVal blacklist As Object = Nothing, Optional ByVal blacklist_count As Object = Nothing, Optional ByVal send_ptr As List(Of UInteger()) = Nothing, Optional ByVal ctrl_buffer As Object = Nothing, Optional ByVal cmd_handler As Object = Nothing, Optional ByVal brom_register_access As List(Of UInteger()) = Nothing, Optional ByVal damode As Object = Nothing, Optional ByVal loader As Object = Nothing, Optional ByVal prov_addr As Object = Nothing, Optional ByVal misc_lock As Object = Nothing, Optional ByVal efuse_addr? As Integer = Nothing, Optional ByVal has64bit? As Boolean = False)
			Me.var1 = var1
			Me.watchdog = watchdog
			Me.uart = uart
			Me.brom_payload_addr = brom_payload_addr
			Me.da_payload_addr = da_payload_addr
			Me.pl_payload_addr = pl_payload_addr
			Me.cqdma_base = cqdma_base
			Me.ap_dma_mem = ap_dma_mem
			Me.sej_base = sej_base
			Me.dxcc_base = dxcc_base
			Me.name = name
			Me.description = description
			Me.dacode = dacode
			Me.blacklist_count = blacklist_count
			Me.send_ptr = send_ptr
			Me.ctrl_buffer = ctrl_buffer
			Me.cmd_handler = cmd_handler
			Me.brom_register_access = brom_register_access
			Me.meid_addr = meid_addr
			Me.blacklist = blacklist
			Me.socid_addr = socid_addr
			Me.prov_addr = prov_addr
			Me.gcpu_base = gcpu_base
			Me.dacode = dacode
			Me.efuse_addr = efuse_addr
			Me.loader = loader
			Me.damode = damode
			Me.hwver = 0
			Me.hw_code = 0
			Me.swver = 0
			Me.has64bit = has64bit
		End Sub

		Public Shared hwconfig As New Dictionary(Of Integer, chipconfig) _
			From {
				{&H571, New chipconfig(watchdog:=&H10007000, damode:=DAmodes.LEGACY, dacode:=&H571, name:="MT0571")},
				{&H598, New chipconfig(watchdog:=&H10211000, uart:=&H11020000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, gcpu_base:=&H10224000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, damode:=DAmodes.LEGACY, dacode:=&H598, name:="ELBRUS/MT0598")},
				{&H992, New chipconfig(watchdog:=&H10007000, efuse_addr:=&H11EC0000, damode:=DAmodes.XFLASH, dacode:=&H992, name:="MT6880/MT6890")},
				{&H2601, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11005000, brom_payload_addr:=&H100A00, da_payload_addr:=&H2008000, pl_payload_addr:=&H81E00000UI, sej_base:=&H1000A000, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H11141F0C, &H0), (&H11144BC4, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H11141F4C, &HBA68}
					},
					ctrl_buffer:=&H11142BE0, cmd_handler:=&H40C5AF, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H40BD48, &H40BEFC}
					},
					meid_addr:=&H11142C34, dacode:=&H2601, damode:=DAmodes.LEGACY, name:="MT2601", loader:="mt2601_payload")
					},
				{&H3967, New chipconfig(brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40020000, dacode:=&H3967, damode:=DAmodes.LEGACY, name:="MT3967")},
				{&H6255, New chipconfig(sej_base:=&H80140000UI, damode:=DAmodes.LEGACY, name:="MT6255")},
				{&H6261, New chipconfig(var1:=&H28, watchdog:=&HA0030000UI, uart:=&HA0080000UI, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, sej_base:=&HA0110000UI, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&HE003FC83UI, 0)},
					send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H700044B0, &H700058EC}
					},
					ctrl_buffer:=&H700041A8, cmd_handler:=&H700061F6, damode:=DAmodes.LEGACY, dacode:=&H6261, name:="MT6261", loader:="mt6261_payload")
					},
				{&H6280, New chipconfig(sej_base:=&H80080000UI, damode:=DAmodes.LEGACY, name:="MT6280")},
				{&H6516, New chipconfig(watchdog:=&H10003000, uart:=&H10023000, da_payload_addr:=&H201000, sej_base:=&H1002D000, damode:=DAmodes.LEGACY, dacode:=&H6516, name:="MT6516")},
				{&H633, New chipconfig(watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H1020D000, sej_base:=&H1000A000, cqdma_base:=&H1020AC00, ap_dma_mem:=&H11000000 + &H1A0, efuse_addr:=&H10009000, damode:=DAmodes.XFLASH, dacode:=&H6570, name:="MT6570/MT8321")},
				{&H6571, New chipconfig(watchdog:=&H10007400, da_payload_addr:=&H2009000, pl_payload_addr:=&H80001000UI, misc_lock:=&H1000141C, damode:=DAmodes.LEGACY, dacode:=&H6571, name:="MT6571")},
				{&H6572, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11005000, brom_payload_addr:=&H10036A0, da_payload_addr:=&H2008000, pl_payload_addr:=&H81E00000UI, ap_dma_mem:=&H11000000 + &H19C, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H11141F0C, 0), (&H11144BC4, 0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H11141F4C, &H40BA68}
					},
					ctrl_buffer:=&H11142BE0, cmd_handler:=&H40C5AF, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H40BD48, &H40BEFC}
					},
					meid_addr:=&H11142C34, misc_lock:=&H1000141C, efuse_addr:=&H10009000, damode:=DAmodes.LEGACY, dacode:=&H6572, name:="MT6572", loader:="mt6572_payload")
					},
				{&H6573, New chipconfig(watchdog:=&H70025000, da_payload_addr:=&H90006000UI, pl_payload_addr:=&HF1020000UI, sej_base:=&H7002A000, damode:=DAmodes.LEGACY, dacode:=&H6573, name:="MT6573/MT6260")},
				{&H6575, New chipconfig(watchdog:=&HC0000000UI, uart:=&HC1009000UI, da_payload_addr:=&HC2001000UI, pl_payload_addr:=&HC2058000UI, sej_base:=&HC101A000UI, ap_dma_mem:=&HC100119CUI, damode:=DAmodes.LEGACY, dacode:=&H6575, name:="MT6575/MT6577/MT8317")},
				{&H6577, New chipconfig(watchdog:=&HC0000000UI, uart:=&HC1009000UI, da_payload_addr:=&HC2001000UI, pl_payload_addr:=&HC2058000UI, sej_base:=&HC101A000UI, ap_dma_mem:=&HC100119CUI, damode:=DAmodes.LEGACY, dacode:=&H6577, name:="MT6577")},
				{&H6580, New chipconfig(var1:=&HAC, watchdog:=&H10007000, uart:=&H11005000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H80001000UI, sej_base:=&H1000A000, cqdma_base:=&H1020AC00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102764, &H0), (&H1071D4, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A4, &HB60C}
					},
					ctrl_buffer:=&H103060, cmd_handler:=&HC113, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HB8E0, &HBA94}
					},
					efuse_addr:=&H10206000, misc_lock:=&H10001838, meid_addr:=&H1030B4, damode:=DAmodes.LEGACY, dacode:=&H6580, name:="MT6580", loader:="mt6580_payload")
					},
				{&H6582, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H1101B000, sej_base:=&H1000A000, ap_dma_mem:=&H11000000 + &H320, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102788, &H0), (&H105BE4, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027C8, &HA5FC}
					},
					ctrl_buffer:=&H103078, cmd_handler:=&HB2E7, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HA8D0, &HAA84}
					},
					efuse_addr:=&H10206000, meid_addr:=&H1030CC, misc_lock:=&H10002050, damode:=DAmodes.LEGACY, dacode:=&H6582, name:="MT6582/MT6574/MT8382", loader:="mt6582_payload")
					},
				{&H6583, New chipconfig(watchdog:=&H10000000, uart:=&H11006000, brom_payload_addr:=&H100A00, da_payload_addr:=&H12001000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H320, misc_lock:=&H10002050, damode:=DAmodes.LEGACY, dacode:=&H6589, name:="MT6583/6589")},
				{&H6592, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H111000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H320, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102764, 0), (&H105BF0, 0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A4, &HA564}
					},
					ctrl_buffer:=&H103054, cmd_handler:=&HB09F, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HA838, &HA9EC}
					},
					meid_addr:=&H1030A8, misc_lock:=&H10002050, efuse_addr:=&H10206000, dacode:=&H6592, damode:=DAmodes.LEGACY, name:="MT6592/MT8392", loader:="mt6592_payload")
					},
				{&H6595, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H111000, sej_base:=&H1000A000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102768, 0), (&H106C88, 0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A8, &HB218}
					},
					ctrl_buffer:=&H103050, cmd_handler:=&HBD53, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HB4EC, &HB6A0}
					},
					meid_addr:=&H1030A4, efuse_addr:=&H10206000, dacode:=&H6595, damode:=DAmodes.LEGACY, name:="MT6595", loader:="mt6595_payload")
					},
				{&H321, New chipconfig(var1:=&H28, watchdog:=&H10212000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10216000, sej_base:=&H10008000, cqdma_base:=&H10217C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102760, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A0, &H95F8}
					},
					ctrl_buffer:=&H10305C, cmd_handler:=&HA17F, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H98CC, &H9A94}
					},
					meid_addr:=&H1030B0, misc_lock:=&H10001838, efuse_addr:=&H11C50000, damode:=DAmodes.LEGACY, dacode:=&H6735, name:="MT6735/T,MT8735A", loader:="mt6735_payload")
					},
				{&H335, New chipconfig(var1:=&H28, watchdog:=&H10212000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10216000, sej_base:=&H10008000, cqdma_base:=&H10217C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102760, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A0, &H9608}
					},
					ctrl_buffer:=&H10305C, cmd_handler:=&HA18F, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H98DC, &H9AA4}
					},
					meid_addr:=&H1030B0, efuse_addr:=&H10206000, damode:=DAmodes.LEGACY, dacode:=&H6735, name:="MT6737M/MT6735G", loader:="mt6737_payload")
					},
				{&H699, New chipconfig(var1:=&HB4, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10282C, &H0), (&H1076AC, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102870, &HDF1C}
					},
					ctrl_buffer:=&H102A28, cmd_handler:=&HEC49, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HE330, &HE3E8}
					},
					meid_addr:=&H102AF8, socid_addr:=&H102B08, prov_addr:=&H10720C, misc_lock:=&H1001A100, efuse_addr:=&H11C00000, damode:=DAmodes.XFLASH, dacode:=&H6739, name:="MT6739/MT6731/MT8765", loader:="mt6739_payload")
					},
				{&H601, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, efuse_addr:=&H10206000, misc_lock:=&H10001838, damode:=DAmodes.XFLASH, dacode:=&H6755, name:="MT6750")},
				{&H6752, New chipconfig(var1:=&H28, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40001000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102764, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A4, &H990C}
					},
					ctrl_buffer:=&H103060, cmd_handler:=&HA493, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H9BE0, &H9DA8}
					},
					efuse_addr:=&H10206000, meid_addr:=&H1030B4, damode:=DAmodes.LEGACY, dacode:=&H6752, name:="MT6752", loader:="mt6752_payload")
					},
				{&H337, New chipconfig(var1:=&H28, watchdog:=&H10212000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10216000, sej_base:=&H10008000, cqdma_base:=&H10217C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102760, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A0, &H9668}
					},
					ctrl_buffer:=&H10305C, cmd_handler:=&HA1EF, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H993C, &H9B04}
					},
					meid_addr:=&H1030B0, damode:=DAmodes.LEGACY, dacode:=&H6735, misc_lock:=&H10001838, name:="MT6753", loader:="mt6753_payload")
					},
				{&H326, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10276C, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027B0, &H9A6C}
					},
					ctrl_buffer:=&H103058, cmd_handler:=&HA5FF, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H9D4C, &H9F14}
					},
					meid_addr:=&H1030AC, misc_lock:=&H10001838, efuse_addr:=&H10206000, damode:=DAmodes.XFLASH, dacode:=&H6755, name:="MT6755", description:="Mediatek Helio P10/P15/P18", loader:="mt6755_payload")
					},
				{&H551, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102774, &H0), (&H105704, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027B8, &H9C2C}
					},
					ctrl_buffer:=&H103060, cmd_handler:=&HA8FB, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HA030, &HA0E8}
					},
					meid_addr:=&H1030B4, misc_lock:=&H10001838, efuse_addr:=&H10206000, damode:=DAmodes.XFLASH, dacode:=&H6757, name:="MT6757", description:="Mediatek Helio P20", loader:="mt6757_payload")
					},
				{&H688, New chipconfig(var1:=&HA, watchdog:=&H10211000, uart:=&H11020000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H10080000, dxcc_base:=&H11240000, cqdma_base:=&H10200000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102830, 0), (&H106A60, 0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102874, &HD860}
					},
					ctrl_buffer:=&H102B28, cmd_handler:=&HE58D, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HDC74, &HDD2C}
					},
					meid_addr:=&H102BF8, socid_addr:=&H102C08, efuse_addr:=&H10450000, damode:=DAmodes.XFLASH, dacode:=&H6758, name:="MT6758", description:="Mediatek Helio P30", loader:="mt6758_payload")
					},
				{&H507, New chipconfig(watchdog:=&H10210000, uart:=&H11020000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, gcpu_base:=&H10210000, ap_dma_mem:=&H1030000 + &H1A0, damode:=DAmodes.LEGACY, dacode:=&H6758, name:="MT6759", description:="Helio P30")},
				{&H717, New chipconfig(var1:=&H25, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102828, &H0), (&H105994, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H10286C, &HBC8C}
					},
					ctrl_buffer:=&H102A28, cmd_handler:=&HC9B9, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HC0A0, &HC158}
					},
					meid_addr:=&H102AF8, socid_addr:=&H102B08, prov_addr:=&H1054F4, misc_lock:=&H1001A100, efuse_addr:=&H11C50000, damode:=DAmodes.XFLASH, dacode:=&H6761, name:="MT6761", description:="Mediatek Helio A22", loader:="mt6761_payload")
					},
				{&H690, New chipconfig(var1:=&H7F, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102834, &H0), (&H106CA4, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102878, &HD66C}
					},
					ctrl_buffer:=&H102A90, cmd_handler:=&HE383, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HDA80, &HDB38}
					},
					meid_addr:=&H102B78, socid_addr:=&H102B88, prov_addr:=&H106804, misc_lock:=&H1001A100, efuse_addr:=&H11F10000, damode:=DAmodes.XFLASH, dacode:=&H6763, name:="MT6763", description:="Mediatek Helio P23", loader:="mt6763_payload")
					},
				{&H766, New chipconfig(var1:=&H25, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102828, &H0), (&H105994, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H10286C, &HBDC0}
					},
					ctrl_buffer:=&H102A28, cmd_handler:=&HCAED, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HC1D4, &HC28C}
					},
					meid_addr:=&H102AF8, socid_addr:=&H102B08, prov_addr:=&H1054F4, misc_lock:=&H1001A100, efuse_addr:=&H11C50000, damode:=DAmodes.XFLASH, dacode:=&H6765, name:="MT6765", description:="Mediatek Helio G35", loader:="mt6765_payload")
					},
				{&H707, New chipconfig(var1:=&H25, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10282C, &H0), (&H105994, 0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H10286C, &HC190}
					},
					ctrl_buffer:=&H102A28, cmd_handler:=&HCF15, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HC598, &HC650}
					},
					meid_addr:=&H102AF8, socid_addr:=&H102B08, prov_addr:=&H1054F4, misc_lock:=&H1001A100, efuse_addr:=&H11CE0000, damode:=DAmodes.XFLASH, dacode:=&H6768, name:="MT6768", description:="Mediatek Helio G85", loader:="mt6768_payload")
					},
				{&H788, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H158, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102834, &H0), (&H106A60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102878, &HDEBC}
					},
					ctrl_buffer:=&H102A80, cmd_handler:=&HEBE9, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HE2D0, &HE388}
					},
					meid_addr:=&H102B38, socid_addr:=&H102B48, prov_addr:=&H1065C0, misc_lock:=&H1001A100, efuse_addr:=&H11F10000, damode:=DAmodes.XFLASH, dacode:=&H6771, name:="MT6771", description:="Mediatek Helio P60", loader:="mt6771_payload")
					},
				{&H725, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H158, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102838, &H0), (&H106A60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102878, &HE04C}
					},
					ctrl_buffer:=&H102A80, cmd_handler:=&HED6D, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HE454, &HE50C}
					},
					meid_addr:=&H102B38, socid_addr:=&H102B48, prov_addr:=&H1065C0, misc_lock:=&H1001A100, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6779, name:="MT6779", description:="Mediatek Helio P90 k79v1", loader:="mt6779_payload")
					},
				{&H1066, New chipconfig(var1:=&H73, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10284C, &H106B54)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102890, &HE5D8}
					},
					ctrl_buffer:=&H102AB4, cmd_handler:=&HF3C1, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HE9DC, &HEA94}
					},
					meid_addr:=&H102B98, socid_addr:=&H102BA8, efuse_addr:=&H11CB0000, damode:=DAmodes.XFLASH, dacode:=&H6781, name:="MT6781", description:="Mediatek Helio G96", loader:="mt6781_payload")
					},
				{&H813, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000000 + &H158, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102838, &H0), (&H106A60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102878, &HE2A4}
					},
					ctrl_buffer:=&H102A80, cmd_handler:=&HF029, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HE6AC, &HE764}
					},
					meid_addr:=&H102B38, socid_addr:=&H102B48, prov_addr:=&H1065C0, misc_lock:=&H1001A100, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6785, name:="MT6785", description:="Mediatek Helio G90", loader:="mt6785_payload")
					},
				{&H6795, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H110000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102764, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027A4, &H978C}
					},
					ctrl_buffer:=&H10304C, cmd_handler:=&HA313, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H9A60, &H9C28}
					},
					meid_addr:=&H1030A0, efuse_addr:=&H10206000, damode:=DAmodes.LEGACY, dacode:=&H6795, name:="MT6795", description:="Mediatek Helio X10", loader:="mt6795_payload")
					},
				{&H279, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10276C, &H0), (&H105704, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1027B0, &H9EAC}
					},
					ctrl_buffer:=&H103058, cmd_handler:=&HAA3F, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HA18C, &HA354}
					},
					meid_addr:=&H1030AC, misc_lock:=&H10002050, efuse_addr:=&H10206000, damode:=DAmodes.XFLASH, dacode:=&H6797, name:="MT6797", description:="Mediatek Helio X25", loader:="mt6797_payload")
					},
				{&H562, New chipconfig(var1:=&HA, watchdog:=&H10211000, uart:=&H11020000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, cqdma_base:=&H11B30000, ap_dma_mem:=&H11000000 + &H1A0, dxcc_base:=&H11B20000, sej_base:=&H1000A000, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102870, &H0), (&H107070, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1028B4, &HF5AC}
					},
					ctrl_buffer:=&H1032F0, cmd_handler:=&H102C3, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HF9C0, &HFA78}
					},
					meid_addr:=&H1033B8, socid_addr:=&H1033C8, efuse_addr:=&H11F10000, damode:=DAmodes.XFLASH, dacode:=&H6799, name:="MT6799", description:="Mediatek Helio X35", loader:="mt6799_payload")
					},
				{&H989, New chipconfig(var1:=&H73, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H10217A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102844, &H0), (&H106B54, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102884, &HDFE0}
					},
					ctrl_buffer:=&H102AA4, cmd_handler:=&HEDAD, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HE3E8, &HE4A0}
					},
					meid_addr:=&H102B98, socid_addr:=&H102BA8, prov_addr:=&H1066B4, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6833, name:="MT6833", description:="Mediatek Dimensity 700 5G k6833", loader:="mt6833_payload")
					},
				{&H996, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, sej_base:=&H1000A000, ap_dma_mem:=&H10217A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10284C, &H0), (&H106B60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H10288C, &HEA64}
					},
					ctrl_buffer:=&H102AA0, cmd_handler:=&HF831, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HEE6C, &HEF24}
					},
					meid_addr:=&H102B78, socid_addr:=&H102B88, prov_addr:=&H1066C0, misc_lock:=&H1001A100, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6853, name:="MT6853", description:="Mediatek Dimensity 720 5G", loader:="mt6853_payload")
					},
				{&H886, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H10217A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10284C, &H0), (&H106B60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H10288C, &HEA78}
					},
					ctrl_buffer:=&H102AA0, cmd_handler:=&HF7FD, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HEE80, &HEF38}
					},
					meid_addr:=&H102B78, socid_addr:=&H102B88, prov_addr:=&H1066C0, misc_lock:=&H1001A100, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6873, name:="MT6873", description:="Mediatek Dimensity 800/820 5G", loader:="mt6873_payload")
					},
				{&H959, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, sej_base:=&H1000A000, dxcc_base:=&H10210000, cqdma_base:=&H10212000, ap_dma_mem:=&H10217A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102848, &H0), (&H106B60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102888, &HE8D0}
					},
					ctrl_buffer:=&H102A9C, cmd_handler:=&HF69D, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HECD8, &HED90}
					},
					meid_addr:=&H102B98, socid_addr:=&H102BA8, prov_addr:=&H1066C0, efuse_addr:=&H11F10000, damode:=DAmodes.XFLASH, dacode:=&H6877, name:="MT6877", description:="Mediatek Dimensity 900/1080", loader:="mt6877_payload")
					},
				{&H816, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102848, &H0), (&H106B60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102888, &HE6FC}
					},
					ctrl_buffer:=&H102A9C, cmd_handler:=&HF481, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HEB04, &HEBBC}
					},
					meid_addr:=&H102B78, socid_addr:=&H102B88, prov_addr:=&H1066C0, misc_lock:=&H1001A100, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6885, name:="MT6885", description:="Mediatek Dimensity 1000L/1000", loader:="mt6885_payload")
					},
				{&H950, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11000A80 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102848, &H0), (&H106B60, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H102888, &HE79C}
					},
					ctrl_buffer:=&H102A9C, cmd_handler:=&HF569, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HEBA4, &HEC5C}
					},
					meid_addr:=&H102B98, socid_addr:=&H102BA8, prov_addr:=&H1066C0, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H6893, name:="MT6893", description:="Mediatek Dimensity 1200", loader:="mt6893_payload")
					},
				{&H907, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11001000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11300800 + &H1A0, meid_addr:=&H1008EC, socid_addr:=&H100934, efuse_addr:=&H11EE0000, damode:=DAmodes.XML, dacode:=&H907, name:="MT6983", has64bit:=True, description:="Mediatek Dimensity 9000/9000+")},
				{&H1129, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11001000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11300800 + &H1A0, meid_addr:=&H1008EC, socid_addr:=&H100934, damode:=DAmodes.XML, dacode:=&H1129, name:="MT6855", description:="Mediatek Dimensity 8100")},
				{&H1172, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11001000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H10050000, dxcc_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212000, ap_dma_mem:=&H11300800 + &H1A0, meid_addr:=&H1008EC, socid_addr:=&H100934, efuse_addr:=&H11F10000, damode:=DAmodes.XML, dacode:=&H1172, name:="MT6895", description:="Mediatek Dimensity 8200")},
				{&H1203, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H1000D000, dxcc_base:=&H10403000, sej_base:=&H1040E000, socid_addr:=&H20E7090, damode:=DAmodes.XML, dacode:=&H1203, name:="MT6897", description:="Mediatek Dimensity 8300 Ultra")},
				{&H1357, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H1000D000, dxcc_base:=&H10403000, sej_base:=&H1040E000, socid_addr:=&H20E7090, damode:=DAmodes.XML, dacode:=&H1357, name:="MT6991", description:="Mediatek Dimensity 9400 ")},
				{&H6899, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, gcpu_base:=&H1000D000, dxcc_base:=&H10403000, sej_base:=&H1040E000, socid_addr:=&H20E7090, damode:=DAmodes.XML, dacode:=&H6899, name:="MT6899", description:="Mediatek Dimensity 8400 Ultra")},
				{&H1208, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, dxcc_base:=&H10210000, sej_base:=&H1000A000, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102D5C, &H0)},
					ctrl_buffer:=&H103024, cmd_handler:=&H101E8, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HF99A, &HFA0C}
					},
					meid_addr:=&H1008EC, socid_addr:=&H100934, efuse_addr:=&H11C10000, damode:=DAmodes.XML, dacode:=&H1208, name:="MT6789", description:="MTK Helio G99")
					},
				{&H1209, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, damode:=DAmodes.XML, dacode:=&H1209, name:="MT6835", description:="Dimensity 6100+")},
				{&H1229, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H2001000, pl_payload_addr:=&H40200000, gcpu_base:=&H1000D000, dxcc_base:=&H1C807000, sej_base:=&H1C009000, efuse_addr:=&H11E30000, damode:=DAmodes.XML, dacode:=&H1229, has64bit:=True, name:="MT6886", description:="Mediatek Dimensity 7200 Ultra")},
				{&H1236, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H1C011000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, dxcc_base:=&H1C807000, sej_base:=&H1C009000, meid_addr:=&H1008EC, socid_addr:=&H100934, efuse_addr:=&H11E80000, damode:=DAmodes.XML, dacode:=&H1236, has64bit:=True, name:="MT6989", description:="Mediatek Dimensity 9300+")},
				{&H1296, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H1C011000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, dxcc_base:=&H1C807000, sej_base:=&H1C009000, meid_addr:=&H1008EC, socid_addr:=&H100934, efuse_addr:=&H11E80000, damode:=DAmodes.XML, dacode:=&H1296, has64bit:=True, name:="MT6985", description:="Mediatek Dimensity 9200/9200+")},
				{&H1375, New chipconfig(var1:=&HA, watchdog:=&H1C007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H2001000, pl_payload_addr:=&H40200000, gcpu_base:=&H1000D000, dxcc_base:=&H1C807000, sej_base:=&H1C009000, efuse_addr:=&H11E30000, damode:=DAmodes.XML, dacode:=&H1375, has64bit:=True, name:="MT6878", description:="Mediatek Dimensity 7300 Ultra")},
				{&H8127, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H11010000, sej_base:=&H1000A000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102870, &H0), (&H106C7C, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1028B0, &HB2B8}
					},
					ctrl_buffer:=&H103178, cmd_handler:=&HBDF3, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HB58C, &HB740}
					},
					meid_addr:=&H1031CC, misc_lock:=&H10002050, damode:=DAmodes.LEGACY, dacode:=&H8127, name:="MT8127", loader:="mt8127_payload")
					},
				{&H8135, New chipconfig(watchdog:=&H10000000, uart:=&H11002000, da_payload_addr:=&H12001000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H11018000, damode:=DAmodes.LEGACY, dacode:=&H8135, name:="MT8135")},
				{&H8163, New chipconfig(var1:=&HB1, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40001000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102868, &H0), (&H1072DC, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1028A8, &HC12C}
					},
					ctrl_buffer:=&H10316C, cmd_handler:=&HCCB3, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HC400, &HC5C8}
					},
					meid_addr:=&H1031C0, misc_lock:=&H10002050, efuse_addr:=&H10206000, damode:=DAmodes.LEGACY, dacode:=&H8163, name:="MT8163", loader:="mt8163_payload")
					},
				{&H8167, New chipconfig(var1:=&HCC, watchdog:=&H10007000, uart:=&H11005000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40001000, gcpu_base:=&H1020D000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102968, &H0), (&H107954, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1029AC, &HD2E4}
					},
					ctrl_buffer:=&H10339C, cmd_handler:=&HDFF7, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HD6F2, &HD7AC}
					},
					meid_addr:=&H103478, socid_addr:=&H103488, efuse_addr:=&H10009000, damode:=DAmodes.XFLASH, dacode:=&H8167, name:="MT8167/MT8516/MT8362", loader:="mt8167_payload")
					},
				{&H8168, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40001000, gcpu_base:=&H10241000, sej_base:=&H1000A000, ap_dma_mem:=&H11000280 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H10303C, &H0), (&H10A540, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H103080, &H13834}
					},
					ctrl_buffer:=&H10637C, cmd_handler:=&H1436F, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&H13C18, &H13D78}
					},
					meid_addr:=&H106438, socid_addr:=&H106448, efuse_addr:=&H10009000, damode:=DAmodes.XFLASH, dacode:=&H8168, name:="MT8168/MT6357", loader:="mt8168_payload")
					},
				{&H8172, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H120A00, da_payload_addr:=&HC0000, pl_payload_addr:=&H40001000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H122774, &H0), (&H125904, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1227B4, &HA0E4}
					},
					ctrl_buffer:=&H12305C, cmd_handler:=&HAC6B, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HA3B8, &HA580}
					},
					meid_addr:=&H1230B0, misc_lock:=&H1202050, damode:=DAmodes.LEGACY, dacode:=&H8173, name:="MT8173", loader:="mt8173_payload")
					},
				{&H8176, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H120A00, da_payload_addr:=&HC0000, pl_payload_addr:=&H40200000, gcpu_base:=&H10210000, sej_base:=&H1000A000, cqdma_base:=&H10212C00, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H122774, &H0), (&H125904, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1227B4, &HA0E4}
					},
					ctrl_buffer:=&H12305C, cmd_handler:=&HAC6B, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HA3B8, &HA580}
					},
					meid_addr:=&H1230B0, misc_lock:=&H1202050, efuse_addr:=&H10206000, dacode:=&H8173, damode:=DAmodes.LEGACY, name:="MT8176", loader:="mt8176_payload")
					},
				{&H930, New chipconfig(watchdog:=&H10007000, uart:=&H11001200, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40200000, efuse_addr:=&H11C10000, misc_lock:=&H1001A100, dacode:=&H8195, damode:=DAmodes.XFLASH, name:="MT8195 Chromebook")},
				{&H8512, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H111000, pl_payload_addr:=&H40200000, gcpu_base:=&H1020F000, sej_base:=&H1000A000, cqdma_base:=&H10214000, ap_dma_mem:=&H11000000 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H1041E4, &H0), (&H10AA84, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H104258, &HCC44}
					},
					ctrl_buffer:=&H104570, cmd_handler:=&HD7AB, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HD034, &HD194}
					},
					meid_addr:=&H104638, socid_addr:=&H104648, efuse_addr:=&H11C50000, dacode:=&H8512, damode:=DAmodes.XFLASH, name:="MT8512", loader:="mt8512_payload")
					},
				{&H8518, New chipconfig(efuse_addr:=&H10009000, dacode:=&H8518, damode:=DAmodes.XFLASH, name:="MT8518 VoiceAssistant")},
				{&H8590, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H80001000UI, gcpu_base:=&H1101B000, sej_base:=&H1000A000, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H102870, &H0), (&H106C7C, &H0)},
					blacklist_count:=&H8, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H1028B0, &HBBE4}
					},
					ctrl_buffer:=&H103184, cmd_handler:=&HC71F, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HBEB8, &HC06C}
					},
					meid_addr:=&H1031D8, dacode:=&H8590, damode:=DAmodes.LEGACY, name:="MT8590/MT7683/MT8521/MT7623", loader:="mt8590_payload")
					},
				{&H8695, New chipconfig(var1:=&HA, watchdog:=&H10007000, uart:=&H11002000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, pl_payload_addr:=&H40001000, sej_base:=&H1000A000, ap_dma_mem:=&H11000280 + &H1A0, blacklist:=New List(Of (UInteger, Integer))() _
					From {(&H103048, &H0), (&H106EC4, &H0)},
					blacklist_count:=&HA, send_ptr:=New List(Of UInteger()) From {
						New UInteger() {&H103088, &HBEEC}
					},
					ctrl_buffer:=&H1031EC, cmd_handler:=&HCAA7, brom_register_access:=New List(Of UInteger()) From {
						New UInteger() {&HC298, &HC3F8}
					},
					meid_addr:=&H1032B8, efuse_addr:=&H10206000, damode:=DAmodes.XFLASH, dacode:=&H8695, name:="MT8695", loader:="mt8695_payload")
					},
				{&H908, New chipconfig(watchdog:=&H10007000, brom_payload_addr:=&H100A00, da_payload_addr:=&H201000, efuse_addr:=&H11C10000, damode:=DAmodes.XFLASH, dacode:=&H8696, name:="MT8696")}
			}
	End Class
End Namespace
