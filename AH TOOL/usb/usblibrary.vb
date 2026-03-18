Imports System.Runtime.InteropServices
Imports System.Text

Public Class usblibrary
    Private Const INVALID_HANDLE_VALUE As Int64 = -1
    Private Const BUFFER_SIZE As Integer = 1024
    Private deviceEventHandle As IntPtr

    ''' <summary>
    ''' Events signalized to the client app.
    ''' Add handlers for these events in your form to be notified of removable device events.
    ''' </summary>
    Public Event USBDeviceAttached As USBDeviceEventHandler
    Public Event USBDeviceRemoved As USBDeviceEventHandler
    Public Event USBDeviceQueryRemove As USBDeviceEventHandler

    ''' <summary>
    ''' WinAPI functions
    ''' </summary>        
    Private Class Win32Wrapper
        'http://msdn.microsoft.com/en-us/library/bb663138.aspx
        ''' <summary>
        ''' Device Interface GUIDs.
        ''' </summary>
        Public Structure GUID_DEVINTERFACE
            Public Const DISK As String = "53f56307-b6bf-11d0-94f2-00a0c91efb8b"
            Public Const HUBCONTROLLER As String = "3abf6f2d-71c4-462a-8a92-1e6861e6af27"
            Public Const MODEM As String = "2C7089AA-2E0E-11D1-B114-00C04FC2AAE4"
            Public Const SERENUM_BUS_ENUMERATOR As String = "4D36E978-E325-11CE-BFC1-08002BE10318"
            Public Const COMPORT As String = "86E0D1E0-8089-11D0-9CE4-08003E301F73"
            Public Const PARALLEL As String = "97F76EF0-F883-11D0-AF1F-0000F800845C"
        End Structure
        Public Const WM_DEVICECHANGE As Integer = &H219

        <Flags>
        Public Enum DEVICE_NOTIFY As UInteger
            DEVICE_NOTIFY_WINDOW_HANDLE = &H0
            DEVICE_NOTIFY_SERVICE_HANDLE = &H1
            DEVICE_NOTIFY_ALL_INTERFACE_CLASSES = &H4
        End Enum

        Public Enum DBTDEVICE As UInteger
            DBT_DEVICEARRIVAL = &H8000 'A device has been inserted and is now available.
            DBT_DEVICEQUERYREMOVE = &H8001 'Permission to remove a device is requested. Any application can deny this request and cancel the removal.
            DBT_DEVICEQUERYREMOVEFAILED = &H8002 'Request to remove a device has been canceled.
            DBT_DEVICEREMOVEPENDING = &H8003 'Device is about to be removed. Cannot be denied.
            DBT_DEVICEREMOVECOMPLETE = &H8004 'Device has been removed.
            DBT_DEVICETYPESPECIFIC = &H8005 'Device-specific event.
            DBT_CUSTOMEVENT = &H8006 'User-defined event
        End Enum

        Public Enum DBTDEVTYP As UInteger
            DBT_DEVTYP_OEM = &H0 'OEM-defined device type
            DBT_DEVTYP_DEVNODE = &H1 'Devnode number
            DBT_DEVTYP_VOLUME = &H2 'Logical volume
            DBT_DEVTYP_PORT = &H3 'Serial, parallel
            DBT_DEVTYP_NET = &H4 'Network resource
            DBT_DEVTYP_DEVICEINTERFACE = &H5 'Device interface class
            DBT_DEVTYP_HANDLE = &H6 'File system handle
        End Enum

        ''' <summary>
        ''' Access rights for registry key objects.
        ''' </summary>
        Public Enum REGKEYSECURITY As UInteger
            ''' <summary>
            ''' Combines the STANDARD_RIGHTS_REQUIRED, KEY_QUERY_VALUE, KEY_SET_VALUE, KEY_CREATE_SUB_KEY, KEY_ENUMERATE_SUB_KEYS, KEY_NOTIFY, and KEY_CREATE_LINK access rights.
            ''' </summary>
            KEY_ALL_ACCESS = &HF003F

            ''' <summary>
            ''' Reserved for system use.
            ''' </summary>
            KEY_CREATE_LINK = &H20

            ''' <summary>
            ''' Required to create a subkey of a registry key.
            ''' </summary>
            KEY_CREATE_SUB_KEY = &H4

            ''' <summary>
            ''' Required to enumerate the subkeys of a registry key.
            ''' </summary>
            KEY_ENUMERATE_SUB_KEYS = &H8

            ''' <summary>
            ''' Equivalent to KEY_READ.
            ''' </summary>
            KEY_EXECUTE = &H20019

            ''' <summary>
            ''' Required to request change notifications for a registry key or for subkeys of a registry key.
            ''' </summary>
            KEY_NOTIFY = &H10

            ''' <summary>
            ''' Required to query the values of a registry key.
            ''' </summary>
            KEY_QUERY_VALUE = &H1

            ''' <summary>
            ''' Combines the STANDARD_RIGHTS_READ, KEY_QUERY_VALUE, KEY_ENUMERATE_SUB_KEYS, and KEY_NOTIFY values.
            ''' </summary>
            KEY_READ = &H20019

            ''' <summary>
            ''' Required to create, delete, or set a registry value.
            ''' </summary>
            KEY_SET_VALUE = &H2

            ''' <summary>
            ''' Indicates that an application on 64-bit Windows should operate on the 32-bit registry view. For more information, see Accessing an Alternate Registry View. This flag must be combined using the OR operator with the other flags in this table that either query or access registry values. Windows 2000:  This flag is not supported.
            ''' </summary>
            KEY_WOW64_32KEY = &H200

            ''' <summary>
            ''' Indicates that an application on 64-bit Windows should operate on the 64-bit registry view. For more information, see Accessing an Alternate Registry View. This flag must be combined using the OR operator with the other flags in this table that either query or access registry values. Windows 2000:  This flag is not supported.
            ''' </summary>
            KEY_WOW64_64KEY = &H100

            ''' <summary>
            ''' Combines the STANDARD_RIGHTS_WRITE, KEY_SET_VALUE, and KEY_CREATE_SUB_KEY access rights.
            ''' </summary>
            KEY_WRITE = &H20006
        End Enum


        ''' <summary>
        ''' Flags controlling what is included in the device information set built by SetupDiGetClassDevs
        ''' </summary>
        <Flags>
        Public Enum DIGCF As Integer
            DIGCF_DEFAULT = &H1 ' only valid with DIGCF_DEVICEINTERFACE
            DIGCF_PRESENT = &H2
            DIGCF_ALLCLASSES = &H4
            DIGCF_PROFILE = &H8
            DIGCF_DEVICEINTERFACE = &H10
        End Enum

        ''' <summary>
        ''' Values specifying the scope of a device property change.
        ''' </summary>
        Public Enum DICS_FLAG As UInteger
            ''' <summary>
            ''' Make change in all hardware profiles
            ''' </summary>
            DICS_FLAG_GLOBAL = &H1

            ''' <summary>
            ''' Make change in specified profile only
            ''' </summary>
            DICS_FLAG_CONFIGSPECIFIC = &H2

            ''' <summary>
            ''' 1 or more hardware profile-specific
            ''' </summary>
            DICS_FLAG_CONFIGGENERAL = &H4
        End Enum

        ''' <summary>
        ''' KeyType values for SetupDiCreateDevRegKey, SetupDiOpenDevRegKey, and SetupDiDeleteDevRegKey.
        ''' </summary>
        Public Enum DIREG As UInteger
            ''' <summary>
            ''' Open/Create/Delete device key
            ''' </summary>
            DIREG_DEV = &H1

            ''' <summary>
            ''' Open/Create/Delete driver key
            ''' </summary>
            DIREG_DRV = &H2

            ''' <summary>
            ''' Delete both driver and Device key
            ''' </summary>
            DIREG_BOTH = &H4
        End Enum

        Public Enum WinErrors As Long
            ERROR_SUCCESS = 0
            ERROR_INVALID_FUNCTION = 1
            ERROR_FILE_NOT_FOUND = 2
            ERROR_PATH_NOT_FOUND = 3
            ERROR_TOO_MANY_OPEN_FILES = 4
            ERROR_ACCESS_DENIED = 5
            ERROR_INVALID_HANDLE = 6
            ERROR_ARENA_TRASHED = 7
            ERROR_NOT_ENOUGH_MEMORY = 8
            ERROR_INVALID_BLOCK = 9
            ERROR_BAD_ENVIRONMENT = 10
            ERROR_BAD_FORMAT = 11
            ERROR_INVALID_ACCESS = 12
            ERROR_INVALID_DATA = 13
            ERROR_OUTOFMEMORY = 14
            ERROR_INSUFFICIENT_BUFFER = 122
            ERROR_MORE_DATA = 234
            ERROR_NO_MORE_ITEMS = 259
            ERROR_SERVICE_SPECIFIC_ERROR = 1066
            ERROR_INVALID_USER_BUFFER = 1784
        End Enum

        Public Enum CRErrorCodes
            CR_SUCCESS = 0
            CR_DEFAULT
            CR_OUT_OF_MEMORY
            CR_INVALID_POINTER
            CR_INVALID_FLAG
            CR_INVALID_DEVNODE
            CR_INVALID_RES_DES
            CR_INVALID_LOG_CONF
            CR_INVALID_ARBITRATOR
            CR_INVALID_NODELIST
            CR_DEVNODE_HAS_REQS
            CR_INVALID_RESOURCEID
            CR_DLVXD_NOT_FOUND 'WIN 95 ONLY
            CR_NO_SUCH_DEVNODE
            CR_NO_MORE_LOG_CONF
            CR_NO_MORE_RES_DES
            CR_ALREADY_SUCH_DEVNODE
            CR_INVALID_RANGE_LIST
            CR_INVALID_RANGE
            CR_FAILURE
            CR_NO_SUCH_LOGICAL_DEV
            CR_CREATE_BLOCKED
            CR_NOT_SYSTEM_VM 'WIN 95 ONLY
            CR_REMOVE_VETOED
            CR_APM_VETOED
            CR_INVALID_LOAD_TYPE
            CR_BUFFER_SMALL
            CR_NO_ARBITRATOR
            CR_NO_REGISTRY_HANDLE
            CR_REGISTRY_ERROR
            CR_INVALID_DEVICE_ID
            CR_INVALID_DATA
            CR_INVALID_API
            CR_DEVLOADER_NOT_READY
            CR_NEED_RESTART
            CR_NO_MORE_HW_PROFILES
            CR_DEVICE_NOT_THERE
            CR_NO_SUCH_VALUE
            CR_WRONG_TYPE
            CR_INVALID_PRIORITY
            CR_NOT_DISABLEABLE
            CR_FREE_RESOURCES
            CR_QUERY_VETOED
            CR_CANT_SHARE_IRQ
            CR_NO_DEPENDENT
            CR_SAME_RESOURCES
            CR_NO_SUCH_REGISTRY_KEY
            CR_INVALID_MACHINENAME 'NT ONLY
            CR_REMOTE_COMM_FAILURE 'NT ONLY
            CR_MACHINE_UNAVAILABLE 'NT ONLY
            CR_NO_CM_SERVICES 'NT ONLY
            CR_ACCESS_DENIED 'NT ONLY
            CR_CALL_NOT_IMPLEMENTED
            CR_INVALID_PROPERTY
            CR_DEVICE_INTERFACE_ACTIVE
            CR_NO_SUCH_DEVICE_INTERFACE
            CR_INVALID_REFERENCE_STRING
            CR_INVALID_CONFLICT_LIST
            CR_INVALID_INDEX
            CR_INVALID_STRUCTURE_SIZE
            NUM_CR_RESULTS
        End Enum

        ''' <summary>
        ''' Device registry property codes
        ''' </summary>
        Public Enum SPDRP As Integer
            ''' <summary>
            ''' DeviceDesc (R/W)
            ''' </summary>
            SPDRP_DEVICEDESC = &H0

            ''' <summary>
            ''' HardwareID (R/W)
            ''' </summary>
            SPDRP_HARDWAREID = &H1

            ''' <summary>
            ''' CompatibleIDs (R/W)
            ''' </summary>
            SPDRP_COMPATIBLEIDS = &H2

            ''' <summary>
            ''' unused
            ''' </summary>
            SPDRP_UNUSED0 = &H3

            ''' <summary>
            ''' Service (R/W)
            ''' </summary>
            SPDRP_SERVICE = &H4

            ''' <summary>
            ''' unused
            ''' </summary>
            SPDRP_UNUSED1 = &H5

            ''' <summary>
            ''' unused
            ''' </summary>
            SPDRP_UNUSED2 = &H6

            ''' <summary>
            ''' Class (R--tied to ClassGUID)
            ''' </summary>
            SPDRP_CLASS = &H7

            ''' <summary>
            ''' ClassGUID (R/W)
            ''' </summary>
            SPDRP_CLASSGUID = &H8

            ''' <summary>
            ''' Driver (R/W)
            ''' </summary>
            SPDRP_DRIVER = &H9

            ''' <summary>
            ''' ConfigFlags (R/W)
            ''' </summary>
            SPDRP_CONFIGFLAGS = &HA

            ''' <summary>
            ''' Mfg (R/W)
            ''' </summary>
            SPDRP_MFG = &HB

            ''' <summary>
            ''' FriendlyName (R/W)
            ''' </summary>
            SPDRP_FRIENDLYNAME = &HC

            ''' <summary>
            ''' LocationInformation (R/W)
            ''' </summary>
            SPDRP_LOCATION_INFORMATION = &HD

            ''' <summary>
            ''' PhysicalDeviceObjectName (R)
            ''' </summary>
            SPDRP_PHYSICAL_DEVICE_OBJECT_NAME = &HE

            ''' <summary>
            ''' Capabilities (R)
            ''' </summary>
            SPDRP_CAPABILITIES = &HF

            ''' <summary>
            ''' UiNumber (R)
            ''' </summary>
            SPDRP_UI_NUMBER = &H10

            ''' <summary>
            ''' UpperFilters (R/W)
            ''' </summary>
            SPDRP_UPPERFILTERS = &H11

            ''' <summary>
            ''' LowerFilters (R/W)
            ''' </summary>
            SPDRP_LOWERFILTERS = &H12

            ''' <summary>
            ''' BusTypeGUID (R)
            ''' </summary>
            SPDRP_BUSTYPEGUID = &H13

            ''' <summary>
            ''' LegacyBusType (R)
            ''' </summary>
            SPDRP_LEGACYBUSTYPE = &H14

            ''' <summary>
            ''' BusNumber (R)
            ''' </summary>
            SPDRP_BUSNUMBER = &H15

            ''' <summary>
            ''' Enumerator Name (R)
            ''' </summary>
            SPDRP_ENUMERATOR_NAME = &H16

            ''' <summary>
            ''' Security (R/W, binary form)
            ''' </summary>
            SPDRP_SECURITY = &H17

            ''' <summary>
            ''' Security (W, SDS form)
            ''' </summary>
            SPDRP_SECURITY_SDS = &H18

            ''' <summary>
            ''' Device Type (R/W)
            ''' </summary>
            SPDRP_DEVTYPE = &H19

            ''' <summary>
            ''' Device is exclusive-access (R/W)
            ''' </summary>
            SPDRP_EXCLUSIVE = &H1A

            ''' <summary>
            ''' Device Characteristics (R/W)
            ''' </summary>
            SPDRP_CHARACTERISTICS = &H1B

            ''' <summary>
            ''' Device Address (R)
            ''' </summary>
            SPDRP_ADDRESS = &H1C

            ''' <summary>
            ''' UiNumberDescFormat (R/W)
            ''' </summary>
            SPDRP_UI_NUMBER_DESC_FORMAT = &H1D

            ''' <summary>
            ''' Device Power Data (R)
            ''' </summary>
            SPDRP_DEVICE_POWER_DATA = &H1E

            ''' <summary>
            ''' Removal Policy (R)
            ''' </summary>
            SPDRP_REMOVAL_POLICY = &H1F

            ''' <summary>
            ''' Hardware Removal Policy (R)
            ''' </summary>
            SPDRP_REMOVAL_POLICY_HW_DEFAULT = &H20

            ''' <summary>
            ''' Removal Policy Override (RW)
            ''' </summary>
            SPDRP_REMOVAL_POLICY_OVERRIDE = &H21

            ''' <summary>
            ''' Device Install State (R)
            ''' </summary>
            SPDRP_INSTALL_STATE = &H22

            ''' <summary>
            ''' Device Location Paths (R)
            ''' </summary>
            SPDRP_LOCATION_PATHS = &H23
        End Enum

        'pack=8 for 64 bit.
        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure SP_DEVINFO_DATA
            Public cbSize As UInteger
            Public ClassGuid As Guid
            Public DevInst As UInteger
            Public Reserved As IntPtr
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure SP_DEVICE_INTERFACE_DATA
            Public cbSize As UInteger
            Public interfaceClassGuid As Guid
            Public flags As UInteger
            Private reserved As IntPtr
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure SP_DEVICE_INTERFACE_DETAIL_DATA
            Public cbSize As UInteger
            <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=256)>
            Public devicePath As String
        End Structure

        <StructLayout(LayoutKind.Explicit)>
        Private Structure DevBroadcastDeviceInterfaceBuffer
            Public Sub New(ByVal deviceType As Int32)
                dbch_size = Marshal.SizeOf(GetType(DevBroadcastDeviceInterfaceBuffer))
                dbch_devicetype = deviceType
                dbch_reserved = 0
            End Sub

            <FieldOffset(0)>
            Public dbch_size As Int32
            <FieldOffset(4)>
            Public dbch_devicetype As Int32
            <FieldOffset(8)>
            Public dbch_reserved As Int32
        End Structure
        <StructLayout(LayoutKind.Sequential)>
        Public Structure DEV_BROADCAST_HDR
            Public dbcc_size As Integer
            Public dbcc_devicetype As Integer
            Public dbcc_reserved As Integer
        End Structure
        <StructLayout(LayoutKind.Sequential)>
        Public Structure DEV_BROADCAST_HANDLE
            Public dbch_size As Int32
            Public dbch_devicetype As Int32
            Public dbch_reserved As Int32
            Public dbch_handle As IntPtr
            Public dbch_hdevnotify As IntPtr
            Public dbch_eventguid As Guid
            Public dbch_nameoffset As Long
            Public dbch_data As Byte
            Public dbch_data1 As Byte
        End Structure

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Public Structure DEV_BROADCAST_DEVICEINTERFACE
            Public dbcc_size As Int32
            Public dbcc_devicetype As Int32
            Public dbcc_reserved As Int32
            <MarshalAs(UnmanagedType.ByValArray, ArraySubType:=UnmanagedType.U1, SizeConst:=16)>
            Public dbcc_classguid() As Byte
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=128)>
            Public dbcc_name() As Char
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Public Structure DEV_BROADCAST_VOLUME
            Public dbcv_size As Int32
            Public dbcv_devicetype As Int32
            Public dbcv_reserved As Int32
            Public dbcv_unitmask As Int32
            Public dbcv_flags As Int16
        End Structure

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Public Structure DEV_BROADCAST_PORT
            Public dbcp_size As Int32
            Public dbcp_devicetype As Int32
            Public dbcp_reserved As Int32
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=128)>
            Public dbcp_name() As Char
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Public Structure DEV_BROADCAST_OEM
            Public dbco_size As Int32
            Public dbco_devicetype As Int32
            Public dbco_reserved As Int32
            Public dbco_identifier As Int32
            Public dbco_suppfunc As Int32
        End Structure

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function RegisterDeviceNotification(ByVal hRecipient As IntPtr, ByVal NotificationFilter As IntPtr, ByVal Flags As Int32) As IntPtr
        End Function

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function UnregisterDeviceNotification(ByVal hHandle As IntPtr) As Boolean
        End Function

        ''' <summary>
        ''' The SetupDiEnumDeviceInfo function retrieves a context structure for a device information element of the specified
        ''' device information set. Each call returns information about one device. The function can be called repeatedly
        ''' to get information about several devices.
        ''' </summary>
        ''' <param name="DeviceInfoSet">A handle to the device information set for which to return an SP_DEVINFO_DATA structure that represents a device information element.</param>
        ''' <param name="MemberIndex">A zero-based index of the device information element to retrieve.</param>
        ''' <param name="DeviceInfoData">A pointer to an SP_DEVINFO_DATA structure to receive information about an enumerated device information element. The caller must set DeviceInfoData.cbSize to sizeof(SP_DEVINFO_DATA).</param>
        ''' <returns></returns>
        <DllImport("setupapi.dll", SetLastError:=True)>
        Public Shared Function SetupDiEnumDeviceInfo(ByVal DeviceInfoSet As IntPtr, ByVal MemberIndex As UInteger, ByRef DeviceInfoData As SP_DEVINFO_DATA) As Boolean
        End Function

        ''' <summary>
        ''' A call to SetupDiEnumDeviceInterfaces retrieves a pointer to a structure that identifies a specific device interface
        ''' in the previously retrieved DeviceInfoSet array. The call specifies a device interface by passing an array index.
        ''' To retrieve information about all of the device interfaces, an application can loop through the array,
        ''' incrementing the array index until the function returns zero, indicating that there are no more interfaces.
        ''' The GetLastError API function then returns No more data is available.
        ''' </summary>
        ''' <param name="hDevInfo">Input: Give it the HDEVINFO we got from SetupDiGetClassDevs()</param>
        ''' <param name="devInfo">Input (optional)</param>
        ''' <param name="interfaceClassGuid">Input</param>
        ''' <param name="memberIndex">Input: "Index" of the device you are interested in getting the path for.</param>
        ''' <param name="deviceInterfaceData">Output: This function fills in an "SP_DEVICE_INTERFACE_DATA" structure.</param>
        ''' <returns></returns>
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
        Public Shared Function SetupDiEnumDeviceInterfaces(ByVal hDevInfo As IntPtr, ByVal devInfo As IntPtr, ByRef interfaceClassGuid As Guid, ByVal memberIndex As UInteger, ByRef deviceInterfaceData As SP_DEVICE_INTERFACE_DATA) As Boolean
        End Function

        ''' <summary>
        ''' Gives us a device path, which is needed before CreateFile() can be used.
        ''' </summary>
        ''' <param name="hDevInfo">Input: Wants HDEVINFO which can be obtained from SetupDiGetClassDevs()</param>
        ''' <param name="deviceInterfaceData">Input: Pointer to a structure which defines the device interface.</param>
        ''' <param name="deviceInterfaceDetailData">Output: Pointer to a structure, which will contain the device path.</param>
        ''' <param name="deviceInterfaceDetailDataSize">Input: Number of bytes to retrieve.</param>
        ''' <param name="requiredSize">Output (optional): The number of bytes needed to hold the entire struct</param>
        ''' <param name="deviceInfoData">Output</param>
        ''' <returns></returns>
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
        Public Shared Function SetupDiGetDeviceInterfaceDetail(ByVal hDevInfo As IntPtr, ByRef deviceInterfaceData As SP_DEVICE_INTERFACE_DATA, ByRef deviceInterfaceDetailData As SP_DEVICE_INTERFACE_DETAIL_DATA, ByVal deviceInterfaceDetailDataSize As UInteger, <System.Runtime.InteropServices.Out()> ByRef requiredSize As UInteger, ByRef deviceInfoData As SP_DEVINFO_DATA) As Boolean
        End Function

        ''' <summary>
        ''' Frees up memory by destroying a DeviceInfoList
        ''' </summary>
        ''' <param name="hDevInfo"></param>
        ''' <returns></returns>
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
        Public Shared Function SetupDiDestroyDeviceInfoList(ByVal hDevInfo As IntPtr) As Boolean 'Input: Give it a handle to a device info list to deallocate from RAM.
        End Function

        ''' <summary>
        ''' Returns a HDEVINFO type for a device information set.
        ''' We will need the HDEVINFO as in input parameter for calling many of the other SetupDixxx() functions.
        ''' </summary>
        ''' <param name="ClassGuid"></param>
        ''' <param name="Enumerator"></param>
        ''' <param name="hwndParent"></param>
        ''' <param name="Flags"></param>
        ''' <returns></returns>
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto)>
        Public Shared Function SetupDiGetClassDevs(ByRef ClassGuid As Guid, ByVal Enumerator As IntPtr, ByVal hwndParent As IntPtr, ByVal Flags As UInteger) As IntPtr
        End Function
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto)>
        Public Shared Function SetupDiGetClassDevs(ByVal ClassGuid As IntPtr, ByVal Enumerator As String, ByVal hwndParent As IntPtr, ByVal Flags As Integer) As IntPtr
        End Function
        ''' <summary>
        ''' The SetupDiGetDeviceRegistryProperty function retrieves the specified device property.
        ''' This handle is typically returned by the SetupDiGetClassDevs or SetupDiGetClassDevsEx function.
        ''' </summary>
        ''' <param Name="DeviceInfoSet">Handle to the device information set that contains the interface and its underlying device.</param>
        ''' <param Name="DeviceInfoData">Pointer to an SP_DEVINFO_DATA structure that defines the device instance.</param>
        ''' <param Name="Property">Device property to be retrieved. SEE MSDN</param>
        ''' <param Name="PropertyRegDataType">Pointer to a variable that receives the registry data Type. This parameter can be NULL.</param>
        ''' <param Name="PropertyBuffer">Pointer to a buffer that receives the requested device property.</param>
        ''' <param Name="PropertyBufferSize">Size of the buffer, in bytes.</param>
        ''' <param Name="RequiredSize">Pointer to a variable that receives the required buffer size, in bytes. This parameter can be NULL.</param>
        ''' <returns>If the function succeeds, the return value is nonzero.</returns>
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
        Public Shared Function SetupDiGetDeviceRegistryProperty(ByVal DeviceInfoSet As IntPtr, ByRef DeviceInfoData As SP_DEVINFO_DATA, ByVal [Property] As UInteger, ByRef PropertyRegDataType As UInteger, ByVal PropertyBuffer As IntPtr, ByVal PropertyBufferSize As UInteger, ByRef RequiredSize As UInteger) As Boolean
        End Function

        ''' <summary>
        ''' The CM_Get_Parent function obtains a device instance handle to the parent node of a specified device node, in the local machine's device tree.
        ''' </summary>
        ''' <param name="pdnDevInst">Caller-supplied pointer to the device instance handle to the parent node that this function retrieves. The retrieved handle is bound to the local machine.</param>
        ''' <param name="dnDevInst">Caller-supplied device instance handle that is bound to the local machine.</param>
        ''' <param name="ulFlags">Not used, must be zero.</param>
        ''' <returns>If the operation succeeds, the function returns CR_SUCCESS. Otherwise, it returns one of the CR_-prefixed error codes defined in cfgmgr32.h.</returns>
        <DllImport("setupapi.dll")>
        Public Shared Function CM_Get_Parent(<System.Runtime.InteropServices.Out()> ByRef pdnDevInst As UInteger, ByVal dnDevInst As UInteger, ByVal ulFlags As Integer) As Integer
        End Function

        ''' <summary>
        ''' The CM_Get_Device_ID function retrieves the device instance ID for a specified device instance, on the local machine.
        ''' </summary>
        ''' <param name="dnDevInst">Caller-supplied device instance handle that is bound to the local machine.</param>
        ''' <param name="Buffer">Address of a buffer to receive a device instance ID string. The required buffer size can be obtained by calling CM_Get_Device_ID_Size, then incrementing the received value to allow room for the string's terminating NULL.</param>
        ''' <param name="BufferLen">Caller-supplied length, in characters, of the buffer specified by Buffer.</param>
        ''' <param name="ulFlags">Not used, must be zero.</param>
        ''' <returns>If the operation succeeds, the function returns CR_SUCCESS. Otherwise, it returns one of the CR_-prefixed error codes defined in cfgmgr32.h.</returns>
        <DllImport("setupapi.dll", CharSet:=CharSet.Auto)>
        Public Shared Function CM_Get_Device_ID(ByVal dnDevInst As UInteger, ByVal Buffer As IntPtr, ByVal BufferLen As Integer, ByVal ulFlags As Integer) As Integer
        End Function

        ''' <summary>
        ''' The SetupDiOpenDevRegKey function opens a registry key for device-specific configuration information.
        ''' </summary>
        ''' <param name="hDeviceInfoSet">A handle to the device information set that contains a device information element that represents the device for which to open a registry key.</param>
        ''' <param name="DeviceInfoData">A pointer to an SP_DEVINFO_DATA structure that specifies the device information element in DeviceInfoSet.</param>
        ''' <param name="Scope">The scope of the registry key to open. The scope determines where the information is stored. The scope can be global or specific to a hardware profile. The scope is specified by one of the following values:
        ''' DICS_FLAG_GLOBAL Open a key to store global configuration information. This information is not specific to a particular hardware profile. For NT-based operating systems this opens a key that is rooted at HKEY_LOCAL_MACHINE. The exact key opened depends on the value of the KeyType parameter.
        ''' DICS_FLAG_CONFIGSPECIFIC Open a key to store hardware profile-specific configuration information. This key is rooted at one of the hardware-profile specific branches, instead of HKEY_LOCAL_MACHINE. The exact key opened depends on the value of the KeyType parameter.</param>
        ''' <param name="HwProfile">A hardware profile value, which is set as follows:
        ''' If Scope is set to DICS_FLAG_CONFIGSPECIFIC, HwProfile specifies the hardware profile of the key that is to be opened.
        ''' If HwProfile is 0, the key for the current hardware profile is opened.
        ''' If Scope is DICS_FLAG_GLOBAL, HwProfile is ignored.</param>
        ''' <param name="KeyType">The type of registry storage key to open, which can be one of the following values:
        ''' DIREG_DEV Open a hardware key for the device.
        ''' DIREG_DRV Open a software key for the device.
        ''' For more information about a device's hardware and software keys, see Driver Information in the Registry.</param>
        ''' <param name="samDesired">The registry security access that is required for the requested key. For information about registry security access values of type REGSAM, see the Microsoft Windows SDK documentation.</param>
        ''' <returns>If the function is successful, it returns a handle to an opened registry key where private configuration data pertaining to this device instance can be stored/retrieved.
        ''' If the function fails, it returns INVALID_HANDLE_VALUE. To get extended error information, call GetLastError.</returns>
        <DllImport("Setupapi", CharSet:=CharSet.Auto, SetLastError:=True)>
        Public Shared Function SetupDiOpenDevRegKey(ByVal hDeviceInfoSet As IntPtr, ByRef DeviceInfoData As SP_DEVINFO_DATA, ByVal Scope As UInteger, ByVal HwProfile As UInteger, ByVal KeyType As UInteger, ByVal samDesired As UInteger) As IntPtr
        End Function

        ''' <summary>
        ''' Retrieves the type and data for the specified value name associated with an open registry key.
        ''' </summary>
        ''' <param name="hKey">A handle to an open registry key. The key must have been opened with the KEY_QUERY_VALUE access right.</param>
        ''' <param name="lpValueName">The name of the registry value.
        ''' If lpValueName is NULL or an empty string, "", the function retrieves the type and data for the key's unnamed or default value, if any.
        ''' If lpValueName specifies a key that is not in the registry, the function returns ERROR_FILE_NOT_FOUND.</param>
        ''' <param name="lpReserved">This parameter is reserved and must be NULL.</param>
        ''' <param name="lpType">A pointer to a variable that receives a code indicating the type of data stored in the specified value. The lpType parameter can be NULL if the type code is not required.</param>
        ''' <param name="lpData">A pointer to a buffer that receives the value's data. This parameter can be NULL if the data is not required.</param>
        ''' <param name="lpcbData">A pointer to a variable that specifies the size of the buffer pointed to by the lpData parameter, in bytes. When the function returns, this variable contains the size of the data copied to lpData.
        ''' The lpcbData parameter can be NULL only if lpData is NULL.
        ''' If the data has the REG_SZ, REG_MULTI_SZ or REG_EXPAND_SZ type, this size includes any terminating null character or characters unless the data was stored without them. For more information, see Remarks.
        ''' If the buffer specified by lpData parameter is not large enough to hold the data, the function returns ERROR_MORE_DATA and stores the required buffer size in the variable pointed to by lpcbData. In this case, the contents of the lpData buffer are undefined.
        ''' If lpData is NULL, and lpcbData is non-NULL, the function returns ERROR_SUCCESS and stores the size of the data, in bytes, in the variable pointed to by lpcbData. This enables an application to determine the best way to allocate a buffer for the value's data.If hKey specifies HKEY_PERFORMANCE_DATA and the lpData buffer is not large enough to contain all of the returned data, RegQueryValueEx returns ERROR_MORE_DATA and the value returned through the lpcbData parameter is undefined. This is because the size of the performance data can change from one call to the next. In this case, you must increase the buffer size and call RegQueryValueEx again passing the updated buffer size in the lpcbData parameter. Repeat this until the function succeeds. You need to maintain a separate variable to keep track of the buffer size, because the value returned by lpcbData is unpredictable.
        ''' If the lpValueName registry value does not exist, RegQueryValueEx returns ERROR_FILE_NOT_FOUND and the value returned through the lpcbData parameter is undefined.</param>
        ''' <returns>If the function succeeds, the return value is ERROR_SUCCESS.
        ''' If the function fails, the return value is a system error code.
        ''' If the lpData buffer is too small to receive the data, the function returns ERROR_MORE_DATA.
        ''' If the lpValueName registry value does not exist, the function returns ERROR_FILE_NOT_FOUND.</returns>
        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode, EntryPoint:="RegQueryValueExW", SetLastError:=True)>
        Public Shared Function RegQueryValueEx(ByVal hKey As IntPtr, ByVal lpValueName As String, ByVal lpReserved As UInteger, <System.Runtime.InteropServices.Out()> ByRef lpType As UInteger, ByVal lpData As System.Text.StringBuilder, ByRef lpcbData As UInteger) As Integer
        End Function

        ''' <summary>
        ''' Closes a handle to the specified registry key.
        ''' </summary>
        ''' <param name="hKey">A handle to the open key to be closed.</param>
        ''' <returns>If the function succeeds, the return value is ERROR_SUCCESS.
        ''' If the function fails, the return value is a nonzero error code defined in Winerror.h.</returns>
        <DllImport("advapi32.dll", SetLastError:=True)>
        Public Shared Function RegCloseKey(ByVal hKey As IntPtr) As Integer
        End Function

    End Class

    'Delegate for event handler to handle the device events 
    Public Delegate Sub USBDeviceEventHandler(ByVal sender As Object, ByVal e As USBDeviceEventArgs)

    ''' <summary>
    ''' Class for passing in custom arguments to our event handlers.
    ''' </summary>
    Public Class USBDeviceEventArgs
        Inherits EventArgs

        ''' <summary>
        ''' Get/Set the value indicating that the event should be cancelled 
        ''' Only in QueryRemove handler.
        ''' </summary>
        Public Cancel As Boolean

        ''' <summary>
        ''' Set to true in your DeviceArrived event handler if you wish to receive the 
        ''' QueryRemove event for this device. 
        ''' </summary>
        Public HookQueryRemove As Boolean

        Public Sub New()
            Cancel = False
            HookQueryRemove = False
        End Sub
    End Class

    ''' <summary>
    ''' Gets the value indicating whether the query remove event will be fired.
    ''' </summary>
    Public ReadOnly Property IsQueryHooked As Boolean
        Get
            If deviceEventHandle = IntPtr.Zero Then
                Return False
            Else
                Return True
            End If
        End Get
    End Property

    ''' <summary>
    ''' Registers to be notified when devices are added or removed.
    ''' </summary>
    ''' <param name="register">True to register, False to unregister</param>
    ''' <param name="WindowsHandle">The handle of the Windows. For .net: Form.Handle. For WPF HwndSource.Handle.</param>
    ''' <returns>True if successfull, False otherwise</returns>
    ' INSTANT VB NOTE: The parameter Register was renamed since it may cause conflicts with calls to static members of the user-defined type with this name:
    Public Function RegisterForDeviceChange(ByVal Register_Conflict As Boolean, ByVal WindowsHandle As IntPtr) As Boolean 'System.Windows.Forms.Form f)
        ' INSTANT VB NOTE: The variable Status was renamed since it may cause conflicts with calls to static members of the user-defined type with this name:
        Dim Status_Conflict As Boolean = False
        Dim LastError As Long

        If Register_Conflict Then
            Dim deviceInterface As New Win32Wrapper.DEV_BROADCAST_DEVICEINTERFACE()
            Dim size As Integer = Marshal.SizeOf(deviceInterface)
            deviceInterface.dbcc_size = size
            deviceInterface.dbcc_devicetype = CInt(Win32Wrapper.DBTDEVTYP.DBT_DEVTYP_DEVICEINTERFACE)
            Dim buffer As IntPtr = CType(Nothing, IntPtr)
            buffer = Marshal.AllocHGlobal(size)
            Marshal.StructureToPtr(deviceInterface, buffer, True)
            deviceEventHandle = Win32Wrapper.RegisterDeviceNotification(WindowsHandle, buffer, CInt(Win32Wrapper.DEVICE_NOTIFY.DEVICE_NOTIFY_WINDOW_HANDLE Or Win32Wrapper.DEVICE_NOTIFY.DEVICE_NOTIFY_ALL_INTERFACE_CLASSES))
            Status_Conflict = (deviceEventHandle <> IntPtr.Zero)
            If Not Status_Conflict Then
                LastError = Marshal.GetLastWin32Error()
            End If
            Marshal.FreeHGlobal(buffer)
        Else
            If deviceEventHandle <> IntPtr.Zero Then
                Status_Conflict = Win32Wrapper.UnregisterDeviceNotification(deviceEventHandle)
            End If
            deviceEventHandle = IntPtr.Zero
        End If

        Return Status_Conflict
    End Function

    Public Sub ProcessWindowsMessage(ByVal Msg As Integer, ByVal WParam As IntPtr, ByVal LParam As IntPtr, ByRef handled As Boolean) 'ref Message m)
        Dim devType As Win32Wrapper.DBTDEVTYP

        If Msg = Win32Wrapper.WM_DEVICECHANGE Then
            Select Case WParam.ToInt32()
                Case CInt(Win32Wrapper.DBTDEVICE.DBT_DEVICEARRIVAL)
                    devType = CType(Marshal.ReadInt32(LParam, 4), Win32Wrapper.DBTDEVTYP)
                    If devType = Win32Wrapper.DBTDEVTYP.DBT_DEVTYP_DEVICEINTERFACE Then
                        handled = True
                        Dim e As New USBDeviceEventArgs()
                        RaiseEvent USBDeviceAttached(Me, e)
                    End If

                Case CInt(Win32Wrapper.DBTDEVICE.DBT_DEVICEQUERYREMOVE)
                    devType = CType(Marshal.ReadInt32(LParam, 4), Win32Wrapper.DBTDEVTYP)
                    If devType = Win32Wrapper.DBTDEVTYP.DBT_DEVTYP_DEVICEINTERFACE Then
                        handled = True
                        Dim e As New USBDeviceEventArgs()
                        RaiseEvent USBDeviceQueryRemove(Me, e)
                    End If

                Case CInt(Win32Wrapper.DBTDEVICE.DBT_DEVICEREMOVECOMPLETE)
                    handled = True
                    devType = CType(Marshal.ReadInt32(LParam, 4), Win32Wrapper.DBTDEVTYP)
                    If devType = Win32Wrapper.DBTDEVTYP.DBT_DEVTYP_DEVICEINTERFACE Then
                        Dim e As New USBDeviceEventArgs()
                        RaiseEvent USBDeviceRemoved(Me, e)
                    End If
            End Select
        End If
    End Sub

    Public Structure DeviceProperties
        Public DeviceDescription As String
        Public FriendlyName As String
        Public DeviceType As String
        Public DeviceManufacturer As String
        Public DeviceClass As String
        Public DeviceLocation As String
        Public DevicePath As String
        Public DevicePhysicalObjectName As String
        Public COMPort As String
    End Structure
    Public Structure usblist
        Public HardwareID As String
        Public Vid As String
        Public Pid As String
        Public FriendlyName As String
        Public Description As String
        Public Manufacturer As String
        Public DevicePath As String
        Public COMPort As String
    End Structure
    ''' <summary>
    ''' Enumerate all USB devices and look for the device whose VID and PID are provided.
    ''' </summary>
    ''' <param name="VID">The Vendor ID of the USB Device.</param>
    ''' <param name="PID">The Product ID of the USB Device.</param>
    ''' <param name="ListOfDP">A list of Device Properties structures.</param>
    ''' <param name="GetCOMPort">Set to True to retrieve the COM Port number if the Device is emulating a Serial Port.</param>
    ''' <param name="MI">Optional: The Interface of the USB Device to be used when searching for Composite Devices.</param>
    ''' <returns>True the Device is found.</returns>
    Public Shared Function setusb(ByVal devicename As String, ByRef ListOfDP As List(Of usblist), ByVal comport As Boolean) As Boolean
        Dim DevEnum As String = "USB"
        Dim descriptions As IntPtr = Marshal.AllocHGlobal(BUFFER_SIZE)
        Dim h As IntPtr = IntPtr.Zero
        Dim LastError As Win32Wrapper.WinErrors
        Dim DP As New usblist()
        ListOfDP.Clear()
        Try
            h = Win32Wrapper.SetupDiGetClassDevs(IntPtr.Zero, DevEnum, IntPtr.Zero, CInt(Win32Wrapper.DIGCF.DIGCF_PRESENT Or Win32Wrapper.DIGCF.DIGCF_ALLCLASSES))
            If h.ToInt32() <> INVALID_HANDLE_VALUE Then
                Dim Success As Boolean = True
                Dim i As UInteger = 0
                Do While Success
                    If Success Then
                        Dim RegType As UInteger = 0
                        Dim Ptr As IntPtr = IntPtr.Zero
                        Dim DevInfoData As New Win32Wrapper.SP_DEVINFO_DATA()
                        DevInfoData.cbSize = CUInt(Marshal.SizeOf(DevInfoData))
                        Success = Win32Wrapper.SetupDiEnumDeviceInfo(h, i, DevInfoData)
                        If Success Then
                            Dim RequiredSize As UInteger = 0 'SPDRP_DEVICEDESC
                            Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_HARDWAREID), RegType, IntPtr.Zero, 0, RequiredSize)
                            LastError = CType(Marshal.GetLastWin32Error(), Win32Wrapper.WinErrors)
                            If LastError = Win32Wrapper.WinErrors.ERROR_INSUFFICIENT_BUFFER Then
                                If RequiredSize <= BUFFER_SIZE Then
                                    If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_DEVICEDESC), RegType, descriptions, BUFFER_SIZE, RequiredSize) Then
                                        Dim Description = Marshal.PtrToStringAuto(descriptions)
                                        Dim bestfrend As String = Marshal.PtrToStringAuto(descriptions).ToLowerInvariant()
                                        If Not String.IsNullOrEmpty(bestfrend) AndAlso bestfrend.Contains(devicename) Then
                                            DP.Description = Description
                                            DP.FriendlyName = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_FRIENDLYNAME), RegType, descriptions, BUFFER_SIZE, RequiredSize) Then
                                                DP.FriendlyName = Marshal.PtrToStringAuto(descriptions)
                                            End If
                                            DP.Manufacturer = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_MFG), RegType, descriptions, BUFFER_SIZE, RequiredSize) Then
                                                DP.Manufacturer = Marshal.PtrToStringAuto(descriptions)
                                            End If
                                            DP.HardwareID = String.Empty
                                            DP.Vid = String.Empty
                                            DP.Pid = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_HARDWAREID), RegType, descriptions, BUFFER_SIZE, RequiredSize) Then
                                                Dim HardwareID As String = Marshal.PtrToStringAuto(descriptions)
                                                DP.HardwareID = HardwareID
                                                DP.Vid = HardwareID.Substring(HardwareID.IndexOf("VID_") + 4).Substring(0, 4)
                                                DP.Pid = HardwareID.Substring(HardwareID.IndexOf("PID_") + 4).Substring(0, 4)
                                            End If
                                            DP.DevicePath = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_LOCATION_PATHS), RegType, descriptions, BUFFER_SIZE, RequiredSize) Then
                                                DP.DevicePath = Marshal.PtrToStringAuto(descriptions)
                                            End If
                                            DP.COMPort = String.Empty
                                            If comport Then
                                                Dim hDeviceRegistryKey As IntPtr
                                                hDeviceRegistryKey = Win32Wrapper.SetupDiOpenDevRegKey(h, DevInfoData, CUInt(Win32Wrapper.DICS_FLAG.DICS_FLAG_GLOBAL), 0, CUInt(Win32Wrapper.DIREG.DIREG_DEV), CUInt(Win32Wrapper.REGKEYSECURITY.KEY_READ))
                                                If hDeviceRegistryKey.ToInt32() = INVALID_HANDLE_VALUE Then
                                                    LastError = CType(Marshal.GetLastWin32Error(), Win32Wrapper.WinErrors)
                                                    Exit Do
                                                Else
                                                    Dim Data As New StringBuilder(BUFFER_SIZE)
                                                    ' INSTANT VB NOTE: The variable Size was renamed since it may cause conflicts with calls to static members of the user-defined type with this name:
                                                    Dim Size_Conflict As UInteger = CUInt(Data.Capacity)
                                                    Dim Result As Integer
                                                    Dim Type As UInteger
                                                    Result = Win32Wrapper.RegQueryValueEx(hDeviceRegistryKey, "PortName", 0, Type, Data, Size_Conflict)
                                                    If Result = CInt(Win32Wrapper.WinErrors.ERROR_SUCCESS) Then
                                                        DP.COMPort = Data.ToString()
                                                    End If
                                                    Win32Wrapper.RegCloseKey(hDeviceRegistryKey)
                                                End If
                                            End If
                                            ListOfDP.Add(DP)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    Else
                        LastError = CType(Marshal.GetLastWin32Error(), Win32Wrapper.WinErrors)
                        'Status = false;
                    End If
                    i += 1
                Loop
            End If
            Return (ListOfDP.Count > 0)
        Catch ex As Exception
            Throw ex
        Finally
            Win32Wrapper.SetupDiDestroyDeviceInfoList(h) 'Clean up the old structure we no longer need.
            Marshal.FreeHGlobal(descriptions)
        End Try
    End Function

    ''' <summary>
    ''' Enumerate all USB devices and look for the device whose VID and PID are provided.
    ''' </summary>
    ''' <param name="VID">The Vendor ID of the USB Device.</param>
    ''' <param name="PID">The Product ID of the USB Device.</param>
    ''' <param name="ListOfDP">A list of Device Properties structures.</param>
    ''' <param name="GetCOMPort">Set to True to retrieve the COM Port number if the Device is emulating a Serial Port.</param>
    ''' <param name="MI">Optional: The Interface of the USB Device to be used when searching for Composite Devices.</param>
    ''' <returns>True the Device is found.</returns>
    Public Shared Function GetUSBDevice(ByVal VID As UInteger, ByVal PID As UInteger, ByRef ListOfDP As List(Of DeviceProperties), ByVal GetCOMPort As Boolean, Optional ByVal MI? As UInteger = Nothing) As Boolean
        Dim IntPtrBuffer As IntPtr = Marshal.AllocHGlobal(BUFFER_SIZE)
        Dim h As IntPtr = IntPtr.Zero
        Dim LastError As Win32Wrapper.WinErrors
        Dim DP As New DeviceProperties()
        'bool Status = false;

        ListOfDP.Clear() 'Make sure the list of devices is empty
        Try
            Dim DevEnum As String = "USB"
            Dim ExpectedDeviceID As String = String.Empty
            Dim ExpectedInterfaceID As String = String.Empty

            ExpectedDeviceID = "VID_" & VID.ToString("X4") & "&" & "PID_" & PID.ToString("X4")
            ExpectedDeviceID = ExpectedDeviceID.ToLowerInvariant()

            If MI IsNot Nothing Then
                ExpectedInterfaceID = "MI_" & CUInt(MI).ToString("X2")
                ExpectedInterfaceID = ExpectedInterfaceID.ToLowerInvariant()
            End If

            h = Win32Wrapper.SetupDiGetClassDevs(IntPtr.Zero, DevEnum, IntPtr.Zero, CInt(Win32Wrapper.DIGCF.DIGCF_PRESENT Or Win32Wrapper.DIGCF.DIGCF_ALLCLASSES))
            If h.ToInt32() <> INVALID_HANDLE_VALUE Then
                Dim Success As Boolean = True
                Dim i As UInteger = 0
                Do While Success
                    If Success Then
                        Dim RequiredSize As UInteger = 0
                        Dim RegType As UInteger = 0
                        Dim Ptr As IntPtr = IntPtr.Zero

                        'Create a Device Info Data structure
                        Dim DevInfoData As New Win32Wrapper.SP_DEVINFO_DATA()
                        DevInfoData.cbSize = CUInt(Marshal.SizeOf(DevInfoData))
                        Success = Win32Wrapper.SetupDiEnumDeviceInfo(h, i, DevInfoData)

                        If Success Then
                            'Get the required buffer size
                            'First query for the size of the Hardware ID, so we know the size of the needed buffer to allocate to store the data.
                            Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_HARDWAREID), RegType, IntPtr.Zero, 0, RequiredSize)

                            LastError = CType(Marshal.GetLastWin32Error(), Win32Wrapper.WinErrors)
                            If LastError = Win32Wrapper.WinErrors.ERROR_INSUFFICIENT_BUFFER Then
                                If RequiredSize <= BUFFER_SIZE Then
                                    If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_HARDWAREID), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                        Dim HardwareID As String = Marshal.PtrToStringAuto(IntPtrBuffer)
                                        HardwareID = HardwareID.ToLowerInvariant()
                                        If HardwareID.Contains(ExpectedDeviceID) AndAlso (((MI IsNot Nothing) AndAlso HardwareID.Contains(ExpectedInterfaceID)) OrElse ((MI Is Nothing) AndAlso (Not HardwareID.Contains("mi")))) Then
                                            'Status = true; //Found device

                                            DP.FriendlyName = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_FRIENDLYNAME), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.FriendlyName = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DeviceType = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_DEVTYPE), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DeviceType = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DeviceClass = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_CLASS), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DeviceClass = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DeviceManufacturer = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_MFG), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DeviceManufacturer = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DeviceLocation = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_LOCATION_INFORMATION), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DeviceLocation = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DevicePath = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_LOCATION_PATHS), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DevicePath = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DevicePhysicalObjectName = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_PHYSICAL_DEVICE_OBJECT_NAME), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DevicePhysicalObjectName = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.DeviceDescription = String.Empty
                                            If Win32Wrapper.SetupDiGetDeviceRegistryProperty(h, DevInfoData, CUInt(Win32Wrapper.SPDRP.SPDRP_DEVICEDESC), RegType, IntPtrBuffer, BUFFER_SIZE, RequiredSize) Then
                                                DP.DeviceDescription = Marshal.PtrToStringAuto(IntPtrBuffer)
                                            End If

                                            DP.COMPort = String.Empty
                                            If GetCOMPort Then
                                                'Open the Device Parameters Key of the device
                                                Dim hDeviceRegistryKey As IntPtr
                                                hDeviceRegistryKey = Win32Wrapper.SetupDiOpenDevRegKey(h, DevInfoData, CUInt(Win32Wrapper.DICS_FLAG.DICS_FLAG_GLOBAL), 0, CUInt(Win32Wrapper.DIREG.DIREG_DEV), CUInt(Win32Wrapper.REGKEYSECURITY.KEY_READ))
                                                If hDeviceRegistryKey.ToInt32() = INVALID_HANDLE_VALUE Then
                                                    LastError = CType(Marshal.GetLastWin32Error(), Win32Wrapper.WinErrors)
                                                    Exit Do 'throw new Exception("Error opening the Registry: " + LastError.ToString());
                                                Else
                                                    Dim Type As UInteger = 0
                                                    Dim Data As New System.Text.StringBuilder(BUFFER_SIZE)
                                                    ' INSTANT VB NOTE: The variable Size was renamed since it may cause conflicts with calls to static members of the user-defined type with this name:
                                                    Dim Size_Conflict As UInteger = CUInt(Data.Capacity)
                                                    Dim Result As Integer

                                                    Result = Win32Wrapper.RegQueryValueEx(hDeviceRegistryKey, "PortName", 0, Type, Data, Size_Conflict)
                                                    If Result = CInt(Win32Wrapper.WinErrors.ERROR_SUCCESS) Then
                                                        DP.COMPort = Data.ToString()
                                                    End If
                                                    Win32Wrapper.RegCloseKey(hDeviceRegistryKey)
                                                End If
                                            End If

                                            ListOfDP.Add(DP)
                                        End If
                                    End If
                                End If
                            End If
                        End If ' End of if (Success) ' End of if (Success)
                    Else
                        LastError = CType(Marshal.GetLastWin32Error(), Win32Wrapper.WinErrors)
                        'Status = false;
                    End If
                    i += 1
                Loop ' End of while (Success)
            End If 'End of if (h.ToInt32() != INVALID_HANDLE_VALUE)

            Return (ListOfDP.Count > 0)
            'return Status;
        Catch ex As Exception
            Throw ex
        Finally
            Win32Wrapper.SetupDiDestroyDeviceInfoList(h) 'Clean up the old structure we no longer need.
            Marshal.FreeHGlobal(IntPtrBuffer)
        End Try
    End Function

    Protected Overrides Sub Finalize()
        RegisterForDeviceChange(False, IntPtr.Zero) 'null);
    End Sub
End Class
