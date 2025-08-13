# Randspeech

A Windows application that processes voice acting files for the FreeSpace game. It is capable of batch adding of message beeps and adds Vasudan speech overlay to human voices. The application can work in both GUI and command-line modes, supporting both single audio generation and batch processing.

## Features

- **Random Speech Generation**: Creates Vasudan speech audio files, allows batch processing of human voice files and combining them with Vasudan speech overlays
- **Multiple Operation Modes**:
  - **Speech Mode**: Generate single Vasudan speech audio files
  - **Batch Mode**: Process multiple audio files in batch mode, optionally adding Vasudan speech overlay and/or communication beeps
  - **Command Line**: Direct audio generation without a GUI
- **Audio Format Support**: Supports WAV and MP3 source file formats

## Requirements

- **Operating System**: Windows 10/11 (64-bit)
- **.NET Runtime**: .NET 8.0 or later
- **Dependencies**:
  - NAudio 2.2.1
  - PowerArgs 4.0.3
  - FFMpegCore 5.1.0

## Installation

### Option 1: Download Pre-built Binary

1. Download the latest release from the releases page
2. Extract the ZIP file to your desired location
3. Run `xShivan.Randspeech.exe`

### Option 2: Build from Source

1. Clone the repository
2. Ensure you have .NET 8.0 SDK installed
3. Open a terminal in the project directory
4. Run: `dotnet build`
5. Run: `dotnet run`

## Usage

### GUI Mode (Default)

Simply run the executable without parameters to open the mode selection window:

```
xShivan.Randspeech.exe
```

Choose between:

- **Speech Mode**: Generate single random speech files
- **Batch Mode**: Process multiple files in batch

### Command Line Mode

Generate audio directly from command line:

```
xShivan.Randspeech.exe --duration 30 --output "output.wav"
```

#### Command Line Parameters

- `--duration <seconds>`: Minimum duration in seconds (1-180)
- `--output <path>`: Output file path
- `--mode <mode>`: Operation mode ("speech" or "batch")

#### Examples

```bash
# Generate 30-second random speech
xShivan.Randspeech.exe --duration 30 --output "random_speech.wav"

# Open in speech mode
xShivan.Randspeech.exe --mode speech

# Open in batch mode
xShivan.Randspeech.exe --mode batch
```

## Audio Snippets

The application includes a built-in collection of audio snippets collected by Galemp and [hosted on the FS Port site](https://fsport.hard-light.net/website/) Extras section. They are located in the `Snippets/` folder. These various Vasudan speech snippets are randomly selected and concatenated to create the final audio output.

## Build Commands

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Publish as single file
dotnet publish -c Release -r win-x64 --self-contained true

# Run the application
dotnet run
```
