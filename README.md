# Argumat Aval Prépa v1.7

Application Windows Forms (.NET Framework 4.7.2) pour préparer et classer automatiquement des fichiers techniques dans une bibliothèque.

## Fonctionnalités

- Sélection d’un dossier source contenant des fichiers (TAG, DWG, XLS, etc.).
- Parcours récursif de tous les sous-dossiers.
- Copie automatique des fichiers vers une bibliothèque cible.
- Classement par préfixe de nom de fichier :
  - les 6 premiers caractères du nom,
  - ou `Autres` si le nom contient moins de 6 caractères.
- Écrasement des fichiers déjà existants dans la destination.
- Affichage du nombre de fichiers traités.

## Prérequis

- Windows
- Visual Studio 2022/2026 (ou MSBuild compatible)
- .NET Framework 4.7.2 Developer Pack

## Build

1. Ouvrir la solution `Argumat Aval Prépa.sln` dans Visual Studio.
2. Sélectionner la configuration (`Debug` ou `Release`).
3. Compiler la solution.

L’exécutable est généré dans :

- `Argumat Aval Prépa/bin/Debug/`
- `Argumat Aval Prépa/bin/Release/`

## Utilisation

1. Lancer l’application.
2. Vérifier/modifier l’**Adresse de la bibliothèque**.
3. Cliquer sur **Dossier contenant les fichiers (tag, dwg, xls...)** et choisir le dossier source.
4. Cliquer sur **Copier tous les fichiers en bibliothèque**.
5. Contrôler le message de fin avec le nombre de fichiers traités.

## Comportement de classement

Exemple :

- `ABC123_plan.dwg` → `...\ABC123\ABC123_plan.dwg`
- `A1.pdf` → `...\Autres\A1.pdf`

## Attention

- Le traitement effectue une **copie** (pas un déplacement physique des fichiers source).
- Les fichiers de même nom dans la destination sont **remplacés**.
- Vérifier les droits d’accès en écriture sur le dossier bibliothèque avant exécution.

## Structure du projet

- `Argumat Aval Prépa/Form1.cs` : logique principale de copie/classement.
- `Argumat Aval Prépa/Form1.Designer.cs` : interface utilisateur WinForms.
- `Argumat Aval Prépa/Program.cs` : point d’entrée de l’application.

## Auteur

- Romu pour Steco Ind. (octobre 2025)
