namespace Tsinswreng.CsVersion.Protocol;

using System.Text.Json.Serialization;
using Tsinswreng.CsCore;

[Doc($$"""
`release.json`：發佈描述。`Pack` 寫、`Upload` 讀。

*為何是檔案而不是旗標*：標籤、標題、草稿、說明、要傳哪些檔，這些一次比一次多；
寫在檔案裡可以逐次檢查，改錯也不必重打整串參數。

*`NotesFile` 是路徑不是正文*：它指到一個檔案（相對於產品根），內容原樣交給
`gh --notes-file`；沒有這個鍵就改用自動生成的說明。
""")]
public class DtoRelease{

	/// 發佈標籤，例如 `v0.1.0`。
	public str Tag{get;set;} = "";

	/// 發佈標題。
	public str Title{get;set;} = "";

	/// 是否存成草稿。
	public bool Draft{get;set;}

	/// 是否標記為預發佈。
	public bool Prerelease{get;set;}

	/// 說明檔路徑（相對於產品根）；不寫就不上傳說明檔。
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public str? NotesFile{get;set;}

	/// 要上傳的檔案，路徑相對於產物目錄。
	public List<str> Files{get;set;} = [];
}
