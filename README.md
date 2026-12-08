# Compteur de calories

Application Blazor (.NET 10) + Entity Framework Core sur SQL Server LocalDB. Vocabulaire : `GLOSSARY.md`.

## Lancer

Double-cliquer sur `lancer.cmd` : le navigateur s'ouvre sur http://localhost:5053. Fermer la fenêtre noire arrête l'application.

## Modifier les données de référence

Les deux fichiers sont dans `CaloriesCounter/`. Recharger la page (F5) suffit après une modification.

- `aliments.json` : `unite` vaut `"g"` (valeurs pour 100 g) ou `"piece"` (valeurs par pièce). Les décimales s'écrivent avec un point.
- `activites_sportives.json` : dépense pour 60 minutes de natation et pour 10 000 pas.

Les valeurs sont copiées à la saisie : modifier un fichier ne change pas les journées déjà enregistrées.

## Base de données

Base `CaloriesCounter` sur `(localdb)\MSSQLLocalDB`, créée au premier lancement.

Pour tout effacer (par exemple après les essais), application arrêtée :

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE CaloriesCounter"
```

La base est créée sans migrations EF Core : si le modèle de données change, il faudra la recréer ou passer aux migrations.
