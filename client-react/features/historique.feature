# language: fr
Fonctionnalité: Voir l'historique

  Scénario: L'historique liste les journées enregistrées, la plus récente en premier
    Étant donné que la journée du "2026-12-07" est enregistrée
    Et que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre l'historique
    Alors je vois les lignes de l'historique dans l'ordre "mar. 08/12/2026" puis "lun. 07/12/2026"
    Et la journée "mar. 08/12/2026" a "659 kcal" absorbées, "900 kcal" de dépense sportive et la note "Fringale à 17h"

  Scénario: Sans journée enregistrée, l'historique le dit
    Étant donné que je suis connecté
    Quand j'ouvre l'historique
    Alors je vois "Aucune journée enregistrée."

  Scénario: Ouvrir une journée depuis l'historique affiche cette journée
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre l'historique
    Et que j'ouvre la journée "mar. 08/12/2026"
    Alors je vois le titre "mardi 8 décembre 2026"
    Et je vois le repas "Petit-déjeuner — 134 kcal"
