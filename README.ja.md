# TinyComTerm

[English](README.md) | 日本語

Windows用の小さなCLIシリアルターミナルです。Windowsのターミナルから、Raspberry Piにシリアルでログインできます。

TinyComTermは、小さなコマンドラインのシリアルターミナルです。Windows Terminal、PowerShell、コマンドプロンプトで実行すると、ネットワークの設定なしで、シリアル（UART）経由でRaspberry Piのログインシェルを使えます。

## 特長

- Windowsのターミナル（CLI）だけで動作します
- `raspi-config`、`nano`、`vim` などの全画面ターミナルプログラムが使えます（VT/ANSIエスケープシーケンスとUTF-8に対応）
- 矢印キーなどの特殊キーも、そのまま使えます
- 利用できるシリアルポートを、オプション1つで一覧表示できます
- `Ctrl+]` で終了します

## 動作環境

- Windows 10以降
- .NET 10以降（自己完結(self-contained)版では不要です）
- Raspberry Piとのシリアル接続（USBシリアル変換アダプターなど）

## ダウンロード

最新版は、[Releasesページ](https://github.com/shigobu/TinyComTerm/releases/latest)からダウンロードできます。

1. `TinyComTerm-<バージョン>-win-x64-selfcontained.zip` をダウンロードします。
2. zipファイルを展開します。
3. ターミナルから `TinyComTerm.exe` を実行します。

```
TinyComTerm --list
```

## 使い方

```
TinyComTerm <PortName> [options]
```

| オプション | 説明 | デフォルト |
| --- | --- | --- |
| `<PortName>` | シリアルポート名（例: `COM3`） | （`--list` を使う場合を除き必須） |
| `-b`, `--baud` | ボーレート | `115200` |
| `-l`, `--list` | 利用できるシリアルポートを一覧表示して終了 | |
| `-h`, `--help` | ヘルプを表示 | |

通信設定は、データ長8ビット、パリティなし、ストップビット1（8N1）で固定です。

### 例

利用できるシリアルポートを一覧表示します。

```
TinyComTerm --list
```

デフォルトのボーレート（115200）で `COM3` に接続します。

```
TinyComTerm COM3
```

別のボーレートで接続します。

```
TinyComTerm COM3 -b 9600
```

`Ctrl+]` を押すと、切断して終了します。

## Raspberry Pi側の設定

シリアルでログインするには、Raspberry Pi側でシリアルコンソールを有効にする必要があります。

1. Raspberry Pi上で `sudo raspi-config` を実行します。
2. **Interface Options** > **Serial Port** を選びます。
3. 「Would you like a login shell to be accessible over serial?」に **Yes** と答えます。
4. 「Would you like the serial port hardware to be enabled?」に **Yes** と答えます。
5. 再起動します。

### 配線

3.3 VのUSBシリアル変換アダプターを、GPIOヘッダーに接続します。TXとRXはクロスさせます。

| アダプター | Raspberry Pi |
| --- | --- |
| GND | GND（6番ピン） |
| TX | GPIO15 / RXD（10番ピン） |
| RX | GPIO14 / TXD（8番ピン） |

> **警告**
> 必ず3.3 Vのアダプターを使ってください。アダプターの5 V線をRaspberry Piに接続しないでください。

Raspberry Piのシリアルコンソールの標準ボーレートは115200なので、通常は `-b` オプションは不要です。

## ビルド

### 開発環境

- Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026

### 手順

```
git clone https://github.com/shigobu/TinyComTerm.git
cd TinyComTerm
dotnet build -c Release
```

## 補足

- `raspi-config` の罫線が文字化けする場合は、Raspberry Pi側でロケールとターミナルの種類を設定してください。

  ```
  export LANG=C.UTF-8
  export TERM=xterm
  ```

- ポートを開けない場合は、ポート名が正しいか（`TinyComTerm --list`）と、他のアプリがそのポートを使用していないかを確認してください。

## 商標について

Raspberry Piは、Raspberry Pi Ltdの商標です。このプロジェクトは、Raspberry Pi Ltdとは関係がなく、同社の承認も受けていません。
