# Translator API - Dart/Flutter Client

Translator is a language translation API that translates plain text or HTML into target languages using standard language codes. Submit any string with a target language code to receive the translated text, both language names, and the confirmed or auto-detected source language.

[![pub package](https://img.shields.io/pub/v/apiverve_translator.svg)](https://pub.dev/packages/apiverve_translator)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

This is the Dart/Flutter client for the [Translator API](https://apiverve.com/marketplace/translator?utm_source=dart&utm_medium=referral&utm_content=readme).

## Installation

Add this to your `pubspec.yaml`:

```yaml
dependencies:
  apiverve_translator: ^1.2.7
```

Then run:

```bash
dart pub get
# or for Flutter
flutter pub get
```

## Usage

```dart
import 'package:apiverve_translator/apiverve_translator.dart';

void main() async {
  final client = TranslatorClient('YOUR_API_KEY');

  try {
    final response = await client.execute({
      'text': 'I\'m so excited that tomorrow is going to be sunny! Can\'t wait!',
      'source': 'en',
      'target': 'es'
    });

    print('Status: ${response.status}');
    print('Data: ${response.data}');
  } catch (e) {
    print('Error: $e');
  }
}
```

## Response

```json
{
  "status": "ok",
  "error": null,
  "data": {
    "sourceLang": "en",
    "targetLang": "es",
    "translatedText": "¡Estoy tan emocionada de que mañana vaya a hacer sol! ¡Qué ganas tengo!",
    "sourceLangName": "English",
    "targetLangName": "Spanish",
    "sourceDetected": false,
    "format": "text",
    "characterCount": 62
  }
}
```

## API Reference

- **API Home:** [Translator API](https://apiverve.com/marketplace/translator?utm_source=dart&utm_medium=referral&utm_content=readme)
- **Documentation:** [docs.apiverve.com/ref/translator](https://docs.apiverve.com/ref/translator?utm_source=dart&utm_medium=referral&utm_content=readme)

## Authentication

All requests require an API key. Get yours at [apiverve.com](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme).

## License

MIT License - see [LICENSE](LICENSE) for details.

---

Built with Dart for [APIVerve](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme)
