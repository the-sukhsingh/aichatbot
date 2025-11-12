# AI Chatbot with Gemini API

A simple AI chatbot built with ASP.NET Core MVC and Google's Gemini API.

## Features

- ? Clean black and white UI design
- ?? Real-time streaming responses from Gemini AI
- ?? Create new chat sessions
- ?? Auto-resizing input box
- ?? Disabled "Ask" button while generating responses
- ?? Responsive design

## Setup Instructions

### 1. Get a Gemini API Key

1. Go to [Google AI Studio](https://makersuite.google.com/app/apikey)
2. Sign in with your Google account
3. Click "Create API Key"
4. Copy your API key

### 2. Configure the API Key

Open `appsettings.json` and replace `YOUR_GEMINI_API_KEY_HERE` with your actual API key:

```json
{
  "Gemini": {
    "ApiKey": "your-actual-api-key-here"
  }
}
```

**For production:** Use User Secrets or environment variables instead of storing the key in `appsettings.json`.

To use User Secrets:
```bash
dotnet user-secrets init
dotnet user-secrets set "Gemini:ApiKey" "your-actual-api-key-here"
```

### 3. Run the Application

```bash
dotnet run
```

Navigate to `https://localhost:5001` (or the URL shown in the console)

## Usage

1. Type your message in the input box at the bottom
2. Click "Ask" or press Enter to send
3. Wait for the AI to generate a response (the "Ask" button will be disabled)
4. Click "New Chat" to start a fresh conversation

## Keyboard Shortcuts

- **Enter**: Send message
- **Shift + Enter**: New line in message

## Technology Stack

- ASP.NET Core 8.0 MVC
- Gemini AI API (via Mscc.GenerativeAI)
- Vanilla JavaScript
- CSS3
