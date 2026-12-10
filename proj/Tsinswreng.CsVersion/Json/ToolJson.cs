namespace Tsinswreng.CsVersion.Json;

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tsinswreng.CsCore;

[Doc($$"""
本庫統一的 JSON 選項。

*與產品側一致的設定*：屬性名不轉命名（協議就是 PascalCase）、
可空欄位不寫（`WhenWritingNull`）、中文原樣輸出（`UnsafeRelaxedJsonEscaping`）、縮排兩格。

*為何一定要掛 `TypeInfoResolver`*：NativeAOT 下沒有反射式解析；掛上本庫的源生成
上下文之後，`JsonSerializer.Serialize(value, Options)` 這種只帶 options 的呼叫才走得通。
""")]
public static class ToolJson{

	/// 序列化與反序列化共用的選項。
	public static JsonSerializerOptions Options => field ??= Mk();

	static JsonSerializerOptions Mk(){
		return new JsonSerializerOptions{
			PropertyNamingPolicy = null,
			WriteIndented = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
			TypeInfoResolver = CsVersionJsonCtx.Default,
		};
	}
}
