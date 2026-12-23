# TinyComTerm

English | [日本語](README.ja.md)

Tiny CLI serial terminal for Windows. Log in to your Raspberry Pi over serial, right from your Windows terminal.

TinyComTerm is a small command-line serial terminal. Run it in Windows Terminal, PowerShell, or Command Prompt, and you get a login shell on your Raspberry Pi over a serial (UART) connection, with no network setup required.

## Features

- Runs entirely in your Windows terminal (CLI)
- Works with full-screen terminal programs such as `raspi-config`, `nano`, and `vim` (VT/ANSI escape sequences and UTF-8)
- Arrow keys and other special keys work as expected
- Lists available serial ports with a single option
- Press `Ctrl+]` to exit

## Requirements

- Windows 10 or later
- .NET 10 or later (not required for the self-contained version)
- A serial connection to your Raspberry Pi (for example, a USB-serial adapter)

## Download

Download the latest version from the [Releases page](https://github.com/shigobu/TinyComTerm/releases/latest).

1. Download `TinyComTerm-<version>-win-x64-selfcontained.zip`.
2. Extract the zip file.
3. Run `TinyComTerm.exe` from your terminal.

```
TinyComTerm --list
```

## Usage

```
TinyComTerm <PortName> [options]
```

| Option | Description | Default |
| --- | --- | --- |
| `<PortName>` | Serial port name (for example, `COM3`) | (required unless `--list` is used) |
| `-b`, `--baud` | Baud rate | `115200` |
| `-l`, `--list` | List available serial ports and exit | |
| `-h`, `--help` | Show help | |

The data format is fixed at 8 data bits, no parity, and 1 stop bit (8N1).

### Examples

List available serial ports:

```
TinyComTerm --list
```

Connect to `COM3` at the default baud rate (115200):

```
TinyComTerm COM3
```

Connect at a different baud rate:

```
TinyComTerm COM3 -b 9600
```

Press `Ctrl+]` to disconnect and exit.

## Raspberry Pi setup

To log in over serial, the serial console must be enabled on the Raspberry Pi.

1. Run `sudo raspi-config` on the Raspberry Pi.
2. Go to **Interface Options** > **Serial Port**.
3. Answer **Yes** to "Would you like a login shell to be accessible over serial?"
4. Answer **Yes** to "Would you like the serial port hardware to be enabled?"
5. Reboot.

### Wiring

Connect a 3.3 V USB-serial adapter to the GPIO header. TX and RX must be crossed.

| Adapter | Raspberry Pi |
| --- | --- |
| GND | GND (pin 6) |
| TX | GPIO15 / RXD (pin 10) |
| RX | GPIO14 / TXD (pin 8) |

> **Warning**
> Use a 3.3 V adapter. Do not connect the adapter's 5 V line to the Raspberry Pi.

The default baud rate for the Raspberry Pi serial console is 115200, so you usually do not need the `-b` option.

## Build

### Development environment

- Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026

### Steps

```
git clone https://github.com/shigobu/TinyComTerm.git
cd TinyComTerm
dotnet build -c Release
```

## Notes

- If box-drawing characters in `raspi-config` look garbled, set the locale and terminal type on the Raspberry Pi:

  ```
  export LANG=C.UTF-8
  export TERM=xterm
  ```

- If the port cannot be opened, check that the port name is correct (`TinyComTerm --list`) and that no other application is using it.

## Trademark

Raspberry Pi is a trademark of Raspberry Pi Ltd. This project is not affiliated with or endorsed by Raspberry Pi Ltd.
