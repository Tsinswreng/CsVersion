namespace Tsinswreng.CsVersion.Protocol;

using System.Text.Json.Serialization;
using Tsinswreng.CsCore;

[Doc($$"""
產品的版本清單（`proj/manifest.json`）的根。

*結構*：只有 `GeneratedAt` 與 `Product` 兩段。相依的本地庫不進這一份，
它們的提交由 TswgLib 的重建清單另外記錄。

*為何放在庫裡*：清單的形狀是產品與工具之間的協議；寫它的（StampBuildInfo）
與讀它的（應用程式、發版腳本）必須用同一份定義，否則欄位一改就兩邊分叉。
""")]
public class DtoManifest{

	/// 清單產生時刻，本機時區、帶偏移；沒有毫秒時不寫 `.000`。
	public str GeneratedAt{get;set;} = "";

	/// 產品版本資訊；清單缺這一段時為 null（舊清單或手寫清單都可能如此）。
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DtoManifestProduct? Product{get;set;}
}
