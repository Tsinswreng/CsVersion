namespace Tsinswreng.CsVersion.Protocol;

using System.Text.Json.Serialization;
using Tsinswreng.CsCore;

[Doc($$"""
TswgLib 的重建清單（`TswgLib/manifest.json`）。

*它回答什麼*：這一包用了產品哪個提交、`TswgLib/` 底下每個庫各自哪個提交。
照著逐倉切換提交就能重建；版本號不在這裡。

*鍵的順序*：序列化後根目錄依宣告順序出現 `GeneratedAt`、`Product`、`TswgLib`；
`Product` 只有 `bundle` 才會有。
""")]
public class DtoVerInfo{

	/// 清單產生時刻。
	public str GeneratedAt{get;set;} = "";

	/// 產品倉那一段；只有 `bundle` 才會有。
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DtoVerProduct? Product{get;set;}

	/// 各庫的條目，鍵是 `TswgLib/` 下的目錄名。
	public Dictionary<str, DtoVerLib> TswgLib{get;set;} = new(StringComparer.Ordinal);
}
