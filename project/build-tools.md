# Build-Werkzeuge

Nicht Teil der ausgelieferten Website oder der Beispiele.

| Werkzeug | Nachweis |
| --- | --- |
| Python 3.12.16 standard library | [CPython license](https://github.com/python/cpython/blob/v3.12.16/LICENSE) (PSF und historische Hinweise; nur Build-Umgebung) |
| actions/checkout | [MIT-Hinweis des Originals](https://github.com/actions/checkout/blob/3d3c42e5aac5ba805825da76410c181273ba90b1/LICENSE), exakter Workflow-Stand |
| actions/setup-python | [MIT-Hinweis des Originals](https://github.com/actions/setup-python/blob/6d4fd22b20465ccc0f7354476588e8df7c9ca0e0/LICENSE), exakter Workflow-Stand |
| actions/upload-pages-artifact | [MIT-Hinweis des Originals](https://github.com/actions/upload-pages-artifact/blob/fc324d3547104276b827a68afc52ff2a11cc49c9/LICENSE), exakter Workflow-Stand |
| actions/deploy-pages | [MIT-Hinweis des Originals](https://github.com/actions/deploy-pages/blob/368f82528645a54fb793d4d04e342629a3f51346/LICENSE), exakter Workflow-Stand |

Optionale lokale Gegenproben mit Chromium und einem JSON-Schema-Validator werden nicht mit ausgeliefert.

Markdown-Rendern im Build: [markdown-it-py 4.0.0](https://pypi.org/project/markdown-it-py/4.0.0/) und [mdurl 0.1.2](https://pypi.org/project/mdurl/0.1.2/). Die Wheels sind per SHA-256 fixiert und werden nicht ausgeliefert. Rohes HTML ist deaktiviert.

Syntaxfarben: [Pygments 2.21.0](https://pypi.org/project/Pygments/2.21.0/) (BSD-2-Clause, nur im Build). Ausgeliefert werden die markierten Codeausschnitte und das eigene Stylesheet, keine Pygments-Bibliothek.

Optionale Diagnoseprojekte (keine ausgelieferten Artefakte): [Track-Drag-Timing](../tests/track-drag-timing/README.de.md) mit getrennten Paketgraphen 12.2.1/12.2.2. Nuspec-MIT-Deklarationen der direkten und transitiven Pakete sowie BuildServices stehen im Diagnose-README; eingebettete Font-/Native-Lizenzen sind dadurch nicht vollständig bestimmt.
