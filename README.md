#  Krankenhaus-Patientenmanagementsystem (C# Konsolenanwendung)

Dies ist ein spezialisiertes System zur Patientenverwaltung, das mit Fokus auf medizinische Sicherheit und Datengenauigkeit entwickelt wurde. Das Projekt demonstriert, wie meine 2-jährige Erfahrung im Gesundheitswesen mit modernen Softwaretechnologien kombiniert werden kann.

##  Hauptfunktionen

### Sicherheit und Prävention (Drug-Allergy Interaction Check)
Der wichtigste Teil des Systems. Bei jeder Verordnung einer Therapie vergleicht die Software das Medikament automatisch mit der Allergieliste des Patienten.
- Bei erkanntem Risiko blockiert das System den Vorgang.
- Es erfolgt eine visuelle Signalisierung in Rot mit einer Warnung vor dem Risiko eines **anaphylaktischen Schocks**.

###  Visuelle Triage (Farbcodierung)
Informationen werden dynamisch eingefärbt, um eine schnellere Reaktion des medizinischen Personals zu ermöglichen:
- **Rot:** Patienten mit einer Temperatur über 37,5°C oder registrierten Allergien (hohes Risiko).
-  **Blau:** Patienten in stabilem Zustand mit normalen Vitalwerten.
   **Grün:** Bestätigung für erfolgreich durchgeführte Systemoperationen.

###  Vollständige Patientenakte
- Verwaltung aktiver Therapien.
- Nachverfolgung angeordneter Untersuchungen.
- Architektur zur Speicherung und Überprüfung von Laborergebnissen in Echtzeit.

'## Technische Merkmale
- **Sprache:** C#
- **Technologien:** .NET Core, LINQ (für schnelle Suche und Filterung).
- **Prinzipien:** Objektorientierte Programmierung (OOP), Case-insensitive String-Matching, Eingabevalidierung.

