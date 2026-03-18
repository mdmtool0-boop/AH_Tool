Namespace AH_Tools.Mediatek.library
	Public Class Storage
		Public Const MTK_DA_HW_STORAGE_NOR As Integer = 0
		Public Const MTK_DA_HW_STORAGE_NAND As Integer = 1
		Public Const MTK_DA_HW_STORAGE_EMMC As Integer = 2
		Public Const MTK_DA_HW_STORAGE_SDMMC As Integer = 3
		Public Const MTK_DA_HW_STORAGE_UFS As Integer = 4
	End Class

	Public Class DaStorage
		Public Const MTK_DA_STORAGE_EMMC As Integer = &H1
		Public Const MTK_DA_STORAGE_SDMMC As Integer = &H2
		Public Const MTK_DA_STORAGE_UFS As Integer = &H30
		Public Const MTK_DA_STORAGE_NAND As Integer = &H10
		Public Const MTK_DA_STORAGE_NAND_SLC As Integer = &H11
		Public Const MTK_DA_STORAGE_NAND_MLC As Integer = &H12
		Public Const MTK_DA_STORAGE_NAND_TLC As Integer = &H13
		Public Const MTK_DA_STORAGE_NAND_AMLC As Integer = &H14
		Public Const MTK_DA_STORAGE_NAND_SPI As Integer = &H15
		Public Const MTK_DA_STORAGE_NOR As Integer = &H20
		Public Const MTK_DA_STORAGE_NOR_SERIAL As Integer = &H21
		Public Const MTK_DA_STORAGE_NOR_PARALLEL As Integer = &H22
	End Class

	Public Class EmmcPartitionType
		Public Const MTK_DA_EMMC_PART_BOOT1 As Integer = 1
		Public Const MTK_DA_EMMC_PART_BOOT2 As Integer = 2
		Public Const MTK_DA_EMMC_PART_RPMB As Integer = 3
		Public Const MTK_DA_EMMC_PART_GP1 As Integer = 4
		Public Const MTK_DA_EMMC_PART_GP2 As Integer = 5
		Public Const MTK_DA_EMMC_PART_GP3 As Integer = 6
		Public Const MTK_DA_EMMC_PART_GP4 As Integer = 7
		Public Const MTK_DA_EMMC_PART_USER As Integer = 8
		Public Const MTK_DA_EMMC_PART_END As Integer = 9
		Public Const MTK_DA_EMMC_BOOT1_BOOT2 As Integer = 10
	End Class

	Public Class UFSPartitionType
		Public Const UFS_LU0 As Integer = 0
		Public Const UFS_LU1 As Integer = 1
		Public Const UFS_LU2 As Integer = 2
		Public Const UFS_LU3 As Integer = 3
		Public Const UFS_LU4 As Integer = 4
		Public Const UFS_LU5 As Integer = 5
		Public Const UFS_LU6 As Integer = 6
		Public Const UFS_LU7 As Integer = 7
		Public Const UFS_LU8 As Integer = 8
	End Class
End Namespace
