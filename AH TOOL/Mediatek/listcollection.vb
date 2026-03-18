Namespace AH_Tools.Mediatek
	Public Class gptaddr
		Public Shared address As New List(Of gptaddr)()
		Public name As String
		Public start As Long
		Public size As Long
		Public Sub New(ByVal name As String, ByVal start As Long, ByVal size As Long)
			Me.name = name
			Me.start = start
			Me.size = size
		End Sub
	End Class
	Public Class partbacup
		Public Shared bacups As New List(Of partbacup)()
		Public partname As String
		Public start As Long
		Public size As Long
		Public data() As Byte
		Public Sub New(ByVal partname As String, ByVal start As Long, ByVal size As Long, ByVal data() As Byte)
			Me.partname = partname
			Me.start = start
			Me.size = size
			Me.data = data
		End Sub
	End Class
	Public Class listpartition
		Public Shared listspart As New List(Of listpartition)()
		Public value As Integer
		Public partname As String
		Public filename As String
		Public start As Long
		Public size As Long
		Public filpath As String
		Public Sub New(ByVal value As Integer, ByVal partname As String, ByVal filename As String, ByVal start As Long, ByVal size As Long, Optional ByVal filpath As String = "")
			Me.value = value
			Me.partname = partname
			Me.filename = filename
			Me.start = start
			Me.size = size
			Me.filpath = filpath
		End Sub
	End Class
	Public Class partitionaddr
		Public Shared partaddr As New List(Of partitionaddr)()
		Public partname As String
		Public filename As String
		Public filepath As String
		Public startlba As String
		Public lateslba As String

		Public Sub New(ByVal partname As String, ByVal filename As String, ByVal startlba As String, ByVal lateslba As String, ByVal filepath As String)
			Me.partname = partname
			Me.filename = filename
			Me.startlba = startlba
			Me.lateslba = lateslba
			Me.filepath = filepath
		End Sub
	End Class
End Namespace
